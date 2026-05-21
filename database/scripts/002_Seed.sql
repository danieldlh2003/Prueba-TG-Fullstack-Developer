USE ProductionTracking;
GO

MERGE dbo.Roles AS target
USING (VALUES
    (1, N'Operator',   N'Operador de línea'),
    (2, N'Supervisor', N'Supervisor de producción')
) AS source (Id, Code, Name)
ON target.Id = source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, Code, Name) VALUES (source.Id, source.Code, source.Name);
GO

MERGE dbo.Stations AS target
USING (VALUES
    (1, N'Corte',    N'Corte',    1),
    (2, N'Troquel',  N'Troquel',  2),
    (3, N'Ensamble', N'Ensamble', 3),
    (4, N'Empaque',  N'Empaque',  4)
) AS source (Id, Code, Name, SequenceOrder)
ON target.Id = source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, Code, Name, SequenceOrder) VALUES (source.Id, source.Code, source.Name, source.SequenceOrder);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, DisplayName, RoleId, IsActive)
    VALUES (
        N'admin',
        N'$2a$11$hqP44creGW67lYI.vH20e.4OJpeIAqwJkrYbrtUpADlMX.UkIoxsO',
        N'Administrador',
        2,
        1
    );
END
GO
