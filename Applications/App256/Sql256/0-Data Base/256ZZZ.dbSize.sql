USE [256ZZZ]
GO
ALTER DATABASE [256ZZZ]
SET RECOVERY SIMPLE;
GO
DBCC SHRINKFILE ([256ZZZ_Log], 1);
GO
ALTER DATABASE [256ZZZ]
SET RECOVERY FULL;
GO

DBCC SHRINKDATABASE(N'256ZZZ' )
GO

--TAMALO DE LAS TABLAS --------------------------
SELECT 
        t.NAME AS NombreTabla,
        s.Name AS Esquema,
        p.rows AS NumFilas,
        SUM(a.total_pages) * 8 AS EspacioTotal_KB, 
        SUM(a.used_pages) * 8 AS EspacioUsado_KB, 
        (SUM(a.total_pages) - SUM(a.used_pages)) * 8 AS EspacioNoUsado_KB
FROM 
        sys.tables t
INNER JOIN      
        sys.indexes i ON t.OBJECT_ID = i.object_id
INNER JOIN 
        sys.partitions p ON i.object_id = p.OBJECT_ID AND i.index_id = p.index_id
INNER JOIN 
        sys.allocation_units a ON p.partition_id = a.container_id
LEFT OUTER JOIN 
        sys.schemas s ON t.schema_id = s.schema_id
WHERE 
        t.NAME NOT LIKE 'dt%' 
        AND t.is_ms_shipped = 0
        AND i.OBJECT_ID > 255 
GROUP BY 
        t.Name, s.Name, p.Rows
ORDER BY 
        EspacioUsado_KB desc  


--SELECT table_schema
--FROM INFORMATION_SCHEMA.TABLES
--Where table_type='BASE TABLE'
--Group By table_schema 


--Select a.table_schema,a.table_name,b.column_name,b.data_type,
--	b.column_default,b.character_maximum_length,b.numeric_precision
--From INFORMATION_SCHEMA.TABLES a
--Left Outer Join INFORMATION_SCHEMA.COLUMNS b On a.table_schema=b.table_schema 
--	and a.table_name=b.table_name 
--Where a.table_type='BASE TABLE'
--	and b.column_name<>'rowguid'
--	and lower(a.table_name)='customers'
--	and lower(a.table_name)='userlevels'
