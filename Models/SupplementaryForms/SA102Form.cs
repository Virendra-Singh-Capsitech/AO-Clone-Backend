using MongoDB.Bson.Serialization.Attributes;

namespace Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms
{
    [BsonIgnoreExtraElements]
    public class SA102Form : SA100FormBase
    {
        // Employment Details
        [BsonElement("empCeased"), BsonIgnoreIfNull]
        public DateTime? EmpCeased { get; set; }

        [BsonElement("box4"), BsonIgnoreIfNull]
        public string Box4 { get; set; } = string.Empty;

        [BsonElement("box5"), BsonIgnoreIfNull]
        public string Box5 { get; set; } = string.Empty;

        // Employment Income
        [BsonElement("box1"), BsonIgnoreIfDefault]
        public decimal Box1 { get; set; }

        [BsonElement("box1_1"), BsonIgnoreIfDefault]
        public decimal Box1_1 { get; set; }

        [BsonElement("box2"), BsonIgnoreIfDefault]
        public decimal Box2 { get; set; }

        [BsonElement("box3"), BsonIgnoreIfDefault]
        public decimal Box3 { get; set; }

        [BsonElement("box3_1"), BsonIgnoreIfDefault]
        public decimal Box3_1 { get; set; }

        [BsonElement("cl1"), BsonIgnoreIfDefault]
        public decimal CL1 { get; set; }

        // Company Director
        [BsonElement("box6")]
        public bool Box6 { get; set; }

        [BsonElement("box6_1"), BsonIgnoreIfNull]
        public DateTime? Box6_1 { get; set; }

        // Close Company
        [BsonElement("box7")]
        public bool Box7 { get; set; }

        [BsonElement("box7_1"), BsonIgnoreIfNull]
        public string Box7_1 { get; set; } = string.Empty;

        [BsonElement("box7_2"), BsonIgnoreIfNull]
        public string Box7_2 { get; set; } = string.Empty;

        [BsonElement("box7_3"), BsonIgnoreIfDefault]
        public decimal Box7_3 { get; set; }

        [BsonElement("box7_4"), BsonIgnoreIfDefault]
        public int Box7_4 { get; set; }

        // Additional Employment Details
        [BsonElement("box8")]
        public bool Box8 { get; set; }

        [BsonElement("box8_1")]
        public bool Box8_1 { get; set; }

        // Employment Benefits
        [BsonElement("box9"), BsonIgnoreIfDefault]
        public decimal Box9 { get; set; }

        [BsonElement("box10"), BsonIgnoreIfDefault]
        public decimal Box10 { get; set; }

        [BsonElement("box11"), BsonIgnoreIfDefault]
        public decimal Box11 { get; set; }

        [BsonElement("box12"), BsonIgnoreIfDefault]
        public decimal Box12 { get; set; }

        [BsonElement("box13"), BsonIgnoreIfDefault]
        public decimal Box13 { get; set; }

        [BsonElement("box14"), BsonIgnoreIfDefault]
        public decimal Box14 { get; set; }

        [BsonElement("box15"), BsonIgnoreIfDefault]
        public decimal Box15 { get; set; }

        [BsonElement("box16"), BsonIgnoreIfDefault]
        public decimal Box16 { get; set; }

        // Employment Expenses
        [BsonElement("box17"), BsonIgnoreIfDefault]
        public decimal Box17 { get; set; }

        [BsonElement("box18"), BsonIgnoreIfDefault]
        public decimal Box18 { get; set; }

        [BsonElement("box19"), BsonIgnoreIfDefault]
        public decimal Box19 { get; set; }

        [BsonElement("box20"), BsonIgnoreIfDefault]
        public decimal Box20 { get; set; }
    }
}