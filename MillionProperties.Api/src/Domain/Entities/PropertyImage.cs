using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

//Representa el modelo del negocio
public class PropertyImage
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal IdPropertyImage { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal IdProperty { get; set; }
    
    public string File { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Enabled { get; set; }
}