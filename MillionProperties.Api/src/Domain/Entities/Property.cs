using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

//Representa el modelo del negocio
namespace MillionProperties.Api.Domain.Entities
{
    public class Property
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal IdProperty { get; set; }

        public string Name { get; set; }
        public string Address { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }

        public string CodeInternal { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Year { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal IdOwner { get; set; }

        public string File { get; set; }
    }
}