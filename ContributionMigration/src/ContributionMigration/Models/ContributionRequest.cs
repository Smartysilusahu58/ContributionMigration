namespace ContributionMigration.Models;

public class ContributionRequest
{
    public string InsurerCode { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public decimal PremiumAmount { get; set; }
    public DateTime ContributionDate { get; set; }
    public string TransactionRef { get; set; } = string.Empty;
}
