Select Count(*) Over() As TotalRecords From pro.Products

-- crea otra tabla
select * into [tmp].[Products] from pro.Products


--busca en stored procedures and function
SELECT ROUTINE_NAME, ROUTINE_DEFINITION,ROUTINE_TYPE
    FROM INFORMATION_SCHEMA.ROUTINES 
    WHERE ROUTINE_DEFINITION LIKE '%ExpDate%' 
    AND (ROUTINE_TYPE='PROCEDURE' OR ROUTINE_TYPE='FUNCTION')
--tipos de routine
SELECT ROUTINE_TYPE
    FROM INFORMATION_SCHEMA.ROUTINES 
	GROUP BY ROUTINE_TYPE
--busca solo en stored procedure
SELECT OBJECT_NAME(id) 
    FROM SYSCOMMENTS 
    WHERE [text] LIKE '%ExpDate%' 
    AND OBJECTPROPERTY(id, 'IsProcedure') = 1 
    GROUP BY OBJECT_NAME(id)
--busca solo en stored procedure
SELECT OBJECT_NAME(object_id)
    FROM sys.sql_modules
    WHERE OBJECTPROPERTY(object_id, 'IsProcedure') = 1
    AND definition LIKE '%ExpDate%'
--busca en todos lados
SELECT OBJECT_NAME(object_id)
    FROM sys.sql_modules
    WHERE definition LIKE '%ExpDate%'
GO

-- CAST
SELECT CAST(
             CASE 
                  WHEN Obsolete = 'N' or InStock = 'Y' 
                     THEN 1 
                  ELSE 0 
             END AS bit) as Saleable, * 
FROM Product
--IIF
SELECT IIF(Obsolete = 'N' or InStock = 'Y', 1, 0) as Saleable, * FROM Product
GO

--Buscar columna en una table
SELECT      c.name  AS 'ColumnName'
            ,t.name AS 'TableName'
FROM        sys.columns c
JOIN        sys.tables  t   ON c.object_id = t.object_id
WHERE       c.name LIKE '%ExpDate%'
ORDER BY    TableName,ColumnName;

--BUSCAR columna en una tabla o vista
SELECT      COLUMN_NAME AS 'ColumnName'
            ,TABLE_NAME AS  'TableName'
FROM        INFORMATION_SCHEMA.COLUMNS
WHERE       COLUMN_NAME LIKE '%ExpDate%'
ORDER BY    TableName  ,ColumnName;
