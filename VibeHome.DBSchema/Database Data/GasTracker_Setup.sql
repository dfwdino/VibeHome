-- GasTracker setup. Safe to run more than once.
-- Run it while connected to your VibeHome database (HomeAppsV3).
SET XACT_ABORT ON;
GO

IF SCHEMA_ID(N'GasTracker') IS NULL
    EXEC(N'CREATE SCHEMA [GasTracker] AUTHORIZATION [dbo]');
GO

IF OBJECT_ID(N'GasTracker.Cars', N'U') IS NULL
BEGIN
CREATE TABLE [GasTracker].[Cars] (
    [CarId] INT IDENTITY (1, 1) NOT NULL,
    [Name] NVARCHAR (100) NOT NULL,
    [IsDeleted] BIT CONSTRAINT [DF_GasTracker_Cars_IsDeleted] DEFAULT ((0)) NOT NULL,
    [CreatedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_Cars_CreatedAt] DEFAULT (sysdatetime()) NOT NULL,
    [ModifiedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_Cars_ModifiedAt] DEFAULT (sysdatetime()) NOT NULL,
    CONSTRAINT [PK_GasTracker_Cars] PRIMARY KEY CLUSTERED ([CarId] ASC)
);
END
GO

IF OBJECT_ID(N'GasTracker.GasTypes', N'U') IS NULL
BEGIN
CREATE TABLE [GasTracker].[GasTypes] (
    [GasTypeId] INT IDENTITY (1, 1) NOT NULL,
    [Name] NVARCHAR (100) NOT NULL,
    [IsDeleted] BIT CONSTRAINT [DF_GasTracker_GasTypes_IsDeleted] DEFAULT ((0)) NOT NULL,
    [CreatedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_GasTypes_CreatedAt] DEFAULT (sysdatetime()) NOT NULL,
    [ModifiedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_GasTypes_ModifiedAt] DEFAULT (sysdatetime()) NOT NULL,
    CONSTRAINT [PK_GasTracker_GasTypes] PRIMARY KEY CLUSTERED ([GasTypeId] ASC)
);
END
GO

IF OBJECT_ID(N'GasTracker.GasStations', N'U') IS NULL
BEGIN
CREATE TABLE [GasTracker].[GasStations] (
    [GasStationId] INT IDENTITY (1, 1) NOT NULL,
    [Name] NVARCHAR (100) NOT NULL,
    [Address] NVARCHAR (200) NULL,
    [Latitude] DECIMAL (9, 6) NULL,
    [Longitude] DECIMAL (9, 6) NULL,
    [IsDeleted] BIT CONSTRAINT [DF_GasTracker_GasStations_IsDeleted] DEFAULT ((0)) NOT NULL,
    [CreatedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_GasStations_CreatedAt] DEFAULT (sysdatetime()) NOT NULL,
    [ModifiedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_GasStations_ModifiedAt] DEFAULT (sysdatetime()) NOT NULL,
    CONSTRAINT [PK_GasTracker_GasStations] PRIMARY KEY CLUSTERED ([GasStationId] ASC)
);
END
GO

IF OBJECT_ID(N'GasTracker.GasEntries', N'U') IS NULL
BEGIN
CREATE TABLE [GasTracker].[GasEntries] (
    [GasEntryId] INT IDENTITY (1, 1) NOT NULL,
    [CarId] INT NOT NULL,
    [GasStationId] INT NOT NULL,
    [GasTypeId] INT NOT NULL,
    [EntryDate] DATETIME2 (0) NOT NULL,
    [Odometer] DECIMAL (10, 1) NOT NULL,
    [TotalPrice] DECIMAL (8, 2) NOT NULL,
    [Gallons] DECIMAL (7, 3) NOT NULL,
    [Latitude] DECIMAL (9, 6) NULL,
    [Longitude] DECIMAL (9, 6) NULL,
    [IsFullTank] BIT CONSTRAINT [DF_GasTracker_GasEntries_IsFullTank] DEFAULT ((1)) NOT NULL,
    [MissedPreviousFillUp] BIT CONSTRAINT [DF_GasTracker_GasEntries_Missed] DEFAULT ((0)) NOT NULL,
    [Notes] NVARCHAR (255) NULL,
    [IsDeleted] BIT CONSTRAINT [DF_GasTracker_GasEntries_IsDeleted] DEFAULT ((0)) NOT NULL,
    [CreatedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_GasEntries_CreatedAt] DEFAULT (sysdatetime()) NOT NULL,
    [ModifiedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_GasEntries_ModifiedAt] DEFAULT (sysdatetime()) NOT NULL,
    CONSTRAINT [PK_GasTracker_GasEntries] PRIMARY KEY CLUSTERED ([GasEntryId] ASC),
    CONSTRAINT [FK_GasTracker_GasEntries_Cars] FOREIGN KEY ([CarId]) REFERENCES [GasTracker].[Cars] ([CarId]),
    CONSTRAINT [FK_GasTracker_GasEntries_GasStations] FOREIGN KEY ([GasStationId]) REFERENCES [GasTracker].[GasStations] ([GasStationId]),
    CONSTRAINT [FK_GasTracker_GasEntries_GasTypes] FOREIGN KEY ([GasTypeId]) REFERENCES [GasTracker].[GasTypes] ([GasTypeId])
);
CREATE NONCLUSTERED INDEX [IX_GasTracker_GasEntries_Car_Date]
    ON [GasTracker].[GasEntries]([CarId] ASC, [EntryDate] DESC);
END
GO

-- Widen Kids.Users.Role so one user can hold several roles,
-- for example 'parent,recipes,GasAccess' (24 characters; the column was 20).
IF COL_LENGTH(N'Kids.Users', N'Role') < 200   -- bytes, i.e. NVARCHAR(100)
    ALTER TABLE [Kids].[Users] ALTER COLUMN [Role] NVARCHAR(100) NOT NULL;
GO

-- Optional: grant the role here instead of using the checkbox on the Users page.
-- UPDATE [Kids].[Users] SET [Role] = [Role] + N',GasAccess'
-- WHERE [Username] = N'your-username' AND [Role] NOT LIKE N'%GasAccess%';
