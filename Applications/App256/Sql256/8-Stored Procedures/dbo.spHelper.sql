Create Or Alter Procedure [dbo].[uspGetColumnsAndValidateFilter]
(
    @SchemaName Sysname,
    @ObjectName Sysname,
    @Condition Nvarchar(500),
    @IncludeColumns Nvarchar(Max) = Null, -- columnas explícitas para incluir separadas por coma
    @ExcludeColumns Nvarchar(Max) = Null, -- columnas a excluir separadas por coma
    @ColumnsList Nvarchar(Max) Output,
    @ValidationCode Int Output -- 0=ok, 1=error validación
)
As
Begin
    Set Nocount On;
    Set @ValidationCode = 0;
    Set @ColumnsList = Null;

    -- 1. Obtener columnas reales del objeto
    Declare @ColumnsTable Table (ColumnId Int, ColumnName Sysname Primary Key);

    Insert Into @ColumnsTable(ColumnId, ColumnName)
    Select C.column_id, C.name
    From Sys.columns C
    Inner Join Sys.objects O On O.object_id = C.object_id
    Where O.name = @ObjectName
      And Schema_name(O.schema_id) = @SchemaName
      And O.type In ('V', 'U');

    If Not Exists (Select 1 From @ColumnsTable)
    Begin
        Raiserror('No se encontraron columnas para %s.%s.', 16, 1, @SchemaName, @ObjectName);
        Set @ValidationCode = 1;
        Return;
    End

    -- 2. Procesar exclusiones
    Declare @ExcludeTable Table (ColumnName Sysname Primary Key);
    If @ExcludeColumns Is Not Null And Ltrim(Rtrim(@ExcludeColumns)) <> ''
    Begin
        Insert Into @ExcludeTable(ColumnName)
        Select Ltrim(Rtrim(Value)) Collate Latin1_General_CI_AS
        From String_Split(@ExcludeColumns, ',')
        Where Ltrim(Rtrim(Value)) <> '';
    End

    -- 3. Procesar inclusiones
    Declare @IncludeTable Table (ColumnName Sysname Primary Key);
    If @IncludeColumns Is Not Null And Ltrim(Rtrim(@IncludeColumns)) <> ''
    Begin
        Insert Into @IncludeTable(ColumnName)
        Select Ltrim(Rtrim(Value)) Collate Latin1_General_CI_AS
        From String_Split(@IncludeColumns, ',')
        Where Ltrim(Rtrim(Value)) <> '';
    End

    Declare @HasIncludeColumns Bit = 0;
    If @IncludeColumns Is Not Null And Ltrim(Rtrim(@IncludeColumns)) <> ''
        Set @HasIncludeColumns = 1;

    -- 4. Generar columnas finales
    Declare @FinalColumns Table (ColumnId Int, ColumnName Sysname Primary Key);

    If @HasIncludeColumns = 1
    Begin
        Insert Into @FinalColumns(ColumnId, ColumnName)
        Select C.ColumnId, C.ColumnName
        From @ColumnsTable C
        Inner Join @IncludeTable I 
            On Ltrim(Rtrim(C.ColumnName)) Collate Latin1_General_CI_AS = I.ColumnName
        Where Not Exists (
            Select 1 From @ExcludeTable Ex
            Where Ltrim(Rtrim(Ex.ColumnName)) Collate Latin1_General_CI_AS =
                  Ltrim(Rtrim(C.ColumnName)) Collate Latin1_General_CI_AS
        );
    End
    Else
    Begin
        Insert Into @FinalColumns(ColumnId, ColumnName)
        Select ColumnId, ColumnName
        From @ColumnsTable C
        Where Not Exists (
            Select 1 From @ExcludeTable Ex
            Where Ltrim(Rtrim(Ex.ColumnName)) Collate Latin1_General_CI_AS =
                  Ltrim(Rtrim(C.ColumnName)) Collate Latin1_General_CI_AS
        );
    End

    If Not Exists (Select 1 From @FinalColumns)
    Begin
        Raiserror('No hay columnas válidas para el objeto %s.%s con los filtros dados.', 16, 1, @SchemaName, @ObjectName);
        Set @ValidationCode = 1;
        Return;
    End

    -- 5. Generar lista de columnas
    Select @ColumnsList = String_Agg(Quotename(ColumnName), ', ') Within Group (Order By ColumnId)
    From @FinalColumns;

    -- 6. Validar columnas en la condición
    Declare @AllowedColumns Table (ColumnName Sysname);
    Insert Into @AllowedColumns(ColumnName)
    Select ColumnName From @ColumnsTable;

    -- Lista de funciones SQL permitidas
    Declare @AllowedFunctions Table (FuncName Sysname);
    Insert Into @AllowedFunctions(FuncName)
    Values ('LOWER'), ('UPPER'), ('LTRIM'), ('RTRIM'), ('LEN'), ('TRIM'),
           ('CONVERT'), ('CAST'), ('ISNULL'), ('COALESCE');

    -- Eliminar literales entre comillas simples
    Declare @CondNoLiterals Nvarchar(Max) = @Condition;
    While Charindex('''', @CondNoLiterals) > 0
    Begin
        Declare @start Int = Charindex('''', @CondNoLiterals);
        Declare @end Int = Charindex('''', @CondNoLiterals, @start + 1);
        If @end = 0 Break;
        Set @CondNoLiterals = Stuff(@CondNoLiterals, @start, @end - @start + 1, ' ');
    End

    -- Normalizar separadores
    Set @CondNoLiterals = Replace(Replace(Replace(Replace(@CondNoLiterals, '=', ' '), '>', ' '), '<', ' '), ';', ' ');
    Set @CondNoLiterals = Replace(Replace(@CondNoLiterals, '(', ' '), ')', ' ');

    Declare @InvalidCols Nvarchar(Max);

    Select @InvalidCols = String_Agg(C, ', ')
    From (
        Select Distinct Upper(Ltrim(Rtrim(Value))) As C
        From String_Split(@CondNoLiterals, ' ')
        Where Ltrim(Rtrim(Value)) <> ''
          And Upper(Value) Not In (
                Select Upper(ColumnName) From @AllowedColumns
                Union Select 'AND' Union Select 'OR' Union Select 'LIKE'
                Union Select 'NOT' Union Select '>=' Union Select '<=' Union Select '!='
                Union Select 'IS' Union Select 'NULL' Union Select 'IN' Union Select 'BETWEEN'
                Union Select FuncName From @AllowedFunctions
            )
          And Try_Cast(Value As Decimal(38,10)) Is Null
    ) As BadCols;

    If @InvalidCols Is Not Null And Ltrim(Rtrim(@InvalidCols)) <> ''
    Begin
        Set @ValidationCode = 1;
        Raiserror('Condición inválida. Tokens no permitidos o columnas desconocidas: %s', 16, 1, @InvalidCols);
        Return;
    End
End
GO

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

Declare @ColumnsList nvarchar(max),@ValidationCode int
Exec [dbo].[uspGetColumnsAndValidateFilter] 'pro','vProducts','lower(name) like ''relida%''','','',@ColumnsList output,@ValidationCode output
Select @ColumnsList,@ValidationCode
GO
