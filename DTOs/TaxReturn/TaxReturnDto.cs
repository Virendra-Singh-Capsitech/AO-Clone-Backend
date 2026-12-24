
namespace Tax___Accounts_Module_Clone_Implementation.DTOs.TaxReturn
{
    public class TaxReturnDto
    {
        public int YearId { get; set; }

        public int RefNo { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Active";

        public bool IsSA102 { get; set; }

        public bool IsSA103S { get; set; }
    }
}