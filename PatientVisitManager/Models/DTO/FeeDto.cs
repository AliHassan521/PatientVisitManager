namespace PatientVisitManager.Models.DTO
{
    public class CreateFeeDto
    {
        public string ServiceName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }


    public class UpdateFeeDto : CreateFeeDto { 
        public int FeeId { get; set; }
    }


    public class FeeResponseDto
    {
        public int FeeId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
