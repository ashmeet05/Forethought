/* =========================================================
   Forethought - Database Setup
   01_CreateTables.sql
   Creates the 4 tables used by the application.
   Requires SQL Server 2025 (for the VECTOR type).

   Run with:
   sqlcmd -S "(localdb)\MSSQLLocalDB" -d ForethoughtDb -i Database\01_CreateTables.sql
   ========================================================= */

-- Drop in reverse order of dependencies so the script can be re-run
DROP TABLE IF EXISTS Watchlist;
DROP TABLE IF EXISTS PriceHistory;
DROP TABLE IF EXISTS Investments;
DROP TABLE IF EXISTS KnowledgeRecords;
GO

/* ---------------------------------------------------------
   KnowledgeRecords
   Beginner investment education content (~80 records).
   Searchable through semantic search and used for RAG.
   Embedding: OpenAI text-embedding-3-small (1536 dimensions)
   --------------------------------------------------------- */
CREATE TABLE KnowledgeRecords
(
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(200)  NOT NULL,
    Category    NVARCHAR(50)   NOT NULL,   -- e.g. Basics, Accounts, Funds, Risk
    Content     NVARCHAR(MAX)  NOT NULL,
    Source      NVARCHAR(300)  NOT NULL,   -- e.g. FCAC, GetSmarterAboutMoney.ca, Investor.gov
    Embedding   VECTOR(1536)   NULL        -- filled in by the embedding generator
);
GO

/* ---------------------------------------------------------
   Investments
   Canadian and U.S. stocks and ETFs (~40 records).
   Description is searchable through semantic search.
   --------------------------------------------------------- */
CREATE TABLE Investments
(
    Symbol       NVARCHAR(20)   NOT NULL PRIMARY KEY,   -- e.g. VFV.TO, AAPL
    Name         NVARCHAR(200)  NOT NULL,
    Type         NVARCHAR(10)   NOT NULL
                 CHECK (Type IN ('Stock', 'ETF')),
    Market       NVARCHAR(2)    NOT NULL
                 CHECK (Market IN ('CA', 'US')),
    Sector       NVARCHAR(100)  NULL,
    Description  NVARCHAR(MAX)  NOT NULL,
    Source       NVARCHAR(300)  NOT NULL DEFAULT 'Alpha Vantage',
    Embedding    VECTOR(1536)   NULL
);
GO

/* ---------------------------------------------------------
   PriceHistory
   Monthly closing prices (~5 years per investment).
   Used by the trend, forecast and comparison agent tools.
   --------------------------------------------------------- */
CREATE TABLE PriceHistory
(
    Symbol      NVARCHAR(20)   NOT NULL,
    PriceDate   DATE           NOT NULL,
    ClosePrice  DECIMAL(18,4)  NOT NULL CHECK (ClosePrice >= 0),
    CONSTRAINT PK_PriceHistory PRIMARY KEY (Symbol, PriceDate),
    CONSTRAINT FK_PriceHistory_Investments
        FOREIGN KEY (Symbol) REFERENCES Investments(Symbol)
        ON DELETE CASCADE
);
GO

/* ---------------------------------------------------------
   Watchlist
   Investments the user saved for future research.
   Single-user desktop app, so no user column is needed.
   --------------------------------------------------------- */
CREATE TABLE Watchlist
(
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Symbol      NVARCHAR(20)   NOT NULL UNIQUE,
    AddedDate   DATETIME2      NOT NULL DEFAULT SYSDATETIME(),
    Notes       NVARCHAR(500)  NULL,
    CONSTRAINT FK_Watchlist_Investments
        FOREIGN KEY (Symbol) REFERENCES Investments(Symbol)
        ON DELETE CASCADE
);
GO

PRINT 'Forethought tables created successfully.';
