IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTypes' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[FileTypes]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTablesMenu' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[FileTablesMenu]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FileTypesMenu' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[FileTypesMenu]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Files' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[Files]
GO

CREATE TABLE [gen].[Files](
	[FileID] [gen].[FileID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](100) NOT NULL,
	[DataBinary] [varbinary](Max) NOT NULL,
	[FileTypeID] [gen].[FileTypeID] NOT NULL,
	[MenuID] [int] NOT NULL,
	[ParentID] [int] NOT NULL Default(0),
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_gen.Files] PRIMARY KEY CLUSTERED 
([FileID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [SECONDARY],
 CONSTRAINT [UQ_gen.Files] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [SECONDARY]
) ON [SECONDARY]
GO

ALTER TABLE [gen].[Files] ADD CONSTRAINT [DF_Files_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Create Trigger [gen].[fiFiles] On [gen].[Files] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @ParentSchema char(3),@ParentTable varchar(20)
		Select @ParentSchema=ParentSchema,@ParentTable=ParentTable 
			From [gen].[FileTablesMenu] Where MenuID=(Select Top 1 MenuID From Inserted)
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
							Delete From [gen].[Files] 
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
