using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum AuditAction
    {
        Create,
        Update,
        Delete,
        View,
        Post,
        Approve,
        Reject,
        Login,
        Logout,
        Export,
        Import
    }

    public class AuditLog : BaseEntity
    {
        public int? UserId { get; set; }
        public User? User { get; set; }
        
        public string EntityType { get; set; } = string.Empty;
        public int? EntityId { get; set; }
        public AuditAction Action { get; set; }
        
        public string? OldValues { get; set; } // JSON
        public string? NewValues { get; set; } // JSON
        public string? Changes { get; set; } // JSON
        
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string? Description { get; set; }
        
        public DateTime ActionDate { get; set; } = DateTime.UtcNow;
    }
}









