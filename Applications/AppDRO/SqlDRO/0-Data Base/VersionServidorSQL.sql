SELECT 
    SERVERPROPERTY('ProductVersion') AS ProductVersion,   -- versión interna (ej. 14.0.1000.169)
    SERVERPROPERTY('ProductLevel')   AS ProductLevel,     -- nivel de release (RTM, SP1, CU, etc.)
    SERVERPROPERTY('Edition')        AS Edition,          -- edición (Standard, Enterprise, Developer, etc.)
    SERVERPROPERTY('EngineEdition')  AS EngineEdition;  
GO
--Si ProductVersion empieza con 14. → es SQL Server 2017.
--Si empieza con 15. → es 2019.
--Si empieza con 16. → es 2022.
--Si empieza con 13. → es 2016.
