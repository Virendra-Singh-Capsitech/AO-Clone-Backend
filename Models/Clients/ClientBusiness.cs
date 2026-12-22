using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Tax___Accounts_Module_Clone_Implementation.Models.Clients
{
    // Phone dropdown options
    public enum PhoneType
    {
        Work = 0,
        Home = 1,
        Mobile = 2,
        Direct = 3
    }

    // Email dropdown options
    public enum EmailType
    {
        Work = 0,
        Home = 1
    }

    [BsonIgnoreExtraElements]
    public class ClientBusiness
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("ClientReference")]
        public string ClientReference { get; set; } = string.Empty;

        [BsonElement("BusinessName")]
        public string BusinessName { get; set; } = string.Empty;

        [BsonElement("Type")]
        public string BusinessType { get; set; } = string.Empty;

        // Existing Contact Fields

        [BsonElement("Contact")]
        public string ContactPerson { get; set; } = string.Empty;

        [BsonElement("PhoneNumber")]
        public string ContactNumber { get; set; } = string.Empty;

        [BsonElement("ContactEmail")]
        public string Email { get; set; } = string.Empty;

        [BsonElement("Notes")]
        public string Notes { get; set; } = string.Empty;

        // New Contact Fields

        [BsonElement("FirstName")]
        public string FirstName { get; set; } = string.Empty;

        [BsonElement("LastName")]
        public string LastName { get; set; } = string.Empty;

        [BsonElement("Alias")]
        public string Alias { get; set; } = string.Empty;

        [BsonElement("Designation")]
        public string Designation { get; set; } = string.Empty;

        [BsonElement("Mode")]
        public string Mode { get; set; } = string.Empty;

        // Phone Type Enum
        [BsonElement("PhoneType")]
        [BsonRepresentation(BsonType.String)]
        public PhoneType PhoneType { get; set; } = PhoneType.Work;

        // Email Type Enum
        [BsonElement("EmailType")]
        [BsonRepresentation(BsonType.String)]
        public EmailType EmailType { get; set; } = EmailType.Work;

        [BsonElement("ContactMode")]
        public string ContactMode { get; set; } = "New";

        [BsonElement("ExistingContactId")]
        public string? ExistingContactId { get; set; }

        // Business Status

        [BsonElement("Status")]
        public string Status { get; set; } = "Active";

        // Timestamps

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}