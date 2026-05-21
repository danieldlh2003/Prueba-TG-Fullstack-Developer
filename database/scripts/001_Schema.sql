-- Production Tracking - Tecnoglass
-- SQL Server schema

IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'ProductionTracking')
BEGIN
    CREATE DATABASE ProductionTracking;
END
GO

USE ProductionTracking;
GO

-- Roles de aplicación (catálogo)
IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles (
        Id          TINYINT       NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
        Code        NVARCHAR(32)  NOT NULL,
        Name        NVARCHAR(64)  NOT NULL,
        CONSTRAINT UQ_Roles_Code UNIQUE (Code)
    );
END
GO

IF OBJECT_ID(N'dbo.Stations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Stations (
        Id              TINYINT       NOT NULL CONSTRAINT PK_Stations PRIMARY KEY,
        Code            NVARCHAR(32)  NOT NULL,
        Name            NVARCHAR(64)  NOT NULL,
        SequenceOrder   TINYINT       NOT NULL,
        IsActive        BIT           NOT NULL CONSTRAINT DF_Stations_IsActive DEFAULT (1),
        CONSTRAINT UQ_Stations_Code UNIQUE (Code),
        CONSTRAINT UQ_Stations_SequenceOrder UNIQUE (SequenceOrder),
        CONSTRAINT CK_Stations_SequenceOrder CHECK (SequenceOrder BETWEEN 1 AND 4)
    );
END
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id              INT             IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username        NVARCHAR(64)    NOT NULL,
        PasswordHash    NVARCHAR(256)   NOT NULL,
        DisplayName     NVARCHAR(128)   NOT NULL,
        RoleId          TINYINT         NOT NULL,
        IsActive        BIT             NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
        CreatedAtUtc    DATETIME2(3)    NOT NULL CONSTRAINT DF_Users_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_Users_Username UNIQUE (Username),
        CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles (Id)
    );

    CREATE INDEX IX_Users_RoleId ON dbo.Users (RoleId) INCLUDE (Username, IsActive);
END
GO

IF OBJECT_ID(N'dbo.ProductionOrders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductionOrders (
        Id                  INT             IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductionOrders PRIMARY KEY,
        OrderNumber         NVARCHAR(32)    NOT NULL,
        Description         NVARCHAR(256)   NULL,
        PlannedWindowCount  INT             NOT NULL,
        StatusCode          NVARCHAR(32)    NOT NULL,
        CreatedAtUtc        DATETIME2(3)    NOT NULL CONSTRAINT DF_ProductionOrders_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        StartedAtUtc        DATETIME2(3)    NULL,
        CompletedAtUtc      DATETIME2(3)    NULL,
        CreatedByUserId     INT             NULL,
        CONSTRAINT UQ_ProductionOrders_OrderNumber UNIQUE (OrderNumber),
        CONSTRAINT CK_ProductionOrders_PlannedWindowCount CHECK (PlannedWindowCount > 0),
        CONSTRAINT CK_ProductionOrders_StatusCode CHECK (StatusCode IN (N'Pending', N'InProgress', N'Completed', N'Cancelled')),
        CONSTRAINT FK_ProductionOrders_Users FOREIGN KEY (CreatedByUserId) REFERENCES dbo.Users (Id)
    );

    CREATE INDEX IX_ProductionOrders_StatusCode ON dbo.ProductionOrders (StatusCode) INCLUDE (OrderNumber, CompletedAtUtc);
END
GO

IF OBJECT_ID(N'dbo.Windows', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Windows (
        Id                  INT                 IDENTITY(1,1) NOT NULL CONSTRAINT PK_Windows PRIMARY KEY,
        PublicId            UNIQUEIDENTIFIER    NOT NULL,
        ProductionOrderId   INT                 NOT NULL,
        WindowSequence      INT                 NOT NULL,
        QrPayload           NVARCHAR(512)       NOT NULL,
        CurrentStationId              TINYINT             NULL,
        LastCompletedStationSequence  TINYINT             NOT NULL CONSTRAINT DF_Windows_LastCompleted DEFAULT (0),
        StatusCode                    NVARCHAR(32)        NOT NULL,
        CreatedAtUtc        DATETIME2(3)        NOT NULL CONSTRAINT DF_Windows_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        CompletedAtUtc      DATETIME2(3)        NULL,
        CONSTRAINT UQ_Windows_PublicId UNIQUE (PublicId),
        CONSTRAINT UQ_Windows_Order_Sequence UNIQUE (ProductionOrderId, WindowSequence),
        CONSTRAINT CK_Windows_StatusCode CHECK (StatusCode IN (N'Created', N'InProduction', N'Completed')),
        CONSTRAINT FK_Windows_ProductionOrders FOREIGN KEY (ProductionOrderId) REFERENCES dbo.ProductionOrders (Id),
        CONSTRAINT FK_Windows_Stations FOREIGN KEY (CurrentStationId) REFERENCES dbo.Stations (Id)
    );

    CREATE INDEX IX_Windows_ProductionOrderId ON dbo.Windows (ProductionOrderId) INCLUDE (StatusCode, CurrentStationId);
    CREATE INDEX IX_Windows_PublicId ON dbo.Windows (PublicId) INCLUDE (ProductionOrderId, StatusCode, CurrentStationId);
    CREATE INDEX IX_Windows_CurrentStationId ON dbo.Windows (CurrentStationId) WHERE CurrentStationId IS NOT NULL;
END
GO

IF OBJECT_ID(N'dbo.WindowMovementHistory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WindowMovementHistory (
        Id                  BIGINT          IDENTITY(1,1) NOT NULL CONSTRAINT PK_WindowMovementHistory PRIMARY KEY,
        WindowId            INT             NOT NULL,
        FromStationId       TINYINT         NULL,
        ToStationId         TINYINT         NULL,
        ActionCode          NVARCHAR(32)    NOT NULL,
        Notes               NVARCHAR(500)   NULL,
        PerformedByUserId   INT             NOT NULL,
        PerformedAtUtc      DATETIME2(3)    NOT NULL CONSTRAINT DF_WindowMovementHistory_PerformedAtUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT CK_WindowMovementHistory_ActionCode CHECK (ActionCode IN (
            N'OrderCreated', N'WindowCreated', N'StationStarted', N'StationCompleted', N'ProductionCompleted'
        )),
        CONSTRAINT FK_WindowMovementHistory_Windows FOREIGN KEY (WindowId) REFERENCES dbo.Windows (Id),
        CONSTRAINT FK_WindowMovementHistory_FromStation FOREIGN KEY (FromStationId) REFERENCES dbo.Stations (Id),
        CONSTRAINT FK_WindowMovementHistory_ToStation FOREIGN KEY (ToStationId) REFERENCES dbo.Stations (Id),
        CONSTRAINT FK_WindowMovementHistory_Users FOREIGN KEY (PerformedByUserId) REFERENCES dbo.Users (Id)
    );

    CREATE INDEX IX_WindowMovementHistory_WindowId ON dbo.WindowMovementHistory (WindowId, PerformedAtUtc DESC);
    CREATE INDEX IX_WindowMovementHistory_PerformedAtUtc ON dbo.WindowMovementHistory (PerformedAtUtc DESC);
END
GO
