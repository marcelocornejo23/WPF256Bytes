-- ==========================================================================================
-- PASO 1: Desactivar el cifrado en la base de datos
-- ==========================================================================================
ALTER DATABASE [256ASP]
SET ENCRYPTION OFF;
GO

-- ==========================================================================================
-- PASO 2: Verifica que se haya completado el descifrado
--          encryption_state = 1 significa "descifrado"
-- ==========================================================================================
SELECT
    db.name,
    dek.encryption_state,
    dek.percent_complete
FROM
    sys.databases db
LEFT JOIN
    sys.dm_database_encryption_keys dek
ON
    db.database_id = dek.database_id
WHERE
    db.name = '256ASP';
GO

-- ==========================================================================================
-- PASO 3: Luego puedes eliminar la DEK y el certificado si ya no se usarán
-- ==========================================================================================
USE [256ASP]
GO
DROP DATABASE ENCRYPTION KEY;
GO

-- ==========================================================================================
-- PASO 3: Luego puedes eliminar la DEK y el certificado si ya no se usarán
-- ==========================================================================================
USE master;
GO
SELECT name FROM sys.certificates;  --aqui vemos el certificado
GO
DROP CERTIFICATE Certificado256BytesTDE;    --aqui lo eliminamos
GO
SELECT name FROM sys.certificates;  --aqui verificamos q fue eliminado
GO
