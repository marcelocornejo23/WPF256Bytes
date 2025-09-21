-- ===============================
-- Configura estos valores primero
-- ===============================
DECLARE @DatabaseName SYSNAME = N'256ASP'; -- Nombre de tu base
DECLARE @CertName SYSNAME = N'Certificado256BytesTDE'; -- Nombre del certificado TDE
DECLARE @LogBackupPath NVARCHAR(260) = N'C:\SQL\Backs\256ASP_LogBackup.trn'; -- Ruta para backup log

-- ===============================
-- Paso 1: Verificar modelo de recuperación
-- ===============================
DECLARE @RecoveryModelDesc NVARCHAR(60);
SELECT @RecoveryModelDesc = recovery_model_desc
FROM sys.databases
WHERE name = @DatabaseName;

PRINT 'Modelo de recuperación actual: ' + @RecoveryModelDesc;

-- Si es SIMPLE, cambiar a FULL
IF @RecoveryModelDesc = 'SIMPLE'
BEGIN
    PRINT 'Cambiando modelo de recuperación a FULL...';
    EXEC('ALTER DATABASE [' + @DatabaseName + '] SET RECOVERY FULL');
END

-- ===============================
-- Paso 2: Hacer backup del log de transacciones
-- ===============================
PRINT 'Realizando backup del log de transacciones...';
EXEC('BACKUP LOG [' + @DatabaseName + '] TO DISK = ''' + @LogBackupPath + ''' WITH INIT');

-- ===============================
-- Paso 3: Crear Database Encryption Key (si no existe)
-- ===============================
IF NOT EXISTS (
    SELECT * FROM sys.dm_database_encryption_keys
    WHERE database_id = DB_ID(@DatabaseName)
)
BEGIN
    PRINT 'Creando Database Encryption Key...';
    EXEC('USE [' + @DatabaseName + ']; 
          CREATE DATABASE ENCRYPTION KEY 
          WITH ALGORITHM = AES_256 
          ENCRYPTION BY SERVER CERTIFICATE [' + @CertName + '];');
END
ELSE
BEGIN
    PRINT 'La Database Encryption Key ya existe.';
END

-- ===============================
-- Paso 4: Activar cifrado TDE
-- ===============================
PRINT 'Activando cifrado (TDE)...';
EXEC('ALTER DATABASE [' + @DatabaseName + '] SET ENCRYPTION ON;');

-- ===============================
-- Paso 5: Verificar estado de cifrado
-- ===============================
PRINT 'Estado actual de cifrado:';
SELECT
    db.name AS [Database],
    dek.encryption_state,
    CASE dek.encryption_state
        WHEN 0 THEN 'Sin cifrado'
        WHEN 1 THEN 'Descifrada'
        WHEN 2 THEN 'En proceso de cifrado'
        WHEN 3 THEN 'Cifrada'
        WHEN 4 THEN 'En proceso de descifrado'
        WHEN 5 THEN 'Esperando log backup'
        WHEN 6 THEN 'Cifrado interrumpido'
        ELSE 'Desconocido'
    END AS Estado,
    dek.percent_complete,
    dek.key_algorithm,
    dek.key_length
FROM sys.databases db
LEFT JOIN sys.dm_database_encryption_keys dek
    ON db.database_id = dek.database_id
WHERE db.name = @DatabaseName;
GO


?? Requisitos previos

Antes de ejecutar este script, asegúrate de:

Haber creado el certificado TDE en la base de datos master:

USE master;
GO
CREATE CERTIFICATE CertificadoTDE
WITH SUBJECT = 'Certificado para TDE';
GO


--REQUISITOS PREVIOS
--Tener creada la carpeta especificada en @LogBackupPath (ej. C:\Backups\).
--¿Quieres que también cree el certificado automáticamente si no existe?

--A continuación tienes un script totalmente automatizado, que Automáticamente:
--Verifica si el certificado CertificadoTDE existe en master
--Lo crea si no existe
--Verifica y ajusta el modelo de recuperación a FULL si es necesario
--Hace backup del log para limpiar cambios pendientes
--Crea la Database Encryption Key (si no existe)
--Activa TDE
--Muestra el estado final del cifrado