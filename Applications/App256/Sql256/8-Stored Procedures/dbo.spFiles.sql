IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdFilesVar]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdFilesVar]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetFilesVar]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetFilesVar]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetFiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetFiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdFiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdFiles]
GO	

Create or Alter Procedure [dbo].[uspGetFiles]
	(@MenuID int, @ParentID int, @UserLog varchar(20))
As
Begin
	Begin Try
		Select a.FileID,a.Name,a.Extension,
			a.FileTypeID,FileTypeName=isnull(b.Name,''),
			a.DataBinary,a.SendEmail,
			a.MenuID,a.ParentID,a.CreUser,a.CreDate
			From [dbo].[Files] a
			Left Outer Join [dbo].[FileTypes] b On a.FileTypeID=b.FileTypeID
			Where a.MenuID=@MenuID and a.ParentID=@ParentID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [dbo].[uspUpdFiles]
(
	@FileID int,@Name varchar(100),@Extension varchar(10),
	@DataBinary varbinary(max),@MenuID int,@FileTypeID int,
	@ParentID int,@FlagDelete bit,@SendEmail bit,
	@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @ParentSchema varchar(3),@ParentTable varchar(20)
			Select @ParentSchema=ParentSchema,@ParentTable=ParentTable
				From [dbo].[FileTablesMenu] Where MenuID=@MenuID
			Delete From [dbo].[Files]
				Where FileID=@FileID and @FlagDelete=1
			Update [dbo].[Files] Set SendEmail=@SendEmail
				Where FileID=@FileID
			If @FileID=0 and @FlagDelete=0
				Insert Into [dbo].[Files]
					(Name,Extension,ParentID,ParentSchema,ParentTable,
						FileTypeID,DataBinary,SendEmail,MenuID,CreUser)
						Values (@Name,@Extension,@ParentID,
							isnull(@ParentSchema,''),
							isnull(@ParentTable,''),
							@FileTypeID,@DataBinary,@SendEmail,@MenuID,@UserLog)
			Set @Flag=@@Rowcount
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create or Alter Procedure [dbo].[uspActFiles]
(
	@FileID int,@SendEmail bit,
	@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Update [dbo].[Files] Set SendEmail=@SendEmail
				Where FileID=@FileID
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetFilesVar]
	(@MenuID int, @ParentIDList varchar(max),
		@UserLog varchar(20))
As
Begin
	Begin Try
		If @ParentIDList Is Null
			Select a.FileID,a.Name,a.Extension,
				a.FileTypeID,FileTypeName=isnull(b.Name,''),
				a.DataBinary,a.MenuID,a.ParentID,a.CreUser,a.CreDate
				From [dbo].[Files] a
				Left Outer Join [dbo].[FileTypes] b On a.FileTypeID=b.FileTypeID
				Left Outer Join dbo.ufnSplitList(@ParentIDList) z ON a.ParentID = z.Value
				Where a.MenuID=@MenuID and z.Value Is Not Null
		Else
			Select a.FileID,a.Name,a.Extension,
				a.FileTypeID,FileTypeName=isnull(b.Name,''),
				a.DataBinary,a.MenuID,a.ParentID,a.CreUser,a.CreDate
				From [dbo].[Files] a
				Left Outer Join [dbo].[FileTypes] b On a.FileTypeID=b.FileTypeID
				Where a.MenuID=@MenuID
		End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

CREATE Procedure [dbo].[uspUpdFilesVar]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [dbo].[Files]
				Where FileID In (Select FileID 
					From OpenXml (@iDoc,@XmlPath,2) 
					With (FileID int, FlagDelete bit)
					Where FlagDelete=1)
			Insert Into [dbo].[Files]
				(Name,Extension,ParentID,ParentSchema,ParentTable,
					FileTypeID,DataBinary,MenuID,CreUser)
				Select x.Name,x.Extension,x.ParentID,y.ParentSchema,
					y.ParentTable,x.FileTypeID,
					x.DataBinary,x.MenuID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (FileID int,Name varchar(100),Extension varchar(100),
						DataBinary varbinary(max),MenuID int,
						ParentID int,FileTypeID int,FlagDelete bit) x
					Left Outer Join [dbo].[FileTablesMenu] y 
						On x.MenuID=y.MenuID
					Where x.FileID=0 and x.FlagDelete=0
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

