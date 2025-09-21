-- ==========================================================================================
-- PASO 1: Crear una clave maestra en la base de datos master (si no existe)
-- ==========================================================================================
Use master;
GO

IF NOT EXISTS (
    SELECT * FROM sys.symmetric_keys 
    WHERE name = '##MS_DatabaseMasterKey##'
)
BEGIN
    PRINT 'Creando clave maestra...';
    CREATE MASTER KEY ENCRYPTION BY PASSWORD = 'Faulkner!Sound*and*Fury';  
END
ELSE
BEGIN
    PRINT 'La clave maestra ya existe. Continuando...';
END
GO

-- ==========================================================================================
-- PASO 2: Crear un certificado para proteger la DEK
-- ==========================================================================================
CREATE CERTIFICATE CertificadoBoschTDE
WITH SUBJECT = 'Certificado TDE Bosch';
GO

-- ==========================================================================================
-- PASO 3: Backup del certificado
-- ==========================================================================================
Use master;
GO
BACKUP CERTIFICATE Certificado256BytesTDE
TO FILE = 'C:\SQL\Certs\Certificado256BytesTDE.cer'
WITH PRIVATE KEY (
    FILE = 'C:\SQL\Certs\Certificado256BytesTDE.key',
    ENCRYPTION BY PASSWORD = 'Ugolino!della*Gherardesca*2025'
);
GO
