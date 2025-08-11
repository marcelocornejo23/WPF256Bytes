USE [256DRO]
GO
ALTER DATABASE [256DRO]
SET RECOVERY SIMPLE;
GO
DBCC SHRINKFILE ([256DRO_Log], 1);
GO
ALTER DATABASE [256DRO]
SET RECOVERY FULL;
GO

DBCC SHRINKDATABASE(N'256DRO' )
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

-- LISTA DE INDICES
SELECT 
     TableName = t.name,
     IndexName = ind.name,
     IndexId = ind.index_id,
     ColumnId = ic.index_column_id,
     ColumnName = col.name,
     ind.*,
     ic.*,
     col.* 
FROM 
     sys.indexes ind 
INNER JOIN 
     sys.index_columns ic ON  ind.object_id = ic.object_id and ind.index_id = ic.index_id 
INNER JOIN 
     sys.columns col ON ic.object_id = col.object_id and ic.column_id = col.column_id 
INNER JOIN 
     sys.tables t ON ind.object_id = t.object_id 
WHERE 
     ind.is_primary_key = 0 
     AND ind.is_unique = 0 
     AND ind.is_unique_constraint = 0 
     AND t.is_ms_shipped = 0 
ORDER BY 
     t.name, ind.name, ind.index_id, ic.index_column_id;

-- CONVERT

Set Doc=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),

Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),VacationsDateIni,112)

EXECUTE sp_unbindefault N'sal.Orders.RetCauseID'
Alter Table sal.Orders
	Drop Column RetCauseID
GO

DECLARE @MAX INT
SELECT @MAX=ISNULL(MAX(PaperTypeID),0) From [dbo].[PaperTypes]
DBCC CHECKIDENT ('[dbo].[PaperTypes]', RESEED,@MAX)
GO

Select Count(*) Over() As TotalRecords From pro.Products