using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

//Representa el modelo del negocio
public class Owner
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal IdOwner { get; set; }

    public string Name { get; set; }

    public string Address { get; set; }

    public string Photo { get; set; }
    
    public DateTime Birthday { get; set; }
}