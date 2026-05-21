USE ProductionTracking;
GO

-- ========== AUTH ==========

CREATE OR ALTER PROCEDURE dbo.usp_User_GetByUsername
    @Username NVARCHAR(64)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.Id, u.Username, u.PasswordHash, u.DisplayName, u.RoleId, r.Code AS RoleCode, u.IsActive
    FROM dbo.Users u
    INNER JOIN dbo.Roles r ON r.Id = u.RoleId
    WHERE u.Username = @Username AND u.IsActive = 1;
END
GO

-- ========== STATIONS ==========

CREATE OR ALTER PROCEDURE dbo.usp_Station_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Code, Name, SequenceOrder, IsActive
    FROM dbo.Stations
    WHERE IsActive = 1
    ORDER BY SequenceOrder;
END
GO

-- ========== PRODUCTION ORDERS ==========

CREATE OR ALTER PROCEDURE dbo.usp_ProductionOrder_Create
    @OrderNumber         NVARCHAR(32),
    @Description         NVARCHAR(256) = NULL,
    @PlannedWindowCount  INT,
    @CreatedByUserId     INT = NULL,
    @NewId               INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF EXISTS (SELECT 1 FROM dbo.ProductionOrders WHERE OrderNumber = @OrderNumber)
    BEGIN
        THROW 51000, N'El número de orden ya existe.', 1;
    END

    INSERT INTO dbo.ProductionOrders (OrderNumber, Description, PlannedWindowCount, StatusCode, CreatedByUserId)
    VALUES (@OrderNumber, @Description, @PlannedWindowCount, N'Pending', @CreatedByUserId);

    SET @NewId = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ProductionOrder_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT po.Id, po.OrderNumber, po.Description, po.PlannedWindowCount, po.StatusCode,
           po.CreatedAtUtc, po.StartedAtUtc, po.CompletedAtUtc, po.CreatedByUserId,
           (SELECT COUNT(*) FROM dbo.Windows w WHERE w.ProductionOrderId = po.Id) AS ActualWindowCount,
           (SELECT COUNT(*) FROM dbo.Windows w WHERE w.ProductionOrderId = po.Id AND w.StatusCode = N'Completed') AS CompletedWindowCount
    FROM dbo.ProductionOrders po
    WHERE po.Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ProductionOrder_GetAll
    @StatusCode NVARCHAR(32) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT po.Id, po.OrderNumber, po.Description, po.PlannedWindowCount, po.StatusCode,
           po.CreatedAtUtc, po.StartedAtUtc, po.CompletedAtUtc,
           (SELECT COUNT(*) FROM dbo.Windows w WHERE w.ProductionOrderId = po.Id) AS ActualWindowCount,
           (SELECT COUNT(*) FROM dbo.Windows w WHERE w.ProductionOrderId = po.Id AND w.StatusCode = N'Completed') AS CompletedWindowCount
    FROM dbo.ProductionOrders po
    WHERE (@StatusCode IS NULL OR po.StatusCode = @StatusCode)
    ORDER BY po.CreatedAtUtc DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ProductionOrder_UpdateStatus
    @Id INT,
    @StatusCode NVARCHAR(32),
    @StartedAtUtc DATETIME2(3) = NULL,
    @CompletedAtUtc DATETIME2(3) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ProductionOrders
    SET StatusCode = @StatusCode,
        StartedAtUtc = COALESCE(@StartedAtUtc, StartedAtUtc),
        CompletedAtUtc = COALESCE(@CompletedAtUtc, CompletedAtUtc)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ProductionOrder_TryComplete
    @ProductionOrderId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Planned INT, @Total INT, @Completed INT;

    SELECT @Planned = PlannedWindowCount FROM dbo.ProductionOrders WHERE Id = @ProductionOrderId;

    SELECT @Total = COUNT(*) FROM dbo.Windows WHERE ProductionOrderId = @ProductionOrderId;
    SELECT @Completed = COUNT(*) FROM dbo.Windows WHERE ProductionOrderId = @ProductionOrderId AND StatusCode = N'Completed';

    IF @Total >= @Planned AND @Completed = @Total AND @Total > 0
    BEGIN
        UPDATE dbo.ProductionOrders
        SET StatusCode = N'Completed', CompletedAtUtc = SYSUTCDATETIME()
        WHERE Id = @ProductionOrderId AND StatusCode <> N'Completed';
    END
END
GO

-- ========== WINDOWS ==========

CREATE OR ALTER PROCEDURE dbo.usp_Window_CreateBatch
    @ProductionOrderId INT,
    @Count INT,
    @CreatedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Planned INT, @Existing INT, @i INT = 1, @PublicId UNIQUEIDENTIFIER, @QrPayload NVARCHAR(512), @WindowId INT;

    SELECT @Planned = PlannedWindowCount FROM dbo.ProductionOrders WHERE Id = @ProductionOrderId;
    IF @Planned IS NULL THROW 51001, N'Orden de producción no encontrada.', 1;

    SELECT @Existing = COUNT(*) FROM dbo.Windows WHERE ProductionOrderId = @ProductionOrderId;
    IF @Existing + @Count > @Planned
        THROW 51002, N'La cantidad de ventanas excede lo planificado para la orden.', 1;

    WHILE @i <= @Count
    BEGIN
        SET @PublicId = NEWID();
        SET @QrPayload = CONCAT(N'WINDOW:', CONVERT(NVARCHAR(36), @PublicId));

        INSERT INTO dbo.Windows (PublicId, ProductionOrderId, WindowSequence, QrPayload, StatusCode)
        VALUES (@PublicId, @ProductionOrderId, @Existing + @i, @QrPayload, N'Created');

        SET @WindowId = SCOPE_IDENTITY();

        INSERT INTO dbo.WindowMovementHistory (WindowId, FromStationId, ToStationId, ActionCode, PerformedByUserId, Notes)
        VALUES (@WindowId, NULL, NULL, N'WindowCreated', @CreatedByUserId, N'Ventana registrada en lote');

        SET @i = @i + 1;
    END

    IF EXISTS (SELECT 1 FROM dbo.ProductionOrders WHERE Id = @ProductionOrderId AND StatusCode = N'Pending')
    BEGIN
        UPDATE dbo.ProductionOrders SET StatusCode = N'InProgress', StartedAtUtc = SYSUTCDATETIME()
        WHERE Id = @ProductionOrderId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Window_GetByPublicId
    @PublicId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT w.Id, w.PublicId, w.ProductionOrderId, po.OrderNumber, w.WindowSequence, w.QrPayload,
           w.CurrentStationId, s.Code AS CurrentStationCode, s.Name AS CurrentStationName, s.SequenceOrder AS CurrentStationSequence,
           w.StatusCode, w.CreatedAtUtc, w.CompletedAtUtc
    FROM dbo.Windows w
    INNER JOIN dbo.ProductionOrders po ON po.Id = w.ProductionOrderId
    LEFT JOIN dbo.Stations s ON s.Id = w.CurrentStationId
    WHERE w.PublicId = @PublicId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Window_GetByProductionOrder
    @ProductionOrderId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT w.Id, w.PublicId, w.ProductionOrderId, w.WindowSequence, w.QrPayload,
           w.CurrentStationId, s.Code AS CurrentStationCode, s.Name AS CurrentStationName,
           w.StatusCode, w.CreatedAtUtc, w.CompletedAtUtc
    FROM dbo.Windows w
    LEFT JOIN dbo.Stations s ON s.Id = w.CurrentStationId
    WHERE w.ProductionOrderId = @ProductionOrderId
    ORDER BY w.WindowSequence;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Window_GetDashboardSummary
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.Id AS StationId, s.Code AS StationCode, s.Name AS StationName, s.SequenceOrder,
           COUNT(w.Id) AS WindowsInStation
    FROM dbo.Stations s
    LEFT JOIN dbo.Windows w ON w.CurrentStationId = s.Id AND w.StatusCode = N'InProduction'
    WHERE s.IsActive = 1
    GROUP BY s.Id, s.Code, s.Name, s.SequenceOrder
    ORDER BY s.SequenceOrder;

    SELECT COUNT(*) AS ActiveOrders FROM dbo.ProductionOrders WHERE StatusCode = N'InProgress';
    SELECT COUNT(*) AS PendingWindows FROM dbo.Windows WHERE StatusCode IN (N'Created', N'InProduction');
    SELECT COUNT(*) AS CompletedToday FROM dbo.Windows
    WHERE StatusCode = N'Completed' AND CompletedAtUtc >= CAST(SYSUTCDATETIME() AS DATE);

    SELECT
        po.Id AS OrderId,
        po.OrderNumber,
        po.StatusCode,
        po.PlannedWindowCount,
        (SELECT COUNT(*) FROM dbo.Windows w WHERE w.ProductionOrderId = po.Id) AS ActualWindowCount,
        (SELECT COUNT(*) FROM dbo.Windows w WHERE w.ProductionOrderId = po.Id AND w.StatusCode = N'Completed') AS CompletedWindowCount
    FROM dbo.ProductionOrders po
    WHERE po.StatusCode IN (N'Pending', N'InProgress')
    ORDER BY po.CreatedAtUtc DESC;
END
GO

-- Avance de estación con validación secuencial
CREATE OR ALTER PROCEDURE dbo.usp_Window_AdvanceStation
    @PublicId UNIQUEIDENTIFIER,
    @TargetStationId TINYINT,
    @UserId INT,
    @ActionCode NVARCHAR(32),
    @Notes NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @WindowId INT, @CurrentStationId TINYINT, @LastCompletedSeq TINYINT, @StatusCode NVARCHAR(32);
    DECLARE @TargetSequence TINYINT, @CurrentSequence TINYINT;
    DECLARE @HistoryFromId TINYINT, @HistoryToId TINYINT;

    SELECT @WindowId = w.Id, @CurrentStationId = w.CurrentStationId,
           @LastCompletedSeq = w.LastCompletedStationSequence, @StatusCode = w.StatusCode
    FROM dbo.Windows w WITH (UPDLOCK, ROWLOCK)
    WHERE w.PublicId = @PublicId;

    IF @WindowId IS NULL THROW 51010, N'Ventana no encontrada.', 1;
    IF @StatusCode = N'Completed' THROW 51011, N'La ventana ya finalizó producción.', 1;

    SELECT @TargetSequence = SequenceOrder FROM dbo.Stations WHERE Id = @TargetStationId AND IsActive = 1;
    IF @TargetSequence IS NULL THROW 51012, N'Estación destino inválida.', 1;

    IF @ActionCode = N'StationStarted'
    BEGIN
        IF @CurrentStationId IS NOT NULL
            THROW 51016, N'Ya hay una estación en curso. Complete antes de iniciar otra.', 1;

        IF @TargetSequence <> @LastCompletedSeq + 1
            THROW 51015, N'No puede saltar estaciones. Siguiente estación esperada inválida.', 1;

        IF @LastCompletedSeq > 0
            SELECT @HistoryFromId = Id FROM dbo.Stations WHERE SequenceOrder = @LastCompletedSeq;

        SET @HistoryToId = @TargetStationId;

        UPDATE dbo.Windows
        SET CurrentStationId = @TargetStationId, StatusCode = N'InProduction'
        WHERE Id = @WindowId;
    END
    ELSE IF @ActionCode = N'StationCompleted'
    BEGIN
        IF @CurrentStationId IS NULL
            THROW 51018, N'No hay estación activa para completar.', 1;

        IF @TargetStationId <> @CurrentStationId
            THROW 51014, N'Debe completar la estación actual.', 1;

        SELECT @CurrentSequence = SequenceOrder FROM dbo.Stations WHERE Id = @CurrentStationId;
        SET @HistoryFromId = @CurrentStationId;

        IF @CurrentSequence = 4
        BEGIN
            SET @HistoryToId = NULL;
            UPDATE dbo.Windows
            SET StatusCode = N'Completed', CompletedAtUtc = SYSUTCDATETIME(),
                CurrentStationId = NULL, LastCompletedStationSequence = 4
            WHERE Id = @WindowId;
        END
        ELSE
        BEGIN
            SELECT @HistoryToId = Id FROM dbo.Stations WHERE SequenceOrder = @CurrentSequence + 1;
            UPDATE dbo.Windows
            SET CurrentStationId = NULL, LastCompletedStationSequence = @CurrentSequence
            WHERE Id = @WindowId;
        END
    END
    ELSE
        THROW 51017, N'Acción no válida.', 1;

    INSERT INTO dbo.WindowMovementHistory (WindowId, FromStationId, ToStationId, ActionCode, PerformedByUserId, Notes)
    VALUES (@WindowId, @HistoryFromId, @HistoryToId, @ActionCode, @UserId, @Notes);

    DECLARE @OrderId INT;
    SELECT @OrderId = ProductionOrderId FROM dbo.Windows WHERE Id = @WindowId;
    EXEC dbo.usp_ProductionOrder_TryComplete @ProductionOrderId = @OrderId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_WindowMovement_GetByWindow
    @WindowId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT h.Id, h.WindowId, h.FromStationId, fs.Code AS FromStationCode,
           h.ToStationId, ts.Code AS ToStationCode, h.ActionCode, h.Notes,
           h.PerformedByUserId, u.DisplayName AS PerformedByDisplayName, h.PerformedAtUtc
    FROM dbo.WindowMovementHistory h
    LEFT JOIN dbo.Stations fs ON fs.Id = h.FromStationId
    LEFT JOIN dbo.Stations ts ON ts.Id = h.ToStationId
    INNER JOIN dbo.Users u ON u.Id = h.PerformedByUserId
    WHERE h.WindowId = @WindowId
    ORDER BY h.PerformedAtUtc ASC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_WindowMovement_GetByPublicId
    @PublicId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @WindowId INT;
    SELECT @WindowId = Id FROM dbo.Windows WHERE PublicId = @PublicId;
    IF @WindowId IS NULL RETURN;

    EXEC dbo.usp_WindowMovement_GetByWindow @WindowId = @WindowId;
END
GO
