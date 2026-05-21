-- OPCIONAL. No ejecutar en instalacion limpia si ya corriste 002_Seed.sql (el admin ya tiene hash valido).
-- Usar solo si el login falla: corrige el hash de admin / Admin123!
USE ProductionTracking;
GO

UPDATE dbo.Users
SET PasswordHash = N'$2a$11$hqP44creGW67lYI.vH20e.4OJpeIAqwJkrYbrtUpADlMX.UkIoxsO'
WHERE Username = N'admin';
GO
