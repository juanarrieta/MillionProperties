using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

//Representa el modelo del negocio
public class PropertyTrace
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal IdPropertyTrace { get; set; }

    public DateTime DateSale { get; set; }

    public string Name { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Value { get; set; }

    public string Tax { get; set; }
    
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal IdProperty { get; set; }
}