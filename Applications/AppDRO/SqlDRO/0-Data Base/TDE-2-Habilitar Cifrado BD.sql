USE master;
GO

CREATE OR ALTER PROCEDURE sp_HabilitarTDE
    @DatabaseName SYSNAME,
    @CertName SYSNAME = 'CertificadoBoschTDE',
    @CertPassword NVARCHAR(128) = 'Ugolino!della*Gherardesca*2025',
    @LogBackupPath NVARCHAR(260) = N'C:\SQL\Back\Default_Log.trn',
    @CertFolder NVARCHAR(260) = N'C:\SQL\Certs'
With Encryption
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Crear certificado si no existe
    IF NOT EXISTS (SELECT * FROM sys.certificates WHERE name = @CertName)
    BEGIN
        IF NOT EXISTS (SELECT * FROM sys.symmetric_keys WHERE name = '##MS_DatabaseMasterKey##')
            CREATE MASTER KEY ENCRYPTION BY PASSWORD = 'TuPasswordFuerte123!';

        EXEC('CREATE CERTIFICATE [' + @CertName + '] WITH SUBJECT = ''Certificado para TDE''');

        DECLARE @cerFile NVARCHAR(260) = @CertFolder + '\' + @CertName + '.cer';
        DECLARE @keyFile NVARCHAR(260) = @CertFolder + '\' + @CertName + '.key';

        EXEC('BACKUP CERTIFICATE [' + @CertName + '] TO FILE = ''' + @cerFile + ''' 
              WITH PRIVATE KEY (FILE = ''' + @keyFile + ''', ENCRYPTION BY PASSWORD = ''' + @CertPassword + ''')');
    END

    -- 2. Ajustar recovery model si es necesario
    DECLARE @RecoveryModel NVARCHAR(60);
    SELECT @RecoveryModel = recovery_model_desc
    FROM sys.databases WHERE name = @DatabaseName;

    IF @RecoveryModel = 'SIMPLE'
        EXEC('ALTER DATABASE [' + @DatabaseName + '] SET RECOVERY FULL');

    -- 3. Hacer backup del log
    EXEC('BACKUP LOG [' + @DatabaseName + '] TO DISK = ''' + @LogBackupPath + ''' WITH INIT');

    -- 4. Crear DEK si no existe
    IF NOT EXISTS (
        SELECT * FROM sys.dm_database_encryption_keys
        WHERE database_id = DB_ID(@DatabaseName)
    )
    BEGIN
        EXEC('USE [' + @DatabaseName + ']; 
              CREATE DATABASE ENCRYPTION KEY 
              WITH ALGORITHM = AES_256 
              ENCRYPTION BY SERVER CERTIFICATE [' + @CertName + ']');
    END

    -- 5. Activar TDE
    EXEC('ALTER DATABASE [' + @DatabaseName + '] SET ENCRYPTION ON');

    -- 6. Verificar estado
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
END
GO

