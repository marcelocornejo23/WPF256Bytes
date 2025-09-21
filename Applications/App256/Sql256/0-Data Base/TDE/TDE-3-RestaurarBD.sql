-- ==========================================================================================
-- PASO 1: Copiar los archivos del certificado en el otro servidro
-- ==========================================================================================

--Desde el servidor original, ya deberías haber ejecutado:

--BACKUP CERTIFICATE CertificadoTDE
--TO FILE = 'C:\SQL\Certificate\CertificadoTDE.cer'
--WITH PRIVATE KEY (
--    FILE = 'C:\SQL\Certificate\CertificadoTDE.key',
--    ENCRYPTION BY PASSWORD = 'Brave!New*World*2025'

--Copia esos dos archivos al nuevo servidor, por ejemplo en C:\Certs\.


-- ==========================================================================================
-- PASO 2: En el nuevo servidor: crea la clave maestra en master (si no existe)
-- ==========================================================================================
USE master;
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
-- PASO 3: Restaura el certificado con su clave privada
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
--Esto importa el certificado original, que SQL Server necesita para descifrar 
--la Database Encryption Key (DEK) al restaurar la base.

-- ==========================================================================================
-- PASO 4: Ahora puedes restaurar la base de datos
-- ==========================================================================================
RESTORE DATABASE MiBaseDeDatos
FROM DISK = 'C:\SQL\Backs\256ASP.bak'
WITH MOVE '256ASP_Data' TO 'D:\SQL\Data\256ASP.mdf',
     MOVE '256ASP_Log' TO 'D:\SQL\Data\256ASP.ldf';
GO
--Si todo está bien, la restauración se completará y la base estará funcional.

--Importante

--NO puedes restaurar una base cifrada si el certificado no está presente y correcto.
--El nombre del certificado en el nuevo servidor debe ser el mismo que en el original.
--Haz backup del certificado y su clave siempre que uses TDE.

-- ==========================================================================================
-- PASO 4: Si no conoces los nombres lógicos del MDF y LDF, puedes usar:
-- ==========================================================================================
RESTORE FILELISTONLY
FROM DISK = 'C:\SQL\Backs\256ASP.bak';
GO
