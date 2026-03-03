using System.Text.Json;
using CommBank.Models;
using MongoDB.Driver;
using TagModel = CommBank.Models.Tag;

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
        var tags = await ReadFromFileAsync<TagModel>(Path.Combine(dataDirectory, "tags.json"));
        var transactions = await ReadFromFileAsync<Transaction>(Path.Combine(dataDirectory, "transactions.json"));

    await ResetAndInsertAsync(_mongoDatabase.GetCollection<User>("Users"), users);
    await ResetAndInsertAsync(_mongoDatabase.GetCollection<Account>("Accounts"), accounts);
    await ResetAndInsertAsync(_mongoDatabase.GetCollection<Goal>("Goals"), goals);
    await ResetAndInsertAsync(_mongoDatabase.GetCollection<TagModel>("Tags"), tags);
    await ResetAndInsertAsync(_mongoDatabase.GetCollection<Transaction>("Transactions"), transactions);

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

    private static async Task ResetAndInsertAsync<T>(
    IMongoCollection<T> collection,
    IEnumerable<T> records) where T : class
{
    await collection.DeleteManyAsync(Builders<T>.Filter.Empty);

    var list = records.ToList();
    if (list.Count == 0) return;

    await collection.InsertManyAsync(list);
}
}
