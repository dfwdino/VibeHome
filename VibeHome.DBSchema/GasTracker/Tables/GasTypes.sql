CREATE TABLE [GasTracker].[GasTypes] (
    [GasTypeId] INT IDENTITY (1, 1) NOT NULL,
    [Name] NVARCHAR (100) NOT NULL,
    [IsDeleted] BIT CONSTRAINT [DF_GasTracker_GasTypes_IsDeleted] DEFAULT ((0)) NOT NULL,
    [CreatedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_GasTypes_CreatedAt] DEFAULT (sysdatetime()) NOT NULL,
    [ModifiedAt] DATETIME2 (7) CONSTRAINT [DF_GasTracker_GasTypes_ModifiedAt] DEFAULT (sysdatetime()) NOT NULL,
    CONSTRAINT [PK_GasTracker_GasTypes] PRIMARY KEY CLUSTERED ([GasTypeId] ASC)
);
