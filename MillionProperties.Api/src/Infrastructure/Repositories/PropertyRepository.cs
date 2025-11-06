using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MillionProperties.Api.Domain.Entities;
using MillionProperties.Api.Domain.Interfaces;

//Representa los adaptadores. Conexion a la base de datos
public class PropertyRepository : IProperty
{
    private readonly IMongoCollection<Property> collection;
    private readonly IMongoDatabase database;

    public PropertyRepository(IConfiguration config)
    {
        var client = new MongoClient(config["MongoDb:ConnectionString"]);
        database = client.GetDatabase(config["MongoDb:Database"]);
        collection = database.GetCollection<Property>("Property");
    }

   /* public async Task<List<Property>> GetProperties(string name, string address, decimal? minPrice, decimal? maxPrice)
    {
        var filter = Builders<Property>.Filter.Empty;

        if (!string.IsNullOrEmpty(name))
            filter &= Builders<Property>.Filter.Regex("Name", new BsonRegularExpression(name, "i"));

        if (!string.IsNullOrEmpty(address))
            filter &= Builders<Property>.Filter.Regex("Address", new BsonRegularExpression(address, "i"));

        if (minPrice.HasValue)
            filter &= Builders<Property>.Filter.Gte("Price", minPrice.Value);

        if (maxPrice.HasValue)
            filter &= Builders<Property>.Filter.Lte("Price", maxPrice.Value);

        return await collection.Find(filter).ToListAsync();
    }*/

    public async Task<List<Property>> GetProperties(string name, string address, decimal? minPrice, decimal? maxPrice)
    {
        var filter = Builders<Property>.Filter.Empty;

        if (!string.IsNullOrEmpty(name))
            filter &= Builders<Property>.Filter.Regex("Name", new BsonRegularExpression(name, "i"));

        if (!string.IsNullOrEmpty(address))
            filter &= Builders<Property>.Filter.Regex("Address", new BsonRegularExpression(address, "i"));

        if (minPrice.HasValue)
            filter &= Builders<Property>.Filter.Gte("Price", minPrice.Value);

        if (maxPrice.HasValue)
            filter &= Builders<Property>.Filter.Lte("Price", maxPrice.Value);

        var properties = await collection.Find(filter).ToListAsync();
        
        var imageCollection = database.GetCollection<PropertyImage>("PropertyImage");

        foreach (var property in properties)
        {
            var filterImage = Builders<PropertyImage>.Filter.Eq("IdProperty", property.IdProperty);
            var image = await imageCollection.Find(filterImage).FirstOrDefaultAsync();

            property.File = image?.File;
        }

        return properties;
    }
}