namespace PatientVisitManager.Models.DTO
{
    public class CreateVisitDto
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime VisitDate { get; set; }
        public string? Notes { get; set; }
        public string? Status { get; set; }
    }


    public class UpdateVisitDto : CreateVisitDto
    {
        public int VisitId { get; set; }
    }


    public class VisitResponseDto
    {
        public int VisitId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime VisitDate { get; set; }
        public string? Notes { get; set; }
        public string? Status { get; set; }
    }
}
