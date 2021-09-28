Create or Alter Procedure [man].[uspRunDropTmpTables]
(
	@DBName varchar(50)
)
As
--EXEC [256SRV].[man].[uspRunDropTmpTables] '256DRO'
Begin
	Delete [man].[SqlCommands]

	Declare @Sql varchar(1000)
	Set @Sql='USE ['+@DBName+'];Insert [256SRV].[man].[SqlCommands] (TextCommand) '+
		'Select TextCommand=''DROP TABLE ['+@DBName+'].[tmp].[''+Name+'']'' '+
		'From sys.Tables Where schema_name(schema_id)=''tmp'''
	Exec (@Sql)

	Exec [man].[uspRunSqlCommands]
	Delete [man].[SqlCommands]
End
/** obtiene las tablas con schema tmp
Select name From sys.Tables Where schema_name(schema_id)='tmp'
**/
--TextCommand='DROP TABLE [256ERP].[tmp].[finUserAccess]'
GO
