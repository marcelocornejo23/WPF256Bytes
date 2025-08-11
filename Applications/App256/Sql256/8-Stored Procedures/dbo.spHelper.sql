Create Or Alter Procedure [dbo].[uspGetColumnsAndValidateFilter]
(
    @SchemaName sysname,
    @ObjectName sysname,
    @Condition nvarchar(500),
    @IncludeColumns nvarchar(max) = null, -- columnas explícitas para incluir separadas por coma
    @ExcludeColumns nvarchar(max) = null, -- columnas a excluir separadas por coma
    @ColumnsList nvarchar(max) output,
    @ValidationCode int output -- 0=ok, 1=error validación
)
As
Begin
    Set nocount on;
    Set @ValidationCode = 0;
    Set @ColumnsList = null;

    -- 1. obtener columnas reales del objeto
    Declare @ColumnsTable table (ColumnId int, ColumnName sysname primary key);

    Insert into @ColumnsTable(ColumnId, ColumnName)
    Select c.column_id, c.name
    From sys.columns c
    Inner join sys.objects o On o.object_id = c.object_id
    Where o.name = @ObjectName
      And schema_name(o.schema_id) = @SchemaName
      And o.type In ('V', 'U');

    If not exists (Select 1 From @ColumnsTable)
    Begin
        Raiserror('No se encontraron columnas para %s.%s.', 16, 1, @SchemaName, @ObjectName);
        Set @ValidationCode = 1;
        Return;
    End

    -- 2. procesar exclusiones
    Declare @ExcludeTable table (ColumnName sysname primary key);
    If @ExcludeColumns Is not null And ltrim(rtrim(@ExcludeColumns)) <> ''
    Begin
        Insert into @ExcludeTable(ColumnName)
        Select ltrim(rtrim(value)) collate Latin1_General_CI_AS
        From string_split(@ExcludeColumns, ',')
        Where ltrim(rtrim(value)) <> '';
    End

    -- 3. procesar inclusiones
    Declare @IncludeTable table (ColumnName sysname primary key);
    If @IncludeColumns Is not null And ltrim(rtrim(@IncludeColumns)) <> ''
    Begin
        Insert into @IncludeTable(ColumnName)
        Select ltrim(rtrim(value)) collate Latin1_General_CI_AS
        From string_split(@IncludeColumns, ',')
        Where ltrim(rtrim(value)) <> '';
    End

    Declare @HasIncludeColumns bit = 0;
    If @IncludeColumns Is not null And ltrim(rtrim(@IncludeColumns)) <> ''
        Set @HasIncludeColumns = 1;

    -- 4. generar columnas finales
    Declare @FinalColumns table (ColumnId int, ColumnName sysname primary key);

    If @HasIncludeColumns = 1
    Begin
        Insert into @FinalColumns(ColumnId, ColumnName)
        Select c.ColumnId, c.ColumnName
        From @ColumnsTable c
        Inner join @IncludeTable i 
            On ltrim(rtrim(c.ColumnName)) collate Latin1_General_CI_AS = i.ColumnName
        Where not exists (
            Select 1 From @ExcludeTable ex
            Where ltrim(rtrim(ex.ColumnName)) collate Latin1_General_CI_AS =
                  ltrim(rtrim(c.ColumnName)) collate Latin1_General_CI_AS
        );
    End
    Else
    Begin
        Insert into @FinalColumns(ColumnId, ColumnName)
        Select ColumnId, ColumnName
        From @ColumnsTable c
        Where not exists (
            Select 1 From @ExcludeTable ex
            Where ltrim(rtrim(ex.ColumnName)) collate Latin1_General_CI_AS =
                  ltrim(rtrim(c.ColumnName)) collate Latin1_General_CI_AS
        );
    End

    If not exists (Select 1 From @FinalColumns)
    Begin
        Raiserror('No hay columnas válidas para el objeto %s.%s con los filtros dados.', 16, 1, @SchemaName, @ObjectName);
        Set @ValidationCode = 1;
        Return;
    End

    -- 5. generar lista de columnas
    Select @ColumnsList = string_agg(quotename(ColumnName), ', ') within group (order by ColumnId)
    From @FinalColumns;

    -- 6. validar columnas en la condición
    Declare @AllowedColumns table (ColumnName sysname);
    Insert into @AllowedColumns(ColumnName)
    Select ColumnName From @ColumnsTable;

    -- eliminar literales entre comillas simples
    Declare @CondNoLiterals nvarchar(max) = @Condition;
    While charindex('''', @CondNoLiterals) > 0
    Begin
        Declare @start int = charindex('''', @CondNoLiterals);
        Declare @end int = charindex('''', @CondNoLiterals, @start + 1);
        If @end = 0 break;
        Set @CondNoLiterals = stuff(@CondNoLiterals, @start, @end - @start + 1, ' ');
    End

    -- normalizar separadores
    Set @CondNoLiterals = replace(replace(replace(replace(@CondNoLiterals, '=', ' '), '>', ' '), '<', ' '), ';', ' ');

    Declare @InvalidCols nvarchar(max);

    Select @InvalidCols = string_agg(c, ', ')
    From (
        Select distinct value As c
        From string_split(@CondNoLiterals, ' ')
        Where ltrim(rtrim(value)) <> ''
          And value not in (
                Select ColumnName From @AllowedColumns
                Union Select 'AND' Union Select 'OR' Union Select 'LIKE'
                Union Select '(' Union Select ')' Union Select 'NOT'
                Union Select '>=' Union Select '<=' Union Select '!='
                Union Select 'IS' Union Select 'NULL'
            )
          And try_cast(value As decimal(38,10)) Is null
    ) As badcols;

    If @InvalidCols Is not null And ltrim(rtrim(@InvalidCols)) <> ''
    Begin
        Set @ValidationCode = 1;
        Raiserror('Condición inválida. Tokens no permitidos o columnas desconocidas: %s', 16, 1, @InvalidCols);
        Return;
    End
End
Go

Declare @ColumnsList nvarchar(max),@ValidationCode int
Exec [dbo].[uspGetColumnsAndValidateFilter] 'pro','vProducts','Active=1','productid,name','troquel',@ColumnsList output,@ValidationCode output
Select @ColumnsList,@ValidationCode
GO

Declare @ColumnsList nvarchar(max),@ValidationCode int
Exec [dbo].[uspGetColumnsAndValidateFilter] 'pro','vProducts','Active=1','productid,name,troquel,vivaperon','troquel',@ColumnsList output,@ValidationCode output
Select @ColumnsList,@ValidationCode
GO

Declare @ColumnsList nvarchar(max),@ValidationCode int
Exec [dbo].[uspGetColumnsAndValidateFilter] 'pro','vProducts','Active=1','','troquel',@ColumnsList output,@ValidationCode output
Select @ColumnsList,@ValidationCode
GO

Declare @ColumnsList nvarchar(max),@ValidationCode int
Exec [dbo].[uspGetColumnsAndValidateFilter] 'pro','vProducts','PPriceDate>=''20250804'' and PPriceDate<''20250812'' and PPrice>=0 and PPrice<=30000.25 and Units>=20 and Units<=30','','',@ColumnsList output,@ValidationCode output
Select @ColumnsList,@ValidationCode
GO