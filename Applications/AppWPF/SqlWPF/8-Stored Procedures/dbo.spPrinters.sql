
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
			a.Trays,a.TraysPrn,a.Maintenance,a.MacAddress,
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



