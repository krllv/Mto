IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE TABLE [AssetCategories] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [Description] nvarchar(2000) NOT NULL,
        CONSTRAINT [PK_AssetCategories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE TABLE [Employees] (
        [Id] uniqueidentifier NOT NULL,
        [FullName] nvarchar(200) NOT NULL,
        [Position] nvarchar(200) NOT NULL,
        [Email] nvarchar(254) NOT NULL,
        CONSTRAINT [PK_Employees] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE TABLE [Rooms] (
        [Id] uniqueidentifier NOT NULL,
        [Number] nvarchar(50) NOT NULL,
        [Building] nvarchar(100) NOT NULL,
        [Capacity] int NOT NULL,
        CONSTRAINT [PK_Rooms] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Rooms_Capacity] CHECK ([Capacity] >= 0)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE TABLE [SoftwareProducts] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [Version] nvarchar(100) NOT NULL,
        [LicenseType] nvarchar(200) NOT NULL,
        CONSTRAINT [PK_SoftwareProducts] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE TABLE [Assets] (
        [Id] uniqueidentifier NOT NULL,
        [InventoryNumber] nvarchar(100) NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [Condition] nvarchar(30) NOT NULL,
        [RoomId] uniqueidentifier NULL,
        [CategoryId] uniqueidentifier NOT NULL,
        [ResponsibleEmployeeId] uniqueidentifier NULL,
        CONSTRAINT [PK_Assets] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Assets_Condition] CHECK ([Condition] IN ('Available', 'InUse', 'UnderRepair', 'WrittenOff')),
        CONSTRAINT [FK_Assets_AssetCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [AssetCategories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Assets_Employees_ResponsibleEmployeeId] FOREIGN KEY ([ResponsibleEmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Assets_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE TABLE [SoftwareInstallations] (
        [Id] uniqueidentifier NOT NULL,
        [AssetId] uniqueidentifier NOT NULL,
        [SoftwareProductId] uniqueidentifier NOT NULL,
        [InstalledAt] datetime2 NOT NULL,
        [Status] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_SoftwareInstallations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SoftwareInstallations_Assets_AssetId] FOREIGN KEY ([AssetId]) REFERENCES [Assets] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_SoftwareInstallations_SoftwareProducts_SoftwareProductId] FOREIGN KEY ([SoftwareProductId]) REFERENCES [SoftwareProducts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE TABLE [Transfers] (
        [Id] uniqueidentifier NOT NULL,
        [AssetId] uniqueidentifier NOT NULL,
        [FromRoomId] uniqueidentifier NULL,
        [ToRoomId] uniqueidentifier NOT NULL,
        [TransferDate] datetime2 NOT NULL,
        [Reason] nvarchar(2000) NOT NULL,
        CONSTRAINT [PK_Transfers] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Transfers_DifferentRooms] CHECK ([FromRoomId] IS NULL OR [FromRoomId] <> [ToRoomId]),
        CONSTRAINT [FK_Transfers_Assets_AssetId] FOREIGN KEY ([AssetId]) REFERENCES [Assets] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Transfers_Rooms_FromRoomId] FOREIGN KEY ([FromRoomId]) REFERENCES [Rooms] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Transfers_Rooms_ToRoomId] FOREIGN KEY ([ToRoomId]) REFERENCES [Rooms] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Assets_CategoryId] ON [Assets] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Assets_InventoryNumber] ON [Assets] ([InventoryNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Assets_ResponsibleEmployeeId] ON [Assets] ([ResponsibleEmployeeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Assets_RoomId] ON [Assets] ([RoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SoftwareInstallations_AssetId] ON [SoftwareInstallations] ([AssetId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SoftwareInstallations_SoftwareProductId] ON [SoftwareInstallations] ([SoftwareProductId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Transfers_AssetId_TransferDate] ON [Transfers] ([AssetId], [TransferDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Transfers_FromRoomId] ON [Transfers] ([FromRoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Transfers_ToRoomId] ON [Transfers] ([ToRoomId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023153807_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261023153807_InitialCreate', N'10.0.13');
END;

COMMIT;
GO

