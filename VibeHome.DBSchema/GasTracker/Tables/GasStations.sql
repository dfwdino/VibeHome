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
