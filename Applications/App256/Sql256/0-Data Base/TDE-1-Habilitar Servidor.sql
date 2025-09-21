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
    CREATE MASTER KEY ENCRYPTION BY PASSWORD = 'TlonUqbarOrbisTertius';  
END
ELSE
BEGIN
    PRINT 'La clave maestra ya existe. Continuando...';
END
GO

-- ==========================================================================================
-- PASO 2: Crear un certificado para proteger la DEK
-- ==========================================================================================
CREATE CERTIFICATE Certificado256BytesTDE
WITH SUBJECT = 'Certificado TDE 256Bytes';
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
    ENCRYPTION BY PASSWORD = 'Brave!New*World*2025'
);
GO
