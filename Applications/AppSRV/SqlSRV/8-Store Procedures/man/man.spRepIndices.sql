--PRIMARY KEY
Select
     TableName = t.name,
     IndexName = ind.name,
     IndexId = ind.index_id,
     ColumnId = ic.index_column_id,
     ColumnName = col.name,
     ind.*,
     ic.*,
     col.* 
From sys.indexes ind 
Inner Join sys.index_columns ic ON  ind.object_id = ic.object_id and ind.index_id = ic.index_id 
Inner Join sys.columns col ON ic.object_id = col.object_id and ic.column_id = col.column_id 
Inner Join sys.tables t ON ind.object_id = t.object_id 
Where ind.is_primary_key = 1
Order By t.name, ind.name, ind.index_id, ic.index_column_id;
GO

--UNIQUE CONSTRAINT
Select
     TableName = t.name,
     IndexName = ind.name,
     IndexId = ind.index_id,
     ColumnId = ic.index_column_id,
     ColumnName = col.name,
     ind.*,
     ic.*,
     col.* 
From sys.indexes ind 
Inner Join sys.index_columns ic ON  ind.object_id = ic.object_id and ind.index_id = ic.index_id 
Inner Join sys.columns col ON ic.object_id = col.object_id and ic.column_id = col.column_id 
Inner Join sys.tables t ON ind.object_id = t.object_id 
Where ind.is_unique_constraint=1
     --ind.is_primary_key = 0 
     --AND ind.is_unique = 0 
     --AND ind.is_unique_constraint = 0 
     --AND t.is_ms_shipped = 0 
Order By t.name, ind.name, ind.index_id, ic.index_column_id;
GO

--OTROS INDICES
Select
     TableName = t.name,
     IndexName = ind.name,
     IndexId = ind.index_id,
     ColumnId = ic.index_column_id,
     ColumnName = col.name,
     ind.*,
     ic.*,
     col.* 
From sys.indexes ind 
Inner Join sys.index_columns ic ON  ind.object_id = ic.object_id and ind.index_id = ic.index_id 
Inner Join sys.columns col ON ic.object_id = col.object_id and ic.column_id = col.column_id 
Inner Join sys.tables t ON ind.object_id = t.object_id 
Where ind.is_primary_key = 0 
     AND ind.is_unique = 0 
     AND ind.is_unique_constraint = 0 
     AND t.is_ms_shipped = 0
Order By t.name, ind.name, ind.index_id, ic.index_column_id;
GO
