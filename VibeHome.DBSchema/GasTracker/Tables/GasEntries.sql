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


GO
CREATE NONCLUSTERED INDEX [IX_GasTracker_GasEntries_Car_Date]
    ON [GasTracker].[GasEntries]([CarId] ASC, [EntryDate] DESC);
