CREATE TABLE [GasTracker].[Cars] (
    [CarId] INT IDENTITY (1, 1) NOT NULL,
    [Name] NVARCHAR (100) NOT NULL,
    [IsDeleted] BIT CONSTRAINT [DF_GasTracker_Cars_IsDeleted] DEFAULT ((0)) NOT NULL,
    [CreatedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_Cars_CreatedAt] DEFAULT (sysdatetime()) NOT NULL,
    [ModifiedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_Cars_ModifiedAt] DEFAULT (sysdatetime()) NOT NULL,
    CONSTRAINT [PK_GasTracker_Cars] PRIMARY KEY CLUSTERED ([CarId] ASC)
);
