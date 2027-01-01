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

    public IMongoCollection<AppUser> AppUsers => _database.GetCollection<AppUser>(_settings.AppUserCollectionName);
    public IMongoCollection<Category> Categories => _database.GetCollection<Category>(_settings.CategoryCollectionName);
    public IMongoCollection<Amenity> Amenities => _database.GetCollection<Amenity>(_settings.AmenityCollectionName);
    public IMongoCollection<Review> Reviews => _database.GetCollection<Review>(_settings.ReviewCollectionName);
    public IMongoCollection<House> Houses => _database.GetCollection<House>(_settings.HouseCollectionName);
    public IMongoCollection<Customer> Customers => _database.GetCollection<Customer>(_settings.CustomerCollectionName);
    public IMongoCollection<Reservation> Reservations => _database.GetCollection<Reservation>(_settings.ReservationCollectionName);
    public IMongoCollection<Cancellation> Cancellations => _database.GetCollection<Cancellation>(_settings.CancellationCollectionName);
    public IMongoCollection<Ward> Wards => _database.GetCollection<Ward>(_settings.WardCollectionName);
}
