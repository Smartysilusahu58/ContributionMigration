using ContributionMigration.Services;
using ContributionMigration.Models;

var service = new ContributionService();

var request = new ContributionRequest
{
    InsurerCode = "INS001",
    PolicyNumber = "POL123",
    PremiumAmount = 2500,
    ContributionDate = DateTime.UtcNow,
    TransactionRef = Guid.NewGuid().ToString()
};

var result = await service.ProcessContributionAsync(request);

Console.WriteLine($"Result: {result}");
