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
GO

CREATE TABLE [AccountMappingCaptchaTable] (
    [id] nvarchar(50) NOT NULL,
    [AccountId] nvarchar(max) NULL,
    [ResetPasswordCaptcha] nvarchar(max) NULL,
    [ChangeAccountNameCaptcha] nvarchar(max) NULL,
    [CaptchaExpirationTime] datetime2 NULL,
    [isDelete] bit NOT NULL,
    CONSTRAINT [PK_AccountMappingCaptchaTable] PRIMARY KEY ([id])
);
GO

CREATE TABLE [AccountTable] (
    [id] nvarchar(50) NOT NULL,
    [accountName] nvarchar(max) NULL,
    [passwordHash] nvarchar(max) NULL,
    [role] nvarchar(max) NULL,
    [email] nvarchar(max) NULL,
    [Status] nvarchar(max) NULL,
    [RegisterTime] datetime2 NULL,
    [isDelete] bit NOT NULL,
    CONSTRAINT [PK_AccountTable] PRIMARY KEY ([id])
);
GO

CREATE TABLE [AccountTopUpTable] (
    [id] nvarchar(50) NOT NULL,
    [AllCost] nvarchar(max) NULL,
    [PackageId] nvarchar(max) NULL,
    [ExpireDate] datetime2 NULL,
    [isDelete] bit NOT NULL,
    CONSTRAINT [PK_AccountTopUpTable] PRIMARY KEY ([id])
);
GO

CREATE TABLE [PackageCategoryTable] (
    [id] nvarchar(50) NOT NULL,
    [PackageName] nvarchar(50) NULL,
    [PackageType] nvarchar(max) NULL,
    [PackageDescription] nvarchar(250) NULL,
    [PackagePrice] nvarchar(max) NULL,
    [isDelete] bit NOT NULL,
    CONSTRAINT [PK_PackageCategoryTable] PRIMARY KEY ([id])
);
GO

CREATE TABLE [TopUpOrderRecordsTable] (
    [id] nvarchar(50) NOT NULL,
    [AccountId] nvarchar(max) NULL,
    [TopUpAmount] nvarchar(max) NULL,
    [PackageId] nvarchar(max) NULL,
    [Status] nvarchar(max) NULL,
    [TopUpTime] datetime2 NULL,
    [isDelete] bit NOT NULL,
    CONSTRAINT [PK_TopUpOrderRecordsTable] PRIMARY KEY ([id])
);
GO

CREATE TABLE [VpsServerTable] (
    [id] nvarchar(50) NOT NULL,
    [ServerName] nvarchar(250) NULL,
    [Country] nvarchar(50) NULL,
    [Host] nvarchar(250) NULL,
    [SshPort] int NOT NULL,
    [SshUser] nvarchar(100) NULL,
    [SshPassword] nvarchar(500) NULL,
    [WireGuardInterface] nvarchar(50) NULL,
    [ServerPublicKey] nvarchar(500) NULL,
    [ServerPrivateKey] nvarchar(500) NULL,
    [Endpoint] nvarchar(250) NULL,
    [Port] nvarchar(10) NULL,
    [Subnet] nvarchar(50) NULL,
    [DNS] nvarchar(100) NULL,
    [AllowedIPs] nvarchar(100) NULL,
    [IsOnline] bit NOT NULL,
    [isDelete] bit NOT NULL,
    CONSTRAINT [PK_VpsServerTable] PRIMARY KEY ([id])
);
GO

CREATE TABLE [VpsServerPackageCategoryTable] (
    [PackageCategoriesid] nvarchar(50) NOT NULL,
    [VpsServersid] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_VpsServerPackageCategoryTable] PRIMARY KEY ([PackageCategoriesid], [VpsServersid]),
    CONSTRAINT [FK_VpsServerPackageCategoryTable_PackageCategoryTable_PackageCategoriesid] FOREIGN KEY ([PackageCategoriesid]) REFERENCES [PackageCategoryTable] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_VpsServerPackageCategoryTable_VpsServerTable_VpsServersid] FOREIGN KEY ([VpsServersid]) REFERENCES [VpsServerTable] ([id]) ON DELETE CASCADE
);
GO

CREATE TABLE [WireGuardSlotTable] (
    [id] nvarchar(50) NOT NULL,
    [VpsServerId] nvarchar(50) NULL,
    [PrivateKey] nvarchar(500) NULL,
    [PublicKey] nvarchar(500) NULL,
    [ClientIP] nvarchar(50) NULL,
    [AssignedUserId] nvarchar(100) NULL,
    [AssignedAt] datetime2 NULL,
    [LastHeartbeat] datetime2 NULL,
    [isDelete] bit NOT NULL,
    CONSTRAINT [PK_WireGuardSlotTable] PRIMARY KEY ([id]),
    CONSTRAINT [FK_WireGuardSlotTable_VpsServerTable_VpsServerId] FOREIGN KEY ([VpsServerId]) REFERENCES [VpsServerTable] ([id])
);
GO

CREATE INDEX [IX_VpsServerPackageCategoryTable_VpsServersid] ON [VpsServerPackageCategoryTable] ([VpsServersid]);
GO

CREATE UNIQUE INDEX [IX_WireGuardSlotTable_VpsServerId_ClientIP] ON [WireGuardSlotTable] ([VpsServerId], [ClientIP]) WHERE [isDelete] = 0 AND [VpsServerId] IS NOT NULL AND [ClientIP] IS NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260604070039_InitialV03', N'8.0.0');
GO

COMMIT;
GO

