/* Quote requests from the Dhoop Energy website (/quote and Buy your system).
   Safe to run again: it only adds what is missing. */

IF OBJECT_ID(N'dbo.QuoteRequest', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.QuoteRequest
    (
        QuoteRequestId        int IDENTITY(1, 1) NOT NULL,

        -- The number the customer sees, for example QT00001. SQL Server fills it in.
        RequestNo             AS ('QT' + CASE WHEN QuoteRequestId < 100000
                                              THEN RIGHT('0000' + CONVERT(varchar(10), QuoteRequestId), 5)
                                              ELSE CONVERT(varchar(10), QuoteRequestId) END) PERSISTED,

        Name                  nvarchar(100)  NOT NULL,
        Email                 nvarchar(100)  NOT NULL,
        Phone                 nvarchar(20)   NULL,
        City                  nvarchar(100)  NULL,
        Suburb                nvarchar(100)  NULL,   -- the area of the city
        PostCode              nvarchar(10)   NULL,   -- no longer asked for

        PropertyType          nvarchar(20)   NULL,   -- Home, Business
        Services              nvarchar(200)  NULL,   -- comma separated
        SystemSize            nvarchar(30)   NULL,
        Panel                 nvarchar(30)   NULL,
        Inverter              nvarchar(30)   NULL,
        Quantity              int            NULL,   -- number of systems, from the Buy your system page
        PowerBill             nvarchar(30)   NULL,   -- one summer month, in rupees
        AirConditioners       nvarchar(20)   NULL,
        AdditionalInformation nvarchar(2000) NULL,

        -- Same numbers as dbo.ContactUsStatus: 0 Unread, 1 Read, 2 Rejected, 3 In Process
        StatusId              int            NOT NULL CONSTRAINT DF_QuoteRequest_StatusId  DEFAULT (0),
        CreatedOn             datetime       NOT NULL CONSTRAINT DF_QuoteRequest_CreatedOn DEFAULT (GETDATE()),
        UpdatedOn             datetime       NULL,
        UpdatedBy             nvarchar(100)  NULL,
        Active                bit            NOT NULL CONSTRAINT DF_QuoteRequest_Active DEFAULT (1),   -- 0 hides it

        CONSTRAINT PK_QuoteRequest PRIMARY KEY CLUSTERED (QuoteRequestId),
        CONSTRAINT CK_QuoteRequest_StatusId CHECK (StatusId BETWEEN 0 AND 3)
    );
END

-- Tables made before these columns were added
IF COL_LENGTH(N'dbo.QuoteRequest', N'Quantity') IS NULL
    ALTER TABLE dbo.QuoteRequest ADD Quantity int NULL;

IF COL_LENGTH(N'dbo.QuoteRequest', N'PowerBill') IS NULL
    ALTER TABLE dbo.QuoteRequest ADD PowerBill nvarchar(30) NULL;

IF COL_LENGTH(N'dbo.QuoteRequest', N'AirConditioners') IS NULL
    ALTER TABLE dbo.QuoteRequest ADD AirConditioners nvarchar(20) NULL;

IF COL_LENGTH(N'dbo.QuoteRequest', N'Active') IS NULL
    ALTER TABLE dbo.QuoteRequest ADD Active bit NOT NULL CONSTRAINT DF_QuoteRequest_Active DEFAULT (1);

IF COL_LENGTH(N'dbo.QuoteRequest', N'City') IS NULL
    ALTER TABLE dbo.QuoteRequest ADD City nvarchar(100) NULL;
