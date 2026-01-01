using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public class UserCompany : BaseEntity
    {
        public int UserId { get; set; }
        public User? User { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public bool IsDefault { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public DateTime? AssignedDate { get; set; } = DateTime.UtcNow;
    }
}









