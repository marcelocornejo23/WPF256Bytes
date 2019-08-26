IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetAccessFilters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetAccessFilters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsAccessFilters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsAccessFilters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsAccessFilters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsAccessFilters]
GO

Create Procedure [dbo].[uspGetAccessFilters]
As
Begin
	Select AccessFilterID,Name
		From [dbo].[AccessFilters]
End	
GO

Create Procedure [dbo].[uspGetRegsAccessFilters] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[AccessFilters]'
		Set @Columns='accessfilterid,name'
		Set @Sql='Select '+@Columns+' From '+@Source
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdRegsAccessFilters]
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
			Delete From [dbo].[AccessFilters]	
				Where AccessFilterID Not In (Select AccessFilterID
				From OpenXml (@iDoc,@XmlPath,2) 
					With (AccessFilterID int))
			Update [dbo].[AccessFilters]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[AccessFilters] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AccessFilterID int,Name varchar(30)) x
				Where a.AccessFilterID=x.AccessFilterID	
			Insert Into [dbo].[AccessFilters]
				(Name)
				Select x.Name
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AccessFilterID int,Name varchar(30)) x
					Left Outer Join [dbo].[AccessFilters] y On x.AccessFilterID=y.AccessFilterID
					Where y.AccessFilterID Is Null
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
