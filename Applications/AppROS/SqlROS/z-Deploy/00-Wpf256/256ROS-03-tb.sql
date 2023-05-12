IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ErrorLog' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[ErrorLog]
GO

CREATE TABLE [dbo].[ErrorLog](
	[ErrorLogID] [int] IDENTITY(1,1) NOT NULL,
	[ErrorTime] [datetime] NOT NULL,
	[UserLog] [varchar](50) NULL,
	[ErrorProcedure] [nvarchar](126) NULL,
	[ErrorLine] [int] NULL,
	[ErrorMessage] [nvarchar](400) NULL,
	[ErrorNumber] [int] NULL,
	[ErrorSeverity] [int] NULL,
	[ErrorState] [int] NULL,
 CONSTRAINT [PK_dbo.ErrorLog] PRIMARY KEY CLUSTERED 
(	[ErrorLogID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[ErrorLog] ADD CONSTRAINT [DF_ErrorLog_ErrorTime] 
	DEFAULT (getdate()) FOR [ErrorTime]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Files' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Files]
GO

CREATE TABLE [dbo].[Files](
	[FileID] [dbo].[FileID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[Extension] [varchar](10) NOT NULL,
	[DataBinary] [varbinary](Max) NOT NULL,
	[FileTypeID] [dbo].[FileTypeID] NOT NULL,
	[MenuID] [int] NOT NULL,
	[ParentID] [int] NOT NULL Default(0),
	[ParentSchema] [char](3) NOT NULL,
	[ParentTable] [varchar] (20) NOT NULL,
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.Files] PRIMARY KEY CLUSTERED 
([FileID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTablesMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTablesMenu]
GO
CREATE TABLE [dbo].[FileTablesMenu](
	[MenuID] [int] NOT NULL,
	[ParentSchema] [char](3) NOT NULL,
	[ParentTable] [varchar] (20) NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.FileTablesMenu] PRIMARY KEY CLUSTERED 
([MenuID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTypes' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTypes]
GO

CREATE TABLE [dbo].[FileTypes](
	[FileTypeID] [dbo].[FileTypeID] IDENTITY(1,1) NOT NULL,
	[Name] [char](50) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.FileTypes] PRIMARY KEY CLUSTERED 
([FileTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_dbo.FileTypes] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTypesMenu' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[FileTypesMenu]
GO
CREATE TABLE [dbo].[FileTypesMenu](
	[MenuID] [int] NOT NULL,
	[FileTypeID] [dbo].[FileTypeID] NOT NULL,
	[Active] [dbo].[Active],
	[IsDefault] [bit] NOT NULL DEFAULT(0),
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
 CONSTRAINT [PK_dbo.FileTypesMenu] PRIMARY KEY CLUSTERED 
([MenuID] ASC, [FileTypeID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


Create Trigger [dbo].[fiFiles] On [dbo].[Files] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @ParentSchema char(3),@ParentTable varchar(20)
		Select @ParentSchema=ParentSchema,@ParentTable=ParentTable 
			From [dbo].[FileTablesMenu] Where MenuID=(Select Top 1 MenuID From Inserted)
		If LEN(rtrim(@ParentSchema))>0
			Begin
				Declare @TableName varchar(100),@TriggerName varchar(100),
					@PrimaryKey varchar(50),@RunSQL varchar(1000),
					@Separator char(1)='.'
				Set @TableName='['+@ParentSchema+'].['+@ParentTable+']'
				Set @TriggerName='['+@ParentSchema+'].[fdFile'+@ParentTable+']'
				Select @PrimaryKey=COLUMN_NAME From INFORMATION_SCHEMA.KEY_COLUMN_USAGE
					Where OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_SCHEMA + '.' + QUOTENAME(CONSTRAINT_NAME)), 'IsPrimaryKey') = 1
						AND TABLE_NAME = @ParentTable AND TABLE_SCHEMA = @ParentSchema
				IF NOT EXISTS (SELECT * FROM sys.triggers 
					WHERE object_id = OBJECT_ID(@TriggerName))
					Set @RunSQL='Create Trigger '+@TriggerName+' On '+@TableName+' For Delete ' +
					'As 
					Begin 
						Set Xact_Abort, NoCount On 
						Begin Try 
							Delete From [dbo].[Files] 
								Where ParentSchema+'''+@Separator+'''+ParentTable+Convert(varchar(15),ParentID) In 
								(Select '''+@ParentSchema+@Separator+@ParentTable+'''+Convert(varchar(15),'+@PrimaryKey+')
									From Deleted)
						End Try 
						Begin Catch
							If @@Trancount>0 Rollback Transaction
							Declare @ErrorID int,@RaisError bit=0
							Exec [dbo].[uspErrorLog] @ErrorID Output
							Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
						End Catch
					End'
					Exec(@RunSQL)
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
