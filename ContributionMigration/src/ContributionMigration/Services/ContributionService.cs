using ContributionMigration.Models;
using ContributionMigration.Data;
using Microsoft.Data.SqlClient;


namespace ContributionMigration.Services;

public class ContributionService
{
    public async Task<string> ProcessContributionAsync(ContributionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.InsurerCode))
            return "INVALID_INSURER";

        if (string.IsNullOrWhiteSpace(request.PolicyNumber))
            return "INVALID_POLICY";

        if (request.PremiumAmount <= 0)
            return "INVALID_PREMIUM";

        if (request.ContributionDate > DateTime.UtcNow)
            return "INVALID_DATE";

        await using var connection = new SqlConnection(DbConstants.ConnectionString);
        await connection.OpenAsync();

        // Check duplicate transaction
        var checkCmd = new SqlCommand(
            "SELECT COUNT(1) FROM Contributions WHERE TransactionRef = @TransactionRef",
            connection);

        checkCmd.Parameters.AddWithValue("@TransactionRef", request.TransactionRef);

        var result = await checkCmd.ExecuteScalarAsync();
        var exists = Convert.ToInt32(result);


        if (exists > 0)
            return "DUPLICATE_TRANSACTION";

        // Insert contribution
        var insertCmd = new SqlCommand(
            @"INSERT INTO Contributions 
              (PolicyNumber, PremiumAmount, ContributionDate, TransactionRef)
              VALUES 
              (@PolicyNumber, @PremiumAmount, @ContributionDate, @TransactionRef)",
            connection);

        insertCmd.Parameters.AddWithValue("@PolicyNumber", request.PolicyNumber);
        insertCmd.Parameters.AddWithValue("@PremiumAmount", request.PremiumAmount);
        insertCmd.Parameters.AddWithValue("@ContributionDate", request.ContributionDate);
        insertCmd.Parameters.AddWithValue("@TransactionRef", request.TransactionRef);

        await insertCmd.ExecuteNonQueryAsync();

        return "SUCCESS";
    }
}
