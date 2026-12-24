using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms;

namespace Tax___Accounts_Module_Clone_Implementation.Models
{
    [BsonIgnoreExtraElements]
    public class SA100Return
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        public string ClientId { get; set; } = string.Empty;

        public SA100Return()
        {
            SA100 = new SA100Form();
            SA102 = new List<SA102Form>();
        }

        // Main Form
        public SA100Form SA100 { get; set; }

        // Supplementary Form Selection
        public bool IsSA102 { get; set; }
        public bool IsSA103 { get; set; }
        public bool IsSA104 { get; set; }
        public bool IsSA105 { get; set; }

        // Supplementary Form Data
        [BsonIgnoreIfNull]
        public List<SA102Form> SA102 { get; set; }

        [BsonIgnoreIfNull]
        public SA103SForm SA103 { get; set; }

        public int YearId { get; set; }

        public string TaxYear => $"{1999 + YearId}-{YearId}";

        [BsonIgnore]
        public DateTime TaxYearStart =>
            new((YearId > 0 ? YearId : 0) + 1999, 4, 6);

        [BsonIgnore]
        public DateTime TaxYearEnd =>
            new((YearId > 0 ? YearId : 0) + 2000, 4, 5);

        public int RefNo { get; set; }

        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    }

    public enum SA100LoanTypes
    {
        None = 0,
        StudentLoan = 1,
        PostgraduateLoan = 2,
        Both = 3
    }
}