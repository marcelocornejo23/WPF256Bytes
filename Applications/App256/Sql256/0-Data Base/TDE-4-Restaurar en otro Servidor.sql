-- ==========================================================================================
-- PASO 1: Crear una clave maestra en la base de datos master (en el nuevo servidor si no existe)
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
-- PASO 2: Crear el certificado que se genero en el servidor original
-- ==========================================================================================
Use master;
GO
CREATE CERTIFICATE Certificado256BytesTDE
FROM FILE = 'C:\SQL\Certs\Certificado256BytesTDE.cer'
WITH PRIVATE KEY (
    FILE = 'C:\SQL\Certs\Certificado256BytesTDE.key',
    DECRYPTION BY PASSWORD = 'Brave!New*World*2025'
);
GO

-- ==========================================================================================
-- PASO 3: Vefificar la existencia del certificado
-- ==========================================================================================
SELECT name FROM sys.certificates; 
GO

-- ==========================================================================================
-- PASO 4: Restaurar Backup
-- ==========================================================================================
RESTORE FILELISTONLY
FROM DISK = 'C:\SQL\Back\256ASP.bak';
GO
--este error daria si antes no se restauro el certificado origianl del backup
--Cannot find server certificate with thumbprint '0x160BACD96EFAC90070A642E4C5D425C1745F79E7'.