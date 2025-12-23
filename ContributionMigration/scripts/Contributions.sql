CREATE TABLE Contributions (
    Id INT IDENTITY PRIMARY KEY,
    PolicyNumber NVARCHAR(50) NOT NULL,
    PremiumAmount DECIMAL(18,2) NOT NULL,
    ContributionDate DATETIME NOT NULL,
    TransactionRef NVARCHAR(100) NOT NULL UNIQUE
);
