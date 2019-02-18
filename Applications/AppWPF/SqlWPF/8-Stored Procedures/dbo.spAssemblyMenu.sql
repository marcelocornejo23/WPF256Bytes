IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetAssemblyMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetAssemblyMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsAssemblyMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsAssemblyMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsAssemblyMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsAssemblyMenu]
GO

Create Procedure [dbo].[uspGetAssemblyMenu]
As
Begin
	Select AssemblyID,Name
		From [dbo].[AssemblyMenu]
End	
GO

Create Procedure [dbo].[uspGetRegsAssemblyMenu] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[AssemblyMenu]'
		Set @Columns='AssemblyID,name'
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

Create Procedure [dbo].[uspUpdRegsAssemblyMenu]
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
			Delete From [dbo].[AssemblyMenu]	
				Where AssemblyID Not In (Select AssemblyID
				From OpenXml (@iDoc,@XmlPath,2) 
					With (AssemblyID int))
			Update [dbo].[AssemblyMenu]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[AssemblyMenu] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AssemblyID int,Name varchar(50)) x
				Where a.AssemblyID=x.AssemblyID	
			Insert Into [dbo].[AssemblyMenu]
				(Name)
				Select x.Name
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AssemblyID int,Name varchar(50)) x
					Left Outer Join [dbo].[AssemblyMenu] y On x.AssemblyID=y.AssemblyID
					Where y.AssemblyID Is Null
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
