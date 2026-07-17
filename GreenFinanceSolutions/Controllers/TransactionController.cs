using System.Text.Json;
using GreenFinanceSolutions.Data;
using GreenFinanceSolutions.Domain;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace GreenFinanceSolutions.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TransactionController : ControllerBase
{
    private JournalContext _db;
    private readonly IDatabase _redis;

    public TransactionController(IConnectionMultiplexer redisConnection, JournalContext db)
    {
        _db = db;
        _redis = redisConnection.GetDatabase();
    }
    
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PostTransactionRequest data)
    {
        var headers = HttpContext.Request.Headers;
        if (!headers.TryGetValue("Idempotency-Key", out var idempotencyKeyHeader))
        {
            return BadRequest("Idempotency-Key header is required.");
        }

        if (!Guid.TryParse(idempotencyKeyHeader, out var idempotencyId))
        {
            return BadRequest("Invalid Idempotency-Key, please try again.");
        }

        var parsedIdemId = idempotencyId.ToString();
        var redisResult = await _redis.StringGetAsync(parsedIdemId);
        if (!redisResult.IsNull)
        {
            var cachedResponse = redisResult.ToString();
            var deserializedResult = JsonSerializer.Deserialize<PostTransactionResponse>(cachedResponse);
            if (deserializedResult is null)
            {
                return StatusCode(500, "Idempotency record is corrupt.");
            }
            
            return Created($"/api/transaction/{deserializedResult.Id.ToString()}", deserializedResult);
        }
        
        var entries = data.Lines.Select(line => new Entry
        {
            AccountId = line.AccountId,
            Amount = line.Amount,
        }).ToList();
        
        
        var isValid = Accounting.IsValidTransaction(entries);
        if (!isValid)
        {
            return BadRequest("Invalid transaction, please try again.");
        }
        
        // TODO: Create Transaction
        var transaction = new Transaction
        {
            Description = data.Description,
            Entries = entries,
            TransactionDate = DateTime.UtcNow
        };
        
        _db.Transactions.Add(transaction);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine("An error occured while saving to the database: " + e.Message, e);
            return  new ObjectResult("An error occured while saving to the database, please try again.");
        }


        var response = new PostTransactionResponse
        {
            Id = transaction.Id,
            Description = transaction.Description,
            TransactionDate = transaction.TransactionDate,
            Entries = transaction.Entries.Select(entry => new EntryResponse
            {
                Amount = entry.Amount,
                AccountId = entry.AccountId
            }).ToList()
        };
        
        await _redis.StringSetAsync(parsedIdemId, JsonSerializer.Serialize(response), TimeSpan.FromHours(24));
        return Created($"/api/transaction/{transaction.Id}", response);
    }
}

public class PostTransactionResponse()
{
    public Guid Id { get; set; }
    public required string Description { get; set; }
    public DateTime TransactionDate { get; set; }
    public required List<EntryResponse> Entries { get; set; }
}

public class PostTransactionRequest()
{
    public required Line[] Lines { get; set; }
    public required string Description { get; set; }
}

public class EntryResponse() {
    public Guid AccountId { get; set; }
    public long Amount { get; set; }
}

public class Line
{
    public Guid AccountId { get; set; }
    public long Amount { get; set; }
}