Create or Alter Procedure [man].[uspRunBackupDelFiles]
(
	@DBName varchar(50),@FileType char(3)
)
As
--EXEC [man].[uspRunBackupDelFiles] '256DBF','BAK'
Begin
	----------------------------------------------------------------
	-- Determinacion de ubicacion y nombre de archivo de backup   --
	----------------------------------------------------------------
	Declare @RootFolder varchar(200),@DaysDelete int
	Select @RootFolder=BackupRootFolder,@DaysDelete=BackupDaysDelete 
		From [256SRV].[man].[Parameters]
	Declare @Folder nvarchar(500)
	Set @Folder=@RootFolder+'\'+@DBName+'\'
	----------------------------------------------------------------
	-- Eliminacion de Archivos
	----------------------------------------------------------------
	Declare @DelTime datetime
	Set @DelTime=getdate()-@DaysDelete
	Exec master.dbo.xp_delete_file 0,
		@Folder,@FileType,@DelTime,1
End
GO
