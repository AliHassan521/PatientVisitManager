namespace PatientVisitManager.Models.DTO
{
    public class ActivityLogDto
    {
        public int LogId { get; set; }
        public int? UserId { get; set; }
        public string Action { get; set; } = string.Empty;
    }
}
