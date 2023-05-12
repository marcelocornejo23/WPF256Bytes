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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudLocationForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudLocationForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudLocationForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudLocationForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepLocations]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudLocations]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudLocations]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudLocations]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudLocations]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudLocations]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudLocations]
GO

Create Procedure [dbo].[uspRepLocations]
(
	@Filter TinyInt,@UserLog varchar(20)
)
As
Begin
	Begin Try
	Select a.LocationID,a.Name
		From [dbo].[Locations] a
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

Create Procedure [dbo].[uspGetCrudLocationForms] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select LocationID=@EntityID,a.PrintFormID,PrintFormName=a.Name,
			a.PaperSize,a.PaperType,a.Orientation,a.BothSides,a.PagesPerSheet,
			PrintTrayID=isnull(c.PrintTrayID,0),PrinterName=isnull(c.PrinterName,''),
			Location=isnull(c.Location,'')
			From [dbo].[vPrintForms] a
			Left Outer Join [dbo].[LocationForms] b On a.PrintFormID=b.PrintFormID
				and b.LocationID=@EntityID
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

Create Procedure [dbo].[uspUpdCrudLocationForms] 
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
			Delete From [dbo].[LocationForms]
				Where LocationID=@EntityID and PrintTrayID=0
			Update [dbo].[LocationForms]
				Set PrintTrayID=x.PrintTrayID
				From [dbo].[LocationForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
				Where a.LocationID=@EntityID and a.PrintFormID=x.PrintFormID
			Insert Into [dbo].[LocationForms]
				(LocationID,PrintFormID,PrintTrayID)
				Select @EntityID,x.PrintFormID,x.PrintTrayID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
					Left Outer Join [dbo].[LocationForms] y On 
						@EntityID=y.LocationID and x.PrintFormID=y.PrintFormID
					Where y.LocationID Is Null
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

Create Procedure [dbo].[uspAddCrudLocations]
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
			Insert Into [dbo].[Locations]
				(Name,Active,PrintServerID,CreUser)
				Select Name,Active,PrintServerID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Active bit,PrintServerID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudLocationForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [dbo].[uspUpdCrudLocations]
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
			Update [dbo].[Locations]
				Set Name=x.Name,Active=x.Active,PrintServerID=x.PrintServerID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Locations] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LocationID int,Name varchar(20),Active bit,
						PrintServerID int) x
				Where a.LocationID=x.LocationID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select LocationID 
				From OpenXml (@iDoc,@XmlPath,2) With (LocationID int))
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudLocationForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [dbo].[uspDelCrudLocations] 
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
		Delete From [dbo].[Locations]
			Where LocationID In (Select LocationID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (LocationID int))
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

Create Procedure [dbo].[uspActCrudLocations] 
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
		Update [dbo].[Locations] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Locations]
			Where LocationID In (Select LocationID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (LocationID int))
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

Create Procedure [dbo].[uspGetCrudLocations] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Locations]'
		Set @Columns='Locationid,name,active,enabled,printserverid,
			upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspRepMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsMenu]
GO	

Create Procedure [dbo].[uspRepMenu]
(
	@PadID Tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select PadID,PadName,PadOrdNum,
			MenuID,SubMenu,Header,AssemblyName,
			ParentControl,UserControl,Icon,
			Parameter,OrdNum,Note,
			AccessFilterID,AccessFilterName
			From [dbo].[vMenu]
			Where PadID=@PadID OR @PadID=0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetRegsMenu] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vMenu]'
		Set @Columns='padid,padname,padordnum,
			menuid,submenu,header,assemblyname,parentcontrol,
			usercontrol,icon,parameter,ordnum,note,
			accessfilterid,accessfiltername'
		If len(@Condition)>0 and @Condition<>'0'
			Set @Condition=' Where PadID='+@Condition
		Set @Sql='Select '+@Columns+' From '+@Source+@Condition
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

Create Procedure [dbo].[uspUpdRegsMenu]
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
			Delete From [dbo].[Menu] Where MenuID Not In
				(Select MenuID From OpenXml (@iDoc,@XmlPath,2) With (MenuID int))
					and PadID in (Select PadID From OpenXml (@iDoc,@XmlPath,2) With (PadID int))

			Update [dbo].[Menu]
				Set PadID=x.PadID,SubMenu=x.SubMenu,Header=x.Header,
					AssemblyName=x.AssemblyName,
					ParentControl=x.ParentControl,
					UserControl=x.UserControl,Note=x.Note,
					Icon=x.Icon,Parameter=x.Parameter,OrdNum=x.OrdNum,
					AccessFilterID=x.AccessFilterID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Menu] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (MenuID int,PadID int,SubMenu varchar(50),
						Header varchar(50),AssemblyName varchar(50),
						ParentControl varchar(50),AccessFilterID int,
						UserControl varchar(50),Note varchar(250),
						Icon varchar(50),Parameter varchar(20),OrdNum int) x
				Where a.MenuID=x.MenuID	

			Insert Into [dbo].[Menu]
				(PadID,SubMenu,Header,AssemblyName,ParentControl,
					UserControl,Icon,Parameter,OrdNum,Note,AccessFilterID)
				Select x.PadID,x.SubMenu,x.Header,x.AssemblyName,
					x.ParentControl,x.UserControl,x.Icon,x.Parameter,
					x.OrdNum,x.Note,x.AccessFilterID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (MenuID int,PadID int,SubMenu varchar(50),
						Header varchar(50),AssemblyName varchar(50),
						ParentControl varchar(50),AccessFilterID int,
						UserControl varchar(50),Note varchar(250),
						Icon varchar(50),Parameter varchar(20),OrdNum int) x
					Left Outer Join [dbo].[Menu] y On x.MenuID=y.MenuID
					Where y.MenuID Is Null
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetPadMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPadMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPadMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPadMenu]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPadMenu]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPadMenu]
GO

Create Procedure [dbo].[uspGetPadMenu]
As
Begin
	Select PadID,Name,OrdNum
		From [dbo].[PadMenu]
End	
GO

Create Procedure [dbo].[uspGetRegsPadMenu] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PadMenu]'
		Set @Columns='padid,name,icon,ordnum'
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

Create Procedure [dbo].[uspUpdRegsPadMenu]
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
			Delete From [dbo].[PadMenu]	
				Where PadID Not In (Select PadID
				From OpenXml (@iDoc,@XmlPath,2) 
					With (PadID int))
			Update [dbo].[PadMenu]
				Set Name=x.Name,Icon=x.Icon,
					OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PadMenu] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PadID int,Name varchar(50),
						Icon varchar(50),OrdNum int) x
				Where a.PadID=x.PadID	
			Insert Into [dbo].[PadMenu]
				(Name,Icon,OrdNum)
				Select x.Name,x.Icon,x.OrdNum
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PadID int,Name varchar(50),
						Icon varchar(50),OrdNum int) x
					Left Outer Join [dbo].[PadMenu] y On x.PadID=y.PadID
					Where y.PadID Is Null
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPaperSizes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPaperSizes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPaperSizes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPaperSizes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPaperSizes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPaperSizes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPaperSizes]
GO

Create Procedure [dbo].[uspGetPaperSizes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PaperSizeID,Name
			From [dbo].[PaperSizes]
			Where Enabled=1 and Active=1 
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudPaperSizes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[PaperSizes]
				(Name,Active,Length,Width,CreUser)
				Select Name,Active,Length,Width,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Length int,Width int,Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [dbo].[uspUpdCrudPaperSizes]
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
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[PaperSizes]
				Set Name=x.Name,Active=x.Active,
					Length=x.Length,Width=x.Width,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PaperSizes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PaperSizeID int,Name varchar(20),
						Active bit,Length int,Width int) x
				Where a.PaperSizeID=x.PaperSizeID	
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

Create Procedure [dbo].[uspDelCrudPaperSizes] 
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
		Delete From [dbo].[PaperSizes]
			Where PaperSizeID In (Select PaperSizeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PaperSizeID int))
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


Create Procedure [dbo].[uspActCrudPaperSizes] 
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
		Update [dbo].[PaperSizes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[PaperSizes]
			Where PaperSizeID In (Select PaperSizeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PaperSizeID int))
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

Create Procedure [dbo].[uspGetCrudPaperSizes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PaperSizes]'
		Set @Columns='PaperSizeid,name,length,width,active,enabled,
			upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspGetPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPaperTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPaperTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPaperTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPaperTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPaperTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPaperTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPaperTypes]
GO

Create Procedure [dbo].[uspGetPaperTypes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PaperTypeID,Name
			From [dbo].[PaperTypes]
			Where Enabled=1 and Active=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudPaperTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[PaperTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [dbo].[uspUpdCrudPaperTypes]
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
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[PaperTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PaperTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PaperTypeID int,Name varchar(20),
						Active bit) x
				Where a.PaperTypeID=x.PaperTypeID	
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

Create Procedure [dbo].[uspDelCrudPaperTypes] 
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
		Delete From [dbo].[PaperTypes]
			Where PaperTypeID In (Select PaperTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PaperTypeID int))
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


Create Procedure [dbo].[uspActCrudPaperTypes] 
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
		Update [dbo].[PaperTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[PaperTypes]
			Where PaperTypeID In (Select PaperTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PaperTypeID int))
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

Create Procedure [dbo].[uspGetCrudPaperTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PaperTypes]'
		Set @Columns='PaperTypeid,name,active,enabled,
			upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetParameters]
GO

Create Procedure [dbo].[uspGetParameters]
(
	@Condition varchar(200)
)
As
Begin
	Select a.SRVFileName,a.SRVFilePath
		From [dbo].[Parameters] a
		Where a.ParameterID=1
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepPermissionGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPermissionGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPermissionGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPermissionGroups]
GO

Create Procedure [dbo].[uspRepPermissionGroups]
(
	@UserGroupID tinyint,@UserProfileID tinyint,
	@PadID Tinyint,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.UserGroupID,UserGroupName=isnull(f.Name,''),
			a.UserProfileID,UserProfileName=isnull(g.Name,''),
			b.SubMenu,a.MenuID,MenuName=b.Header,b.OrdNum,b.Note,
			PadName=isnull(c.Name,''),PadOrdNum=isnull(c.OrdNum,0),
			UserLevelID=a.UserLevelID,UserLevelName=isnull(d.Name,''),
			TemplateID=a.TemplateID,TemplateName=isnull(e.Name,''),
			a.IsVisible,a.IsEnabled,a.IsShortCut,
			a.IsEnabledQ,a.IsEnabledR,a.IsEnabledI,
			a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
			From [dbo].[PermissionGroups] a
			Left Outer Join [dbo].[Menu] b On a.MenuID=b.MenuID
			Left Outer Join [dbo].[PadMenu] c On b.PadID=c.PadID
			Left Outer Join [dbo].[UserLevels] d On a.UserLevelID=d.UserLevelID
			Left Outer Join [dbo].[Templates] e On a.TemplateID=e.TemplateID
			Left Outer Join [dbo].[UserGroups] f On a.UserGroupID=f.UserGroupID
			Left Outer Join [dbo].[UserProfiles] g On a.UserProfileID=g.UserProfileID
			Where (a.UserGroupID=@UserGroupID or @UserGroupID=0)
				and (a.UserProfileID=@UserProfileID or @UserProfileID=0)
				and (b.PadID=@PadID OR @PadID=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetRegsPermissionGroups] 
	(
		@UserGroupID int,@UserProfileID int,
		@SUserGroupID int,@SUserProfileID int,
		@PadID int,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
			a.SubMenu,a.MenuID,MenuName=a.Header,a.OrdNum,
			a.Note,a.ParentControl,
			UserGroupID=@UserGroupID,
			UserProfileID=@UserProfileID,
			UserLevelID=isnull(c.UserLevelID,3),
			UserLevelName=isnull(d.Name,''),
			c.IsVisible,c.IsEnabled,c.IsShortCut,
			TemplateID=ISNULL(c.TemplateID,0),
			TemplateName=ISNULL(e.Name,''),
			c.IsEnabledQ,c.IsEnabledR,c.IsEnabledI,	
			c.IsEnabledU,c.IsEnabledD,c.IsEnabledS
			From [dbo].[Menu] a
			Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
			Left Outer Join [dbo].[PermissionGroups] c On a.MenuID=c.MenuID
				and c.UserGroupID=@SUserGroupID
				and c.UserProfileID=@SUserProfileID
			Left Outer Join [dbo].[UserLevels] d On isnull(c.UserLevelID,3)=d.UserLevelID
			Left Outer Join [dbo].[Templates] e On e.TemplateID=c.TemplateID
			Where a.PadID=@PadID or @PadID=0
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

Create Procedure [dbo].[uspUpdRegsPermissionGroups]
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
			Delete a From [dbo].[PermissionGroups] a,
				(Select UserGroupID,UserProfileID,MenuID
					From OpenXml (@iDoc,@XmlPath,2)
						With (UserGroupID int,UserProfileID int,MenuID int,IsVisible bit)
					Where IsVisible=0) b
				Where a.UserGroupID=b.UserGroupID 
					and a.UserProfileID=b.UserProfileID
					and a.MenuID=b.MenuID

			Update [dbo].[PermissionGroups]
				Set IsVisible=z.IsVisible,IsEnabled=z.IsEnabled,
					UserLevelID=z.UserLevelID,TemplateID=z.TemplateID,
					IsEnabledQ=z.IsEnabledQ,IsEnabledR=z.IsEnabledR,
					IsEnabledI=z.IsEnabledI,IsEnabledU=z.IsEnabledU,
					IsEnabledD=z.IsEnabledD,IsEnabledS=z.IsEnabledS,
					IsShortCut=z.IsShortCut
				From [dbo].[PermissionGroups] y,
				(Select UserGroupID,UserProfileID,MenuID,IsVisible,IsEnabled,
					UserLevelID,TemplateID,IsShortCut,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserProfileID int,MenuID int,IsVisible bit,IsEnabled bit,
						IsShortCut bit,UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit)) z
				Where y.UserGroupID=z.UserGroupID and y.UserProfileID=z.UserProfileID
					and y.MenuID=z.MenuID

			Insert Into [dbo].[PermissionGroups]
				(UserGroupID,UserProfileID,MenuID,IsVisible,IsEnabled,
					UserLevelID,TemplateID,IsShortCut,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
				Select x.UserGroupID,x.UserProfileID,x.MenuID,x.IsVisible,x.IsEnabled,
					x.UserLevelID,x.TemplateID,x.IsShortCut,
					x.IsEnabledQ,x.IsEnabledR,x.IsEnabledI,x.IsEnabledU,x.IsEnabledD,x.IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserProfileID int,MenuID int,IsVisible bit,IsEnabled bit,
						IsShortCut bit,UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit) x
					Left Outer Join [dbo].[PermissionGroups] y On x.UserGroupID=y.UserGroupID
						and x.UserProfileID=y.UserProfileID and x.MenuID=y.MenuID
					Where y.MenuID Is Null and x.IsVisible=1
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
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepPermissions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetRegsPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPermissions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPermissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPermissions]
GO

Create Procedure [dbo].[uspRepPermissions]
(
	@UserID int,
	@UserGroupID tinyint,@UserProfileID tinyint,
	@PadID Tinyint,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.UserID,UserName=isnull(f.UserName,''),
			f.UserGroupID,UserGroupName=isnull(g.Name,''),
			f.UserProfileID,UserProfileName=isnull(h.Name,''),
			b.SubMenu,a.MenuID,MenuName=b.Header,b.OrdNum,b.Note,
			PadName=isnull(c.Name,''),PadOrdNum=isnull(c.OrdNum,0),
			UserLevelID=a.UserLevelID,UserLevelName=isnull(d.Name,''),
			TemplateID=a.TemplateID,TemplateName=isnull(e.Name,''),
			a.IsVisible,a.IsEnabled,a.IsCustom,IsFilter=isnull(z.IsFilter,0),
			IsShortCut=case when i.MenuID=null then 0 else 1 end,
			a.IsEnabledQ,a.IsEnabledR,a.IsEnabledI,
			a.IsEnabledU,a.IsEnabledD,a.IsEnabledS
			From [dbo].[Permissions] a
			Left Outer Join [dbo].[Menu] b On a.MenuID=b.MenuID
			Left Outer Join [dbo].[PadMenu] c On b.PadID=c.PadID
			Left Outer Join [dbo].[UserLevels] d On a.UserLevelID=d.UserLevelID
			Left Outer Join [dbo].[Templates] e On a.TemplateID=e.TemplateID
			Left Outer Join [dbo].[Users] f On a.UserID=f.UserID
			Left Outer Join [dbo].[UserGroups] g On f.UserGroupID=g.UserGroupID
			Left Outer Join [dbo].[UserProfiles] h On f.UserProfileID=h.UserProfileID
			Left Outer Join [dbo].[MenuUsers] i On a.UserID=i.UserID
				and a.MenuID=i.MenuID
			Left Outer Join [dbo].[vUsersAccessFilters] z On a.UserID=z.UserID
				and b.AccessFilterID=z.AccessFilterID
			Where (a.UserID=@UserID or @UserID=0)
				and (f.UserGroupID=@UserGroupID or @UserGroupID=0)
				and (f.UserProfileID=@UserProfileID or @UserProfileID=0)
				and (b.PadID=@PadID OR @PadID=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspGetRegsPermissions] 
	(
		@UserID int,@SUserID int,
		@PadID int,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @UserGroupID int,@UserProfileID int
		Select @UserGroupID=UserGroupID,@UserProfileID=UserProfileID
			From [dbo].[Users] Where UserID=@UserID
		Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
			a.SubMenu,a.MenuID,MenuName=a.Header,a.OrdNum,
			a.Note,a.ParentControl,
			UserID=@UserID,
			UserGroupID=0,
			UserProfileID=0,
			UserLevelID=isnull(c.UserLevelID,3),
			UserLevelName=isnull(d.Name,''),
			c.IsVisible,c.IsEnabled,
			IsShortCut=case when c.IsVisible is null then null 
				when f.MenuID is null then 0 else 1 end,
			TemplateID=ISNULL(c.TemplateID,0),
			TemplateName=ISNULL(e.Name,''),
			c.IsEnabledQ,c.IsEnabledR,c.IsEnabledI,	
			c.IsEnabledU,c.IsEnabledD,c.IsEnabledS,
			IsFilter=isnull(y.IsFilter,0),MenuIsFilter=isnull(z.IsFilter,0),
			IsCustom=isnull(c.IsCustom,0)
			From [dbo].[Menu] a
			Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
			Left Outer Join [dbo].[Permissions] c On a.MenuID=c.MenuID
				and c.UserID=@SUserID
			Left Outer Join [dbo].[UserLevels] d On isnull(c.UserLevelID,3)=d.UserLevelID
			Left Outer Join [dbo].[Templates] e On e.TemplateID=c.TemplateID
			Left Outer Join [dbo].[MenuUsers] f On a.MenuID=f.MenuID
				and f.UserID=@SUserID
			Left Outer Join [dbo].[vUsersAccessFilters] y On c.UserID=y.UserID
				and a.AccessFilterID=y.AccessFilterID
			Left Outer Join [dbo].[vUsersAccessFilters] z On @SUserID=z.UserID
				and a.AccessFilterID=z.AccessFilterID
			Where a.PadID=@PadID or @PadID=0
		Union
		Select a.PadID,PadName=b.name,PadOrdNum=b.OrdNum,
			a.SubMenu,a.MenuID,MenuName=a.Header,a.OrdNum,
			a.Note,a.ParentControl,
			UserID=0,
			UserGroupID=@UserGroupID,
			UserProfileID=@UserProfileID,
			UserLevelID=isnull(c.UserLevelID,3),
			UserLevelName=isnull(d.Name,''),
			c.IsVisible,c.IsEnabled,c.IsShortCut,
			TemplateID=ISNULL(c.TemplateID,0),
			TemplateName=ISNULL(e.Name,''),
			c.IsEnabledQ,c.IsEnabledR,c.IsEnabledI,	
			c.IsEnabledU,c.IsEnabledD,c.IsEnabledS,
			IsFilter=0,MenuIsFilter=0,IsCustom=0
			From [dbo].[Menu] a
			Left Outer Join [dbo].[PadMenu] b On a.PadID=b.PadID
			Left Outer Join [dbo].[PermissionGroups] c On a.MenuID=c.MenuID
				and c.UserGroupID=@UserGroupID
				and c.UserProfileID=@UserProfileID
			Left Outer Join [dbo].[UserLevels] d On c.UserLevelID=d.UserLevelID
			Left Outer Join [dbo].[Templates] e On e.TemplateID=c.TemplateID
			Where a.PadID=@PadID or @PadID=0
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

Create Procedure [dbo].[uspUpdRegsPermissions]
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
			Delete a From [dbo].[Permissions] a,
				(Select UserID,MenuID
					From OpenXml (@iDoc,@XmlPath,2)
						With (UserID int,MenuID int,IsVisible bit)
					Where IsVisible=0) b
				Where a.UserID=b.UserID and a.MenuID=b.MenuID

			Update [dbo].[Permissions]
				Set IsVisible=z.IsVisible,IsEnabled=z.IsEnabled,
					UserLevelID=z.UserLevelID,TemplateID=z.TemplateID,
					IsEnabledQ=z.IsEnabledQ,IsEnabledR=z.IsEnabledR,
					IsEnabledI=z.IsEnabledI,IsEnabledU=z.IsEnabledU,
					IsEnabledD=z.IsEnabledD,IsEnabledS=z.IsEnabledS,
					IsCustom=z.IsCustom
				From [dbo].[Permissions] y,
				(Select UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,IsCustom,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsVisible bit,IsEnabled bit,IsCustom bit,
						UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit)) z
				Where y.UserID=z.UserID and y.MenuID=z.MenuID

			Insert Into [dbo].[Permissions]
				(UserID,MenuID,IsVisible,IsEnabled,UserLevelID,TemplateID,IsCustom,
					IsEnabledQ,IsEnabledR,IsEnabledI,IsEnabledU,IsEnabledD,IsEnabledS)
				Select x.UserID,x.MenuID,x.IsVisible,x.IsEnabled,x.UserLevelID,x.TemplateID,x.IsCustom,
					x.IsEnabledQ,x.IsEnabledR,x.IsEnabledI,x.IsEnabledU,x.IsEnabledD,x.IsEnabledS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsVisible bit,IsEnabled bit,IsCustom bit,
						UserLevelID int,TemplateID int,IsEnabledQ bit,IsEnabledR bit,
						IsEnabledI bit,IsEnabledU bit,IsEnabledD bit,IsEnabledS bit) x
					Left Outer Join [dbo].[Permissions] y On y.UserID=x.UserID
						and y.MenuID=x.MenuID
					Where y.MenuID is null and x.IsVisible=1

			Insert Into [dbo].[MenuUsers]
				(UserID,MenuID,OrdNum,IsOpen)
				Select a.UserID,a.MenuID,(d.OrdNum*1000)+c.OrdNum,0
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,MenuID int,IsVisible bit,IsShortCut bit) a
					Left Outer Join [dbo].[MenuUsers] b On a.UserID=b.UserID
						and a.MenuID=b.MenuID
					Left Outer Join [dbo].[Menu] c On a.MenuID=c.MenuID
					Left Outer Join [dbo].[PadMenu] d On c.PadID=d.PadID
					Where a.IsVisible=1 and a.IsShortCut=1 
						and b.UserID is null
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspRepPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPrinters]
GO

Create Procedure [dbo].[uspGetPrinters]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PrinterID,Name
			From [dbo].[Printers]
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

Create Procedure [dbo].[uspRepPrinters]
(
	@Filter TinyInt,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.PrinterID,a.Name,a.Description,a.IPAddress,a.Active,
			a.Maintenance,a.Trays,a.TraysPrn,
			a.LocationID,LocationName=isnull(b.Name,'')
			From [dbo].[Printers] a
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

Create Procedure [dbo].[uspAddCrudPrinters]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathPrinterTrays varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[Printers]
				(Name,Description,Active,Trays,TraysPrn,Maintenance,MacAddress,
					LocationID,IPAddress,Driver,ComputerID,CreUser)
				Select Name,Description,Active,Trays,TraysPrn,Maintenance,MacAddress,
					LocationID,IPAddress,Driver,ComputerID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Description varchar(100),
						Active bit,Trays tinyint,TraysPrn bit,IPAddress char(15),
						Maintenance bit,MacAddress char(12),
						LocationID int,Driver varchar(50),
						ComputerID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudPrinterTrays] @XmlPathPrinterTrays,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [dbo].[uspUpdCrudPrinters]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathPrinterTrays varchar(100),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[Printers]
				Set Name=x.Name,Description=x.Description,
					Active=x.Active,Trays=x.Trays,TraysPrn=x.TraysPrn,
					Maintenance=x.Maintenance,MacAddress=x.MacAddress,
					IPAddress=x.IPAddress,ComputerID=x.ComputerID,
					LocationID=x.LocationID,Driver=x.Driver,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Printers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrinterID int,Name varchar(20),
						Description varchar(100),Active bit,IPAddress char(15),
						Trays tinyint,TraysPrn bit,Maintenance bit,MacAddress char(12),
						LocationID int,Driver varchar(50),ComputerID int) x
				Where a.PrinterID=x.PrinterID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select PrinterID 
				From OpenXml (@iDoc,@XmlPath,2) With (PrinterID int))
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudPrinterTrays] @XmlPathPrinterTrays,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [dbo].[uspDelCrudPrinters] 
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
		Delete From [dbo].[Printers]
			Where PrinterID In (Select PrinterID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrinterID int))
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

Create Procedure [dbo].[uspActCrudPrinters] 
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
		Update [dbo].[Printers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Printers]
			Where PrinterID In (Select PrinterID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrinterID int))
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

Create Procedure [dbo].[uspGetCrudPrinters] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vPrinters]'
		Set @Columns='Printerid,name,description,active,enabled,trays,traysprn,maintenance,macaddress,
			locationid,locationname,ipaddress,driver,computerid,upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspGetRegsPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetRegsPrinters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdRegsPrinters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdRegsPrinters]
GO	

Create Procedure [dbo].[uspGetRegsPrinters] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Select a.PrinterID,a.Name,a.Description,a.IPAddress,a.Active,
			a.Trays,a.TraysPrn,a.Maintenance,
			a.LocationID,LocationName=isnull(b.Name,'')
			From [dbo].[Printers] a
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

Create Procedure [dbo].[uspUpdRegsPrinters]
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
			Delete From [dbo].[Printers] Where PrinterID Not In
				(Select PrinterID From OpenXml (@iDoc,@XmlPath,2) With (PrinterID int))
			Update [dbo].[Printers]
				Set Name=x.Name,Trays=x.Trays,TraysPrn=x.TraysPrn,
					LocationID=x.LocationID,Description=x.Description,
					IPAddress=x.IPAddress,MacAddress=x.MacAddress,
					Maintenance=x.Maintenance,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Printers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrinterID int,Name varchar(20),Description varchar(100),
						Active bit,Maintenance bit,Trays int,TraysPrn bit,
						IPAddress char(15),MacAddress char(12),LocationID int) x
				Where a.PrinterID=x.PrinterID	
			Insert Into [dbo].[Printers]
				(Name,Trays,Description,LocationID,IPAddress,MacAddress,Maintenance,Active)
				Select x.Name,x.Trays,x.Description,x.LocationID,x.IPAddress,x.MacAddress,x.Maintenance,x.Active
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrinterID int,Name varchar(20),Description varchar(100),
						Active bit,Maintenance bit,Trays int,
						IPAddress char(15),MacAddress char(12),LocationID int) x
					Left Outer Join [dbo].[Printers] y On x.PrinterID=y.PrinterID
					Where y.PrinterID Is Null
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPrinterTrays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPrinterTrays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPrinterTrays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPrinterTrays]
GO

Create Procedure [dbo].[uspGetCrudPrinterTrays] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @i tinyint=1,@Trays tinyint=
			(Select Trays From [dbo].[Printers] Where PrinterID=@EntityID)
		Create Table #Trays (Tray tinyint)
		While @i<=@Trays
			Begin
				Insert Into #Trays (Tray) Values (@i)
				Set @i=@i+1
			End
		Select PrinterID=@EntityID,a.Tray,PrintTrayID=isnull(b.PrintTrayID,0),
			Active=isnull(b.Active,0),IsPrivate=isnull(b.IsPrivate,0),
			PrintFormID=isnull(b.PrintFormID,0),PrintFormName=isnull(c.Name,''),
			PaperSize=isnull(c.PaperSize,''),PaperType=isnull(c.PaperType,''),
			Orientation=isnull(c.Orientation,''),BothSides=isnull(c.BothSides,''),
			PagesPerSheet=isnull(c.PagesPerSheet,0)
			From #Trays a
			Left Outer Join [dbo].[PrinterTrays] b On b.PrinterID=@EntityID
				and a.Tray=b.Tray
			Left Outer Join [dbo].[vPrintForms] c On b.PrintFormID=c.PrintFormID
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

Create Procedure [dbo].[uspUpdCrudPrinterTrays] 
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
			Update [dbo].[PrinterTrays]
				Set PrintFormID=x.PrintFormID,
					Active=x.Active,IsPrivate=x.IsPrivate
				From [dbo].[PrinterTrays] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintTrayID int,PrintFormID int,
						Active bit,IsPrivate bit) x
				Where a.PrintTrayID=x.PrintTrayID
			Insert Into [dbo].[PrinterTrays]
				(PrinterID,Tray,PrintFormID,Active,IsPrivate)
				Select @EntityID,x.Tray,x.PrintFormID,x.Active,x.IsPrivate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrinterID int,Tray tinyint,PrintFormID int,
						Active bit,IsPrivate bit) x
					Left Outer Join [dbo].[PrinterTrays] y On 
						@EntityID=y.PrinterID and x.Tray=y.Tray
					Where y.PrinterID Is Null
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPrintForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPrintForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPrintForms]
GO

Create Procedure [dbo].[uspGetPrintForms]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PrintFormID,a.Name,PaperSize=isnull(b.Name,''),
			PaperType=isnull(c.Name,''),a.Orientation,
			a.BothSides,a.PagesPerSheet
			From [dbo].[PrintForms] a
			Left Outer Join [dbo].[PaperSizes] b On a.PaperSizeID=b.PaperSizeID
			Left Outer Join [dbo].[PaperTypes] c On a.PaperTypeID=c.PaperTypeID
			Where a.Active=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudPrintForms]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[PrintForms]
				(Name,Active,PaperSizeID,PaperTypeID,Orientation,
					BothSides,PagesPerSheet,CreUser)
				Select Name,Active,PaperSizeID,PaperTypeID,Orientation,
					BothSides,PagesPerSheet,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Active bit,PaperSizeID tinyint,
						PaperTypeID tinyint,Orientation char(10),
						BothSides varchar(20),PagesPerSheet tinyint)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [dbo].[uspUpdCrudPrintForms]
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
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[PrintForms]
				Set Name=x.Name,Active=x.Active,PaperSizeID=x.PaperSizeID,
					PaperTypeID=x.PaperTypeID,Orientation=x.Orientation,
					BothSides=x.BothSides,PagesPerSheet=x.PagesPerSheet,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PrintForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,Name varchar(20),Active bit,
						PaperSizeID tinyint,PaperTypeID tinyint,
						Orientation char(10),BothSides varchar(20),
						PagesPerSheet tinyint) x
				Where a.PrintFormID=x.PrintFormID	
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

Create Procedure [dbo].[uspDelCrudPrintForms] 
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
		Delete From [dbo].[PrintForms]
			Where PrintFormID In (Select PrintFormID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrintFormID int))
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


Create Procedure [dbo].[uspActCrudPrintForms] 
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
		Update [dbo].[PrintForms] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[PrintForms]
			Where PrintFormID In (Select PrintFormID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrintFormID int))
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

Create Procedure [dbo].[uspGetCrudPrintForms] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PrintForms]'
		Set @Columns='PrintFormID,name,active,enabled,papersizeid,papertypeid,bothsides,
			orientation,pagespersheet,upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspGetPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrintServers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudPrintServers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudPrintServers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudPrintServers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudPrintServers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudPrintServers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudPrintServers]
GO

Create Procedure [dbo].[uspGetPrintServers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PrintServerID,Name,Location
			From [dbo].[PrintServers]
			Where Enabled=1 and Active=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudPrintServers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [dbo].[PrintServers]
				(Name,Active,Location,CreUser)
				Select Name,Active,Location,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(20),Active bit,Location varchar(50))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [dbo].[uspUpdCrudPrintServers]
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
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[PrintServers]
				Set Name=x.Name,Active=x.Active,Location=x.Location,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[PrintServers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintServerID int,Name varchar(20),
						Active bit,Location varchar(50)) x
				Where a.PrintServerID=x.PrintServerID	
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

Create Procedure [dbo].[uspDelCrudPrintServers] 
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
		Delete From [dbo].[PrintServers]
			Where PrintServerID In (Select PrintServerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrintServerID int))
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


Create Procedure [dbo].[uspActCrudPrintServers] 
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
		Update [dbo].[PrintServers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[PrintServers]
			Where PrintServerID In (Select PrintServerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PrintServerID int))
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

Create Procedure [dbo].[uspGetCrudPrintServers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[PrintServers]'
		Set @Columns='PrintServerid,name,active,enabled,location,
			upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspAddCrudProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudProcess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudProcess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudProcess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudProcess]
GO


Create Procedure [dbo].[uspAddCrudProcess]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[Process]
				(Name,Folder,CreUser)
				Select Name,Folder,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(100),Folder varchar(100))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudProcess]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[Process]
				Set Name=x.Name,Folder=x.Folder,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Process] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProcID int,Name varchar(100),
						Folder varchar(100)) x
				Where a.ProcID=x.ProcID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspDelCrudProcess] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[Process]
			Where ProcID In (Select ProcID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ProcID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetCrudProcess] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Process]'
		Set @Columns='ProcID,name,Folder,
			upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspGetTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudTemplateDetails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudTemplateDetails]
GO

Create Procedure [dbo].[uspGetTemplates]
(
	@MenuID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select TemplateID,Name
			From [dbo].[Templates]
			Where MenuID=@MenuID and Enabled=1 and Active=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudTemplates]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetails varchar(50),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@EntityID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[Templates]
				(Name,Active,MenuID,UserControl,CreUser)
				Select Name,Active,MenuID,UserControl,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,MenuID int,UserControl varchar(50))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Set @EntityID=(Select Scope_Identity())

			Insert Into [dbo].[TemplateDetails]
				(TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule)
					Select @EntityID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule
					From OpenXml (@iDoc,@XmlPathDetails,2) 
					With (PageNo tinyint,OrdNum tinyint,
					Field varchar(30),Label varchar(30),AssemblyName varchar(60),
					ClassName varchar(60),StyleName varchar(60),CntAddRow bit,
					CntVerticalOrientation bit,CntIsRequired bit,
					CntIsGridQuery bit,CntTipNote varchar(200),CntIsReadOnly bit,
					LblWidth int,LblFontSize tinyint,LblAlignment varchar(6),
					LblFontStyle varchar(50),LblForeGround varchar(20),
					LblBackGround varchar(20),ValWidth int,ValFontSize tinyint,
					ValBinding bit,TxtAlignment varchar(6),
					TxtCharacterCasing varchar(6),TxtDataType varchar(20),
					TxtMask varchar(20),TxtStringFormatEnabled varchar(20),
					TxtStringFormatDisabled varchar(20),TxtValidationRule varchar(50))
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

Create Procedure [dbo].[uspUpdCrudTemplates]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetails varchar(50),@UserLog varchar(20)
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
			Update [dbo].[Templates]
				Set Name=x.Name,Active=x.Active,
					MenuID=x.MenuID,UserControl=x.UserControl,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Templates] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TemplateID int,Name char(30),Active bit,
						MenuID int,UserControl varchar(50)) x
				Where a.TemplateID=x.TemplateID	
			Set @Flag=@@Rowcount

			Delete From [dbo].[TemplateDetails]
				Where TemplateID in (Select TemplateID From	
				OpenXml (@iDoc,@XmlPathDetails,2) With (TemplateID int)
				Group By TemplateID)
			Insert Into [dbo].[TemplateDetails]
				(TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule)
					Select TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule
					From OpenXml (@iDoc,@XmlPathDetails,2) 
					With (TemplateID int,PageNo tinyint,OrdNum tinyint,
					Field varchar(30),Label varchar(30),AssemblyName varchar(60),
					ClassName varchar(60),StyleName varchar(60),CntAddRow bit,
					CntVerticalOrientation bit,CntIsRequired bit,
					CntIsGridQuery bit,CntTipNote varchar(200),CntIsReadOnly bit,
					LblWidth int,LblFontSize tinyint,LblAlignment varchar(6),
					LblFontStyle varchar(50),LblForeGround varchar(20),
					LblBackGround varchar(20),ValWidth int,ValFontSize tinyint,
					ValBinding bit,TxtAlignment varchar(6),
					TxtCharacterCasing varchar(6),TxtDataType varchar(20),
					TxtMask varchar(20),TxtStringFormatEnabled varchar(20),
					TxtStringFormatDisabled varchar(20),TxtValidationRule varchar(50))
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

Create or alter Procedure [dbo].[uspGetCrudTemplates] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Templates]'
		Set @Columns='Templateid,name,active,menuid,usercontrol,enabled,
			upduser,upddate,creuser,credate' 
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

Create or alter Procedure [dbo].[uspGetCrudTemplates] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vTemplates]'
		Set @Columns='Templateid,name,active,enabled,
			padid,padname,menuid,menuname,usercontrol,
			upduser,upddate,creuser,credate' 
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

Create Procedure [dbo].[uspActCrudTemplates] 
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
		Update [dbo].[Templates] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Templates]
			Where TemplateID In (Select TemplateID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TemplateID int))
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

Create Procedure [dbo].[uspGetCrudTemplateDetails] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Sql varchar(1000)
		Set @Sql='Select * From [dbo].[TemplateDetails] Where TemplateID='+
			Convert(char,@EntityID)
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
	OBJECT_ID(N'[dbo].[uspAddCrudThemes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudThemes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudThemes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudThemes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudThemes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudThemes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudThemes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudThemes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetThemes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetThemes]
GO

Create Procedure [dbo].[uspGetThemes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ThemeID,Name,Skin,Active
			From [dbo].[Themes] 
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudThemes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[Themes]
				(Name,Skin,CreUser)
				Select Name,Skin,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Skin char(20))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudThemes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[Themes]
				Set Name=x.Name,Skin=x.Skin,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Themes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ThemeID int,Name char(30),Skin char(20)) x
				Where a.ThemeID=x.ThemeID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspDelCrudThemes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[Themes]
			Where ThemeID In (Select ThemeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ThemeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetCrudThemes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Themes]'
		Set @Columns='Themeid,name,skin,
			upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspUpdCrudUserGroupForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUserGroupForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUserGroupForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUserGroupForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudUserGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUserGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUserGroups]
GO

Create Procedure [dbo].[uspGetCrudUserGroupForms] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserGroupID=@EntityID,a.PrintFormID,PrintFormName=a.Name,
			a.PaperSize,a.PaperType,a.Orientation,a.BothSides,a.PagesPerSheet,
			PrintTrayID=isnull(c.PrintTrayID,0),PrinterName=isnull(c.PrinterName,''),
			Location=isnull(c.Location,'')
			From [dbo].[vPrintForms] a
			Left Outer Join [dbo].[UserGroupForms] b On a.PrintFormID=b.PrintFormID
				and b.UserGroupID=@EntityID
			Left Outer Join [dbo].[vPrinterTrays] c On b.PrintTrayID=c.PrintTrayID
			Where a.Active=1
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

Create Procedure [dbo].[uspUpdCrudUserGroupForms] 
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
			Delete From [dbo].[UserGroupForms]
				Where UserGroupID=@EntityID and PrintTrayID=0
			Update [dbo].[UserGroupForms]
				Set PrintTrayID=x.PrintTrayID
				From [dbo].[UserGroupForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
				Where a.UserGroupID=@EntityID and a.PrintFormID=x.PrintFormID
			Insert Into [dbo].[UserGroupForms]
				(UserGroupID,PrintFormID,PrintTrayID)
				Select @EntityID,x.PrintFormID,x.PrintTrayID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PrintFormID int,PrintTrayID int) x
					Left Outer Join [dbo].[UserGroupForms] y On 
						@EntityID=y.UserGroupID and x.PrintFormID=y.PrintFormID
					Where y.UserGroupID Is Null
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

Create Procedure [dbo].[uspGetUserGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserGroupID,Name,Active
			From [dbo].[UserGroups]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudUserGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPrinterForms varchar(100),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[UserGroups]
				(Name,Active,PrintServerID,LocationID,CreUser)
				Select Name,Active,PrintServerID,LocationID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,
						PrintServerID tinyint,LocationID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudUserGroupForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudUserGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPrinterForms varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[UserGroups]
				Set Name=x.Name,Active=x.Active,
					PrintServerID=x.PrintServerID,LocationID=x.LocationID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[UserGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,Name char(30),Active bit,
						PrintServerID tinyint,LocationID int) x
				Where a.UserGroupID=x.UserGroupID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select UserGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (UserGroupID int))
			Exec sp_xml_removedocument @iDoc
			Exec [dbo].[uspUpdCrudUserGroupForms] @XmlPathPrinterForms,@XmlEntity,@EntityID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspDelCrudUserGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[UserGroups]
			Where UserGroupID In (Select UserGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspActCrudUserGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[UserGroups] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[UserGroups]
			Where UserGroupID In (Select UserGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetCrudUserGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vUserGroups]'
		Set @Columns='usergroupid,name,active,enabled,printserverid,
			locationid,locationname,upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspGetUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUserLevels]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudUserLevels]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUserLevels]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudUserLevels]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudUserLevels]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUserLevels]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUserLevels]
GO

Create Procedure [dbo].[uspGetUserLevels]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserLevelID,Name
			From [dbo].[UserLevels]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudUserLevels]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[UserLevels]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudUserLevels]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[UserLevels]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[UserLevels] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserLevelID int,Name char(30)) x
				Where a.UserLevelID=x.UserLevelID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspDelCrudUserLevels] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[UserLevels]
			Where UserLevelID In (Select UserLevelID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserLevelID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetCrudUserLevels] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[UserLevels]'
		Set @Columns='UserLevelid,name,
			upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspGetUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetUserProfiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudUserProfiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUserProfiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudUserProfiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudUserProfiles]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUserProfiles]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUserProfiles]
GO

Create Procedure [dbo].[uspGetUserProfiles]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select UserProfileID,Name
			From [dbo].[UserProfiles]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudUserProfiles]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[UserProfiles]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudUserProfiles]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[UserProfiles]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[UserProfiles] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserProfileID int,Name char(30)) x
				Where a.UserProfileID=x.UserProfileID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspDelCrudUserProfiles] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[UserProfiles]
			Where UserProfileID In (Select UserProfileID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserProfileID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetCrudUserProfiles] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[UserProfiles]'
		Set @Columns='UserProfileid,name,
			upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[dbo].[uspRepUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspRepUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudUsers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudUsers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudUsers]
GO

Create Procedure [dbo].[uspRepUsers]
(
	@Filter int,
	@UserGroupID tinyint,@UserProfileID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.UserID,a.UserName,a.Active,a.Resolution,a.FormZoom,a.OpenMenu,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserProfileID,UserProfileName=isnull(c.Name,'')
			From [dbo].[Users] a
			Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
			Left Outer Join [dbo].[UserProfiles] c On a.UserProfileID=c.UserProfileID
			Where a.Enabled=1 and (case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@UserGroupID=0 or @UserGroupID=a.UserGroupID)
				and (@UserProfileID=0 or @UserProfileID=a.UserProfileID))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudUsers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[Users]
				(UserName,Active,UserGroupID,UserProfileID,OpenMenu,
					ThemeID,Email,Resolution,FormZoom,CreUser)
				Select UserName,Active,UserGroupID,UserProfileID,OpenMenu,
					ThemeID,Email,Resolution,FormZoom,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserName char(20),Active bit,UserGroupID int,
						UserProfileID int,ThemeID int,Email varchar(50),
						Resolution varchar(15),FormZoom int,OpenMenu bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Procedure [dbo].[uspUpdCrudUsers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On	
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[Users]
				Set UserName=x.UserName,Active=x.Active,
					UserGroupID=x.UserGroupID,UserProfileID=x.UserProfileID,
					ThemeID=x.ThemeID,Email=x.Email,OpenMenu=x.OpenMenu,
					Resolution=x.Resolution,FormZoom=x.FormZoom,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Users] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,UserName char(20),Active bit,UserGroupID int,
						UserProfileID int,ThemeID int,Email varchar(50),
						Resolution varchar(15),FormZoom int,OpenMenu bit) x
				Where a.UserID=x.UserID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspDelCrudUsers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [dbo].[Users]
			Where UserID In (Select UserID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspActCrudUsers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[Users] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Users]
			Where UserID In (Select UserID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UserID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetCrudUsers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vUsers]'
		Set @Columns='userid,username,active,enabled,usergroupid,usergroupname,
			UserProfileid,UserProfilename,themeid,email,resolution,formzoom,
			upduser,upddate,creuser,credate,openmenu' 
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








