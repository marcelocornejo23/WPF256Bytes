-- ==========================================================================================
-- TDE es una solución simple y efectiva para cifrado a nivel de base de datos y backups. 
-- No es la herramienta más granular, pero es poderosa cuando se necesita una solución rápida, 
-- transparente y que proteja los datos en disco ante accesos físicos no autorizados.

-- Sí deberías usar TDE si...
-- Quieres cumplir con políticas de seguridad de datos o regulaciones.
-- Tu equipo no quiere tocar la aplicación (TDE es transparente).
-- Tienes que cifrar backups automáticamente.
-- Usas discos que podrían estar expuestos (cloud, portátiles, entornos compartidos).

-- No es suficiente si...
-- Necesitas proteger columnas específicas (como tarjetas de crédito) de accesos internos.
-- Quieres proteger datos en tránsito (usa TLS para eso).
-- No tienes forma de guardar y respaldar el certificado TDE de forma segura.
-- ==========================================================================================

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
-- PASO 3: Crear la Database Encryption Key (DEK) en la base de datos que quieres cifrar
-- ==========================================================================================
USE [256ASP]
GO
CREATE DATABASE ENCRYPTION KEY
WITH ALGORITHM = AES_256
ENCRYPTION BY SERVER CERTIFICATE Certificado256BytesTDE;
GO

-- ==========================================================================================
-- PASO 4: Habilitar el cifrado en la base de datos
-- ==========================================================================================
ALTER DATABASE [256ASP]
SET ENCRYPTION ON;
GO

--This command requires a database encryption scan on database '256ASP'. However, 
--the database has changes from previous encryption scans that are pending log backup. 
--Take a log backup and retry the command.Msg 5069, Level 16, State 1, Line 41
--ALTER DATABASE statement failed.

--Este error indica que SQL Server ya intentó cifrar la base de datos anteriormente, 
--pero el proceso no se completó correctamente, y ahora hay cambios pendientes de registro 
--que deben ser respaldados (log de transacciones).

--Específicamente: SQL Server ya empezó el proceso de TDE anteriormente.
--Para continuar o reiniciarlo, necesitas hacer un respaldo del log de transacciones 
--para liberar esos cambios pendientes.
--Hasta que no hagas ese log backup, no puedes volver a activar el cifrado.

--BACKUP LOG [256ASP]
--TO DISK = 'C:\SQL\Backs\256ASP_LogBackup.trn';
--GO

-- ==========================================================================================
-- PASO 5: Verificar estado del cifrado
-- ==========================================================================================
SELECT
    db.name,
    db.is_encrypted,
    dm.encryption_state,
    dm.percent_complete,
    dm.key_algorithm,
    dm.key_length
FROM
    sys.databases db
LEFT JOIN
    sys.dm_database_encryption_keys dm
    ON db.database_id = dm.database_id;
GO

-- ==========================================================================================
-- PASO 6: Verifica la existencia del certificado
-- ==========================================================================================
Use master;
GO
SELECT name FROM sys.certificates;
GO

-- ==========================================================================================
-- PASO 7: Backup del certificado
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
