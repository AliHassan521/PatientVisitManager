namespace PatientVisitManager.Models.Domain
{
    public class Fee
    {
        public int FeeId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
