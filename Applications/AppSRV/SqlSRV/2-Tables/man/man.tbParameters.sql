IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Parameters' AND TABLE_SCHEMA = 'man')
    DROP TABLE  [man].[Parameters]
GO
CREATE TABLE [man].[Parameters]
(
	[AgentProfileName] [varchar](50) NOT NULL,
	[JobsMonitorEmail] [varchar](500) NOT NULL,
	[BackupRootFolder] [varchar](200) NOT NULL,
	[BackupTypeFolder] [bit] NOT NULL Default(1),
	[BackupDaysDelete] [int] NOT NULL Default(7),
	[IndexMinFragmentation] [int] NOT NULL Default(5),
	[IndexMaxFragmentation] [int] NOT Null Default(30),
	[HistoryTableMonth] [int] NOT NULL Default(3)
) ON [PRIMARY]
GO

EXEC sys.sp_addextendedproperty 
  @name=N'MS_Description'
 ,@value=N'Si la fragmentacion del indice es menor a este valor no se hace nada, si lo supera pero no supera IndexMaxFragmentation se propone la reorganizacion del indice.'
 ,@level0type=N'SCHEMA',@level0name=N'man'
 ,@level1type=N'TABLE',@level1name=N'Parameters' 
 ,@level2type=N'COLUMN',@level2name=N'IndexMinFragmentation'
GO
EXEC sys.sp_addextendedproperty 
  @name=N'MS_Description'
 ,@value=N'Si la fragmentacion del indice supera este valor se propone la reconstruccion del indice.'
 ,@level0type=N'SCHEMA',@level0name=N'man'
 ,@level1type=N'TABLE',@level1name=N'Parameters' 
 ,@level2type=N'COLUMN',@level2name=N'IndexMaxFragmentation'
GO
EXEC sys.sp_addextendedproperty 
  @name=N'MS_Description'
 ,@value=N'Son los meses que se mantiene la informacion en las tablas historicas versionadas.'
 ,@level0type=N'SCHEMA',@level0name=N'man'
 ,@level1type=N'TABLE',@level1name=N'Parameters' 
 ,@level2type=N'COLUMN',@level2name=N'HistoryTableMonth'
GO

Delete [man].[Parameters]
Insert Into [man].[Parameters] (AgentProfileName,JobsMonitorEmail,BackupRootFolder,BackupTypeFolder) 
	Values ('Profile256Bytes','marcelo.cornejo@256bytes.com.ar','D:\OneDrive\MarceloCornejo\OneDrive - 256Bytes\SQLBacks\256Bytes',0)
Select * From [man].[Parameters]
GO

