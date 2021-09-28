Create or Alter Procedure [man].[uspRunDefragIndexes]
(
	@DBName varchar(50)
)
As
--EXEC [256SRV].[man].[uspRunDefragIndexes] '256DRO'
Begin
	Delete [man].[SqlCommands]

	Declare @MinFragmentation varchar(10),@MaxFragmentation varchar(10)
	Select @MinFragmentation=convert(varchar(10),IndexMinFragmentation),
		@MaxFragmentation=convert(varchar(10),IndexMaxFragmentation)
		From [man].[Parameters]
	Delete [man].[SqlCommands]
	Declare @Sql varchar(1000)
	Set @Sql='USE ['+@DBName+'];Insert [256SRV].[man].[SqlCommands] (TextCommand) '+
		'Select TextCommand=''ALTER INDEX [''+IND.NAME+''] ON ['+@DBName+
		'].[''+schema_name(TAB.schema_id)+''].[''+TAB.NAME+''] *'''+' '+
		'From SYS.DM_DB_INDEX_PHYSICAL_STATS (DB_ID(), NULL, NULL, NULL, NULL) PS '+
		'Inner Join SYS.DATABASES DBS On PS.DATABASE_ID = DBS.DATABASE_ID '+
		'Inner Join SYS.INDEXES IND On PS.OBJECT_ID = IND.OBJECT_ID '+
		'Inner Join SYS.TABLES TAB On TAB.OBJECT_ID = IND.OBJECT_ID '+
		'Where IND.NAME IS NOT NULL AND PS.INDEX_ID = IND.INDEX_ID '+
		'AND PS.AVG_FRAGMENTATION_IN_PERCENT >'+@MinFragmentation+' '
	Declare @Rebuild varchar(1000)=replace(@Sql,'*','REBUILD')
	Exec (@Rebuild+'AND PS.AVG_FRAGMENTATION_IN_PERCENT>'+@MaxFragmentation)
	Declare @Reorganize varchar(1000)=replace(@Sql,'*','REORGANIZE')
	Exec (@Reorganize+'AND PS.AVG_FRAGMENTATION_IN_PERCENT<='+@MaxFragmentation)

	Exec [man].[uspRunSqlCommands]
	Delete [man].[SqlCommands]
End
/**
--si el porcentaje de fragmentacion es menor que @MinFragmentation no se hace nada
--si supera @MinFragmentation pero no supera @MaxFragmentation se propone la reorganizacion del indice
--si supera @MaxFragmentation se propone la reconstruccion del indice
--los valores de 5% para no hacer nada o <30% reorganizar y de lo contrario reconstruir
--es lo recomendado como buenas practicas por microsoft
Declare @MinFragmentation int=5,@MaxFragmentation int=30
Select DB=DBS.Name,SCH=schema_name(TAB.schema_id),TABLENAME=TAB.NAME,
	INDEXTYPE=replace(PS.INDEX_TYPE_DESC,' INDEX',''),INDEXNAME=IND.NAME,
	ISPK=IND.IS_PRIMARY_KEY,ISUQ=IND.IS_UNIQUE_CONSTRAINT,
	[FILLFACTOR]=IND.FILL_FACTOR,ISPADDED=IND.IS_PADDED,
	FRAGPERCENT=round(PS.AVG_FRAGMENTATION_IN_PERCENT,2),
	FRAGCOUNT=PS.FRAGMENT_COUNT,
	FRAGSIZEINPAGE=PS.AVG_FRAGMENT_SIZE_IN_PAGES,
	PAGES=PS.PAGE_COUNT,
	ACTION=case 
		when PS.AVG_FRAGMENTATION_IN_PERCENT<=@MinFragmentation then ''
		when PS.AVG_FRAGMENTATION_IN_PERCENT<=@MaxFragmentation 
			then ' REORGANIZE' else ' REBUILD' end
	From SYS.DM_DB_INDEX_PHYSICAL_STATS (DB_ID(), NULL, NULL, NULL, NULL) PS
	Inner Join SYS.DATABASES DBS On PS.DATABASE_ID = DBS.DATABASE_ID
	Inner Join SYS.INDEXES IND On PS.OBJECT_ID = IND.OBJECT_ID
	Inner Join SYS.TABLES TAB On TAB.OBJECT_ID = IND.OBJECT_ID
	Where IND.NAME IS NOT NULL AND PS.INDEX_ID = IND.INDEX_ID 
	Order By PS.AVG_FRAGMENTATION_IN_PERCENT Desc
**/
--TextCommand='ALTER INDEX [PK_dbo.ErrorLog] ON [dbo].[ErrorLog] REBUILD'
--TextCommand='ALTER INDEX [PK_dbo.ErrorLog] ON [dbo].[ErrorLog] REORGANIZE'
GO
