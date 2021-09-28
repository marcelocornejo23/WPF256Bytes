Create or Alter Procedure [man].[uspRunBackupDatabase]
(
	@DBName varchar(50),@BackupType char(4),
	@FileGroup nvarchar(50)=''
)
As
--EXEC [man].[uspRunBackupDatabase] '256ASP','FULL'
Begin
	---------------------------------------------------------------
	-- Determinacion de ubicacion y nombre de archivo de backup  --
	---------------------------------------------------------------
	Declare @RootFolder varchar(200),@TypeFolder bit
	Select @RootFolder=BackupRootFolder,@TypeFolder=BackupTypeFolder 
		From [256SRV].[man].[Parameters]
	Declare @Folder nvarchar(500)
	Declare @Today datetime
	Declare @BackName nvarchar(100)
	Declare @BackFile nvarchar(600)
	Set @Today=getdate()
	If @BackupType<>'LOGS' and len(@FileGroup)>0
		Set @Folder=@RootFolder+'\'+@DBName+'\FG'
			+@FileGroup+'\'+@BackupType+'\'
	Else
		Begin
			If @TypeFolder=1
				Set @Folder=@RootFolder+'\'+@DBName+'\'+@BackupType+'\'
			Else
				Set @Folder=@RootFolder+'\'+@DBName+'\'
		End
	Set @BackName=@DBName+'_'
	If len(@FileGroup)>0
		Set @BackName=@BackName+'FG'+@FileGroup+'_'
	Set @BackName=@BackName
		+str(datepart(year,@Today),4,0)
		+replace(str(datepart(month,@Today),2,0),' ','0')
		+replace(str(datepart(day,@Today),2,0),' ','0')
		+replace(str(datepart(hour,@Today),2,0),' ','0')
		+replace(str(datepart(minute,@Today),2,0),' ','0')
	If @BackupType<>'Logs'
		Set @BackName=@BackName+'.bak'
	Else
		Set @BackName=@BackName+'.trn'
	Set @BackFile=@Folder+@BackName

	---------------------------------------------------------------
	-- Ejecucion del Backup                                                         --
	---------------------------------------------------------------
	If @BackupType='FULL'
		Begin
			If len(@FileGroup)=0
				Begin
					Backup DataBase @DBName 
						To Disk=@BackFile
						With NoFormat,Init,Skip,Name=@BackName
				End
			Else
				Begin
					Backup DataBase @DBName FileGroup=@FileGroup
						To Disk=@BackFile
						With NoFormat,Init,Skip,Name=@BackName
				End
		End
	If @BackupType='DIFF'
		Begin
			If len(@FileGroup)=0
				Begin
					Backup DataBase @DBName 
						To Disk=@BackFile
						With Differential,NoFormat,Init,Skip,Name=@BackName
				End
			Else
				Begin
					Backup DataBase @DBName FileGroup=@FileGroup
						To Disk=@BackFile
						With Differential,NoFormat,Init,Skip,Name=@BackName
				End
		End
	If @BackupType='LOGS'
		Begin
			Backup Log @DBName To Disk=@BackFile
				With NoFormat,Init,Skip,Name=@BackName
		End
End
GO
