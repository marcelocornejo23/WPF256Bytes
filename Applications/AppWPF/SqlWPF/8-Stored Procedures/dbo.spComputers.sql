IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudComputerForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudComputerForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudComputerForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudComputerForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudComputers]
GO

Create Procedure [dbo].[uspGetComputers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ComputerID,Name
			From [dbo].[Computers]
			Where Enabled=1 and Active=1 and Maintenance=0 
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspRepComputers]
(
	@Filter TinyInt,@UserLog varchar(20)
)
As
Begin
	Begin Try
	Select a.ComputerID,a.Name,a.Description,a.Users,a.Active,a.Maintenance,
		a.IPAddress,a.MacAddress,a.LocationID,LocationName=isnull(b.Name,'')
		From [dbo].[Computers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
		Where a.Enabled=1 and (case when @Filter=0 and a.Active=1 then 1
			when @Filter=1 and a.Active=0 then 1
			when @Filter=2 then 1 else 0 end=1)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetCrudComputerForms] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ComputerID=@EntityID,a.PrintFormID,PrintFormName=a.Name,
			a.PaperSize,a.PaperType,a.Orientation,a.BothSides,a.PagesPerSheet,
			PrintTrayID=isnull(c.PrintTrayID,0),PrinterName=isnull(c.PrinterName,''),
			Location=isnull(c.Location,'')
			From [dbo].[vPrintForms] a
			Left Outer Join [dbo].[ComputerForms] b On a.PrintFormID=b.PrintFormID
				and b.ComputerID=@EntityID
			Left Outer Join [dbo].[vPrinterTrays] c On b.PrintTrayID=c.PrintTrayID
			Where a.Active=1 and a.Enabled=1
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

Create Procedure [dbo].[uspUpdCrudComputerForms] 
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [dbo].[ComputerForms]
				Where ComputerID=@EntityID and PrintTrayID=0
			Update [dbo].[ComputerForms]
				Set PrintTrayID=x.PrintTrayID
				From [dbo].[ComputerForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
				Where a.ComputerID=@EntityID and a.PrintFormID=x.PrintFormID
			Insert Into [dbo].[ComputerForms]
				(ComputerID,PrintFormID,PrintTrayID)
				Select @EntityID,x.PrintFormID,x.PrintTrayID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
					Left Outer Join [dbo].[ComputerForms] y On 
						@EntityID=y.ComputerID and x.PrintFormID=y.PrintFormID
					Where y.ComputerID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspAddCrudComputers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPrinterForms varchar(100),
		@UserLog varchar(20),@RetVal Varchar(100) output
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[Computers]
				(Name,Description,Users,Active,Maintenance,PrintServerID,
					IPAddress,MacAddress,LocationID,CreUser)
				Select Name,Description,Users,Active,Maintenance,PrintServerID,
					IPAddress,MacAddress,LocationID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Description varchar(100),
						Active bit,Maintenance bit,Users varchar(100),
						IPAddress char(15),MacAddress char(12),PrintServerID int,
						LocationID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudComputerForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudComputers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathPrinterForms varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[Computers]
				Set Name=x.Name,Description=x.Description,
					Users=x.Users,Active=x.Active,
					Maintenance=x.Maintenance,PrintServerID=x.PrintServerID,
					IPAddress=x.IPAddress,MacAddress=x.MacAddress,
					LocationID=x.LocationID,UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Computers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ComputerID int,Name varchar(20),Users varchar(100),
						Description varchar(100),Active bit,
						Maintenance bit,PrintServerID int,IPAddress char(15),
						MacAddress char(12),LocationID int) x
				Where a.ComputerID=x.ComputerID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select ComputerID 
				From OpenXml (@iDoc,@XmlPath,2) With (ComputerID int))
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudComputerForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspDelCrudComputers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[Computers]
			Where ComputerID In (Select ComputerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ComputerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [dbo].[uspActCrudComputers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[Computers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Computers]
			Where ComputerID In (Select ComputerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ComputerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [dbo].[uspGetCrudComputers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vComputers]'
		Set @Columns='Computerid,name,description,users,active,enabled,maintenance,printserverid,
			ipaddress,macaddress,locationid,locationname,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsComputers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsComputers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsComputers]
GO	

Create Procedure [dbo].[uspGetRegsComputers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
	Select a.ComputerID,a.Name,a.Description,a.Users,a.Active,a.Maintenance,
		a.IPAddress,a.MacAddress,a.LocationID,LocationName=isnull(b.Name,'')
		From [dbo].[Computers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
			Where a.Enabled=1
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

Create Procedure [dbo].[uspUpdRegsComputers]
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
			Delete From [dbo].[Computers] Where ComputerID Not In
				(Select ComputerID From OpenXml (@iDoc,@XmlPath,2) With (ComputerID int))
			Update [dbo].[Computers]
				Set Name=x.Name,Users=x.Users,LocationID=x.LocationID,Description=x.Description,
					IPAddress=x.IPAddress,MacAddress=x.MacAddress,
					Maintenance=x.Maintenance,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Computers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ComputerID int,Name varchar(20),Description varchar(100),
						Active bit,Maintenance bit,Users varchar(100),
						IPAddress char(15),MacAddress char(12),LocationID int) x
				Where a.ComputerID=x.ComputerID	
			Insert Into [dbo].[Computers]
				(Name,Users,Description,LocationID,IPAddress,MacAddress,Maintenance,Active)
				Select x.Name,x.Users,x.Description,x.LocationID,x.IPAddress,x.MacAddress,x.Maintenance,x.Active
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ComputerID int,Name varchar(20),Description varchar(100),
						Active bit,Maintenance bit,Users varchar(100),
						IPAddress char(15),MacAddress char(12),LocationID int) x
					Left Outer Join [dbo].[Computers] y On x.ComputerID=y.ComputerID
					Where y.ComputerID Is Null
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

