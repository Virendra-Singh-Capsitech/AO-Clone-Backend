using MongoDB.Bson.Serialization.Attributes;

namespace Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms
{
    public class SA100FormBase
    {
        [BsonIgnoreIfDefault]
        [BsonElement("id")]
        public int Id { get; set; }

        [BsonElement("name"), BsonIgnoreIfNull]
        public string Name { get; set; } = string.Empty;

        [BsonElement("utr"), BsonIgnoreIfNull]
        public string UTR { get; set; } = string.Empty;

        [BsonElement("deleted"), BsonIgnoreIfDefault]
        public bool IsDeleted { get; set; }

        [BsonElement("docId"), BsonIgnoreIfNull]
        public string DocId { get; set; } = string.Empty;

        [BsonIgnoreIfNull]
        public string DR_Id { get; set; } = string.Empty;
    }
}