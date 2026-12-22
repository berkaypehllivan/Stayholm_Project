using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_StayholmProject.Entities;
using MYAcademy_StayholmProject.Settings;

namespace MYAcademy_StayholmProject.Context;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    private readonly DatabaseSettings _settings;

    public MongoDbContext(IOptions<DatabaseSettings> databaseSettings)
    {
        _settings = databaseSettings.Value;
        var mongoClient = new MongoClient(databaseSettings.Value.ConnectionString);
        _database = mongoClient.GetDatabase(databaseSettings.Value.DatabaseName);
    }

    public IMongoCollection<Category> Categories => _database.GetCollection<Category>(_settings.CategoryCollectionName);
}
