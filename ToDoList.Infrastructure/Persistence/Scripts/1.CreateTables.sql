BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Company' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.Company
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(256) NOT NULL,
        CNPJ NVARCHAR(32) NULL,
        CreatedAt DATETIME NOT NULL,
        ModifyAt DATETIME NULL,
        IsActive BIT NOT NULL
    );
END

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ApiKey' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.ApiKey
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        KeyHash NVARCHAR(64) NOT NULL,
        CompanyId INT NOT NULL,
        CreatedAt DATETIME NOT NULL,
        ModifyAt DATETIME NULL,
        IsActive BIT NOT NULL,
        CONSTRAINT FK_ApiKey_Company FOREIGN KEY (CompanyId) REFERENCES dbo.Company(Id)
    );

END

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ImportJob' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.ImportJob
    (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        CompanyId INT NOT NULL,
        FilePath NVARCHAR(2048) NOT NULL,
        Status INT NOT NULL,
        Total INT NOT NULL,
        Processed INT NOT NULL,
        Failed INT NOT NULL,
        Attempts INT NOT NULL,
        Error NVARCHAR(4000) NULL,
        CompletedAt DATETIME NULL,
        CreatedAt DATETIME NOT NULL,
        ModifyAt DATETIME NULL,
        IsActive BIT NOT NULL,
        CONSTRAINT FK_ImportJob_Company FOREIGN KEY (CompanyId) REFERENCES dbo.Company(Id)
    );
END

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ToDo' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.ToDo
    (
        ID BIGINT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(100) NOT NULL,
        Description NVARCHAR(2048) NULL,
        --IsCompleted BIT NOT NULL DEFAULT 0,
        PublicId UNIQUEIDENTIFIER NOT NULL,
        --InitDate DATETIME2 NULL,
        --CompletedDate DATETIME2 NULL,
        DueDate DATETIME NOT NULL,
        Status TINYINT NOT NULL,
        Priority TINYINT NOT NULL,
        CompanyId INT NULL,
        CreatedAt DATETIME NOT NULL,
        ModifyAt DATETIME NULL,
        IsActive BIT NOT NULL,
        CONSTRAINT FK_ToDo_Company FOREIGN KEY (CompanyId) REFERENCES dbo.Company(Id)
    );
END

COMMIT;