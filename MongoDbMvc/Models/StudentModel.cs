using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoDbMvc.Models
{
    public class StudentModel
    {
        // This will be the MongoDB ObjectId (Primary Key)
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("Name")]
        public string Name { get; set; }

        [BsonElement("Age")]
        public int Age { get; set; }

        [BsonElement("Email")]
        public string Email { get; set; }

        [BsonElement("Course")]
        public string Course { get; set; }
    }
}
