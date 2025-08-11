Create Or Alter Procedure [dbo].[uspGetColumnsAndValidateFilter]
(
    @SchemaName sysname,
    @ObjectName sysname,
    @Condition nvarchar(500),
    @IncludeColumns nvarchar(max) = null, -- columnas explícitas para incluir separadas por coma
    @ExcludeColumns nvarchar(max) = null, -- columnas a excluir separadas por coma
    @ColumnsList nvarchar(max) Output,
    @ValidationCode int Output -- 0=OK, 1=error validación
)
As
Begin
    Set NoCount On;
    Set @ValidationCode = 0;
    Set @ColumnsList = Null;

    -- Tabla temporal para columnas reales de objeto con columna id
    Declare @ColumnsTable Table (ColumnId int, ColumnName sysname Primary Key);

    Insert Into @ColumnsTable(ColumnId, ColumnName)
    Select c.column_id, c.name
    From sys.columns c
    Inner Join sys.objects o On o.object_id = c.object_id
    Where o.name = @ObjectName
      And Schema_name(o.schema_id) = @SchemaName
      And o.type In ('V', 'U'); -- vistas y tablas

    -- Si no hay columnas reales, error
    If Not Exists (Select 1 From @ColumnsTable)
    Begin
        Raiserror('No se encontraron columnas para %s.%s.', 16, 1, @SchemaName, @ObjectName);
        Set @ValidationCode = 1;
        Return;
    End

    -- Procesar @ExcludeColumns en tabla (normalizo con trim y collation para comparación case-insensitive)
    Declare @ExcludeTable Table (ColumnName sysname Primary Key);
    If @ExcludeColumns Is Not Null And Ltrim(Rtrim(@ExcludeColumns)) <> ''
    Begin
        Insert Into @ExcludeTable(ColumnName)
        Select Ltrim(Rtrim(value)) Collate Latin1_General_CI_AS
        From String_Split(@ExcludeColumns, ',')
        Where Ltrim(Rtrim(value)) <> '';
    End

    -- Procesar @IncludeColumns en tabla (normalizo igual que arriba)
    Declare @IncludeTable Table (ColumnName sysname Primary Key);
    If @IncludeColumns Is Not Null And Ltrim(Rtrim(@IncludeColumns)) <> ''
    Begin
        Insert Into @IncludeTable(ColumnName)
        Select Ltrim(Rtrim(value)) Collate Latin1_General_CI_AS
        From String_Split(@IncludeColumns, ',')
        Where Ltrim(Rtrim(value)) <> '';
    End

    -- Detectar si hay columnas incluidas explícitas
    Declare @HasIncludeColumns bit = 0;
    If @IncludeColumns Is Not Null And Ltrim(Rtrim(@IncludeColumns)) <> ''
        Set @HasIncludeColumns = 1;

    -- Generar conjunto final de columnas a devolver
    Declare @FinalColumns Table (ColumnId int, ColumnName sysname Primary Key);

    If @HasIncludeColumns = 1
    Begin
        -- Solo columnas de @IncludeColumns que existen en la tabla y no están excluidas
        Insert Into @FinalColumns(ColumnId, ColumnName)
        Select c.ColumnId, c.ColumnName
        From @ColumnsTable c
        Inner Join @IncludeTable i On Ltrim(Rtrim(c.ColumnName)) Collate Latin1_General_CI_AS = i.ColumnName
        Where Not Exists (
            Select 1 
            From @ExcludeTable ex 
            Where Ltrim(Rtrim(ex.ColumnName)) Collate Latin1_General_CI_AS = Ltrim(Rtrim(c.ColumnName)) Collate Latin1_General_CI_AS
        );
    End
    Else
    Begin
        -- Todas las columnas menos las excluidas
        Insert Into @FinalColumns(ColumnId, ColumnName)
        Select ColumnId, ColumnName
        From @ColumnsTable c
        Where Not Exists (
            Select 1 
            From @ExcludeTable ex 
            Where Ltrim(Rtrim(ex.ColumnName)) Collate Latin1_General_CI_AS = Ltrim(Rtrim(c.ColumnName)) Collate Latin1_General_CI_AS
        );
    End

    -- DEBUG: Opcional, ver columnas finales:
    -- SELECT * FROM @FinalColumns;

    -- Si no quedó ninguna columna, error
    If Not Exists (Select 1 From @FinalColumns)
    Begin
        Raiserror('No hay columnas válidas para el objeto %s.%s con los filtros dados.', 16, 1, @SchemaName, @ObjectName);
        Set @ValidationCode = 1;
        Return;
    End

    -- Generar @ColumnsList con QUOTENAME y orden por column_id
    Select @ColumnsList = String_Agg(Quotename(ColumnName), ', ') Within Group (Order By ColumnId)
    From @FinalColumns;

    -- Validar columnas en condición (igual que antes)
    Declare @AllowedColumns Table (ColumnName sysname);
    Insert Into @AllowedColumns(ColumnName)
    Select c.name
    From sys.columns c
    Inner Join sys.objects o On o.object_id = c.object_id
    Where o.name = @ObjectName
      And Schema_name(o.schema_id) = @SchemaName
      And o.type In ('V', 'U');

    Declare @InvalidCols nvarchar(max);

    Select @InvalidCols = String_Agg(c, ', ')
    From (
        Select Distinct value As c
        From String_Split(
            Replace(Replace(Replace(Replace(@Condition, '=', ' '), '>', ' '), '<', ' '), ';', ' '), ' ')
        Where value Not In (
            Select ColumnName From @AllowedColumns
            Union Select 'AND' Union Select 'OR' Union Select 'LIKE'
            Union Select '(' Union Select ')' Union Select 'NOT'
            Union Select '>=' Union Select '<=' Union Select '!='
            Union Select 'IS' Union Select 'NULL'
        )
        And Isnumeric(value) = 0
    ) As badcols;

    If @InvalidCols Is Not Null And Ltrim(Rtrim(@InvalidCols)) <> ''
    Begin
        Set @ValidationCode = 1;
        Raiserror('Condición inválida. Tokens no permitidos o columnas desconocidas: %s', 16, 1, @InvalidCols);
        Return;
    End
End
GO

