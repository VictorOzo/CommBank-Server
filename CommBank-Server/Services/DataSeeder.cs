using System.Text.Json;
using CommBank.Models;
using MongoDB.Driver;

namespace CommBank.Services;

public class DataSeeder
{
    private readonly IMongoDatabase _mongoDatabase;
    private readonly IWebHostEnvironment _environment;

    public DataSeeder(IMongoDatabase mongoDatabase, IWebHostEnvironment environment)
    {
        _mongoDatabase = mongoDatabase;
        _environment = environment;
    }

    public async Task SeedAsync()
    {
        var dataDirectory = Path.Combine(_environment.ContentRootPath, "data");

        var users = await ReadFromFileAsync<User>(Path.Combine(dataDirectory, "users.json"));
        var accounts = await ReadFromFileAsync<Account>(Path.Combine(dataDirectory, "accounts.json"));
        var goals = await ReadFromFileAsync<Goal>(Path.Combine(dataDirectory, "goals.json"));
        var tags = await ReadFromFileAsync<Tag>(Path.Combine(dataDirectory, "tags.json"));
        var transactions = await ReadFromFileAsync<Transaction>(Path.Combine(dataDirectory, "transactions.json"));

        await UpsertAsync(_mongoDatabase.GetCollection<User>("Users"), users);
        await UpsertAsync(_mongoDatabase.GetCollection<Account>("Accounts"), accounts);
        await UpsertAsync(_mongoDatabase.GetCollection<Goal>("Goals"), goals);
        await UpsertAsync(_mongoDatabase.GetCollection<Tag>("Tags"), tags);
        await UpsertAsync(_mongoDatabase.GetCollection<Transaction>("Transactions"), transactions);

        Console.WriteLine("Seed complete.");
    }

    private static async Task<List<T>> ReadFromFileAsync<T>(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Seed data file not found: {path}");
        }

        await using var stream = File.OpenRead(path);
        var records = await JsonSerializer.DeserializeAsync<List<T>>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return records ?? new List<T>();
    }

    private static async Task UpsertAsync<T>(IMongoCollection<T> collection, IEnumerable<T> records) where T : class
    {
        var options = new ReplaceOptions { IsUpsert = true };

        foreach (var record in records)
        {
            var id = record.GetType().GetProperty("Id")?.GetValue(record)?.ToString();

            if (string.IsNullOrWhiteSpace(id))
            {
                continue;
            }

            var filter = Builders<T>.Filter.Eq("_id", id);
            await collection.ReplaceOneAsync(filter, record, options);
        }
    }
}
