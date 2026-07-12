namespace OpsPulseApi.Models
{
    public class Case
    {
        public int CaseId { get; set; }
        public string? Shipper { get; set; }
        
        public string? Station { get; set; }
        public string? Status { get; set; }
        public string? CaseNotes { get; set; }
        public string? Agent { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public DateTime? SlaDeadline { get; set; }
    }
    }

