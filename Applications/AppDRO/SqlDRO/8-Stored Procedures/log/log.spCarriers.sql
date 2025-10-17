IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudCarrierZones]
GO


Create Or Alter Procedure [log].[uspGetCrudCarrierZones] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierZoneID,a.Name,a.Active,a.OrdNum,
			a.CarrierID,CarrierName=isnull(b.Name,''),
			b.OwnCarrier,b.DirDispatch,DCarrierZoneID=isnull(b.DCarrierZoneID,0),
			a.DeliveryHour,a.PickupTime,a.ZonDefault,a.Consolidado,
			a.Note,a.InvTypeID,a.CustomerID,
			a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,a.CDay,a.CFri,a.CSat,
			a.DeliveryPayment,a.LargeVolumes,a.HighValue,a.Fragile,
			a.DevOrders,a.Documents
			From [log].[CarrierZones] a
			Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
			Where a.CarrierID=@EntityID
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

Create Or Alter Procedure [log].[uspUpdCrudCarrierZones]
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
			Declare @Zonas int=(Select count(CarrierZoneID) 
				From OpenXml (@iDoc,@XmlPath,2) With (CarrierZoneID int))
			If isnull(@Zonas,0)>0
				Begin
					Delete From [log].[CarrierZones]
						Where CarrierID=@EntityID and rtrim(Name) Not In 
						(Select rtrim(Name) From OpenXml (@iDoc,@XmlPath,2) 
							With (Name varchar(50)))
				End
			Update [log].[CarrierZones]
				Set Name=x.Name,Active=x.Active,OrdNum=x.OrdNum,
					DeliveryHour=x.DeliveryHour,
					ZonDefault=x.ZonDefault,PickupTime=x.PickupTime,
					Consolidado=x.Consolidado,Note=x.Note,
					InvTypeID=x.InvTypeID,CustomerID=x.CustomerID,
					DMon=x.DMon,DTue=x.DTue,DWed=x.DWed,
					DThu=x.DThu,DFri=x.DFri,DSat=x.DSat,
					CDay=x.CDay,CFri=x.CFri,CSat=x.CSat,
					DeliveryPayment=x.DeliveryPayment,
					LargeVolumes=x.LargeVolumes,
					HighValue=x.HighValue,Fragile=x.Fragile,
					DevOrders=x.DevOrders,Documents=x.Documents,
					UpdUser=@UserLog,UpdDate=getdate()
				From [log].[CarrierZones] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierZoneID int,Name varchar(50),Active bit,DeliveryHour int,
					ZonDefault bit,PickupTime char(5),Consolidado bit,
					Note varchar(250),InvTypeID int,CustomerID int,
					DMon bit,DTue bit,DWed bit,DThu bit,DFri bit,DSat bit,
					CDay bit,CFri bit,CSat bit,DeliveryPayment bit,
					LargeVolumes bit,HighValue bit,Fragile bit,
					DevOrders bit,Documents bit,OrdNum int) x
				Where a.CarrierZoneID=x.CarrierZoneID
			Insert Into [log].[CarrierZones]
				(CarrierID,Name,Active,OrdNum,DeliveryHour,
					ZonDefault,PickupTime,Consolidado,
					Note,InvTypeID,CustomerID,
					DMon,DTue,DWed,DThu,DFri,DSat,
					CDay,CFri,CSat,DeliveryPayment,LargeVolumes,
					HighValue,Fragile,DevOrders,Documents,UpdUser)
				Select @EntityID,x.Name,x.Active,x.OrdNum,x.DeliveryHour,
					x.ZonDefault,x.PickupTime,x.Consolidado,
					x.Note,x.InvTypeID,x.CustomerID,
					x.DMon,x.DTue,x.DWed,x.DThu,x.DFri,x.DSat,
					x.CDay,x.CFri,x.CSat,x.DeliveryPayment,x.LargeVolumes,
					x.HighValue,x.Fragile,x.DevOrders,x.Documents,@UserLog
				From OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierZoneID int,Name varchar(50),Active bit,DeliveryHour int,
					ZonDefault bit,PickupTime char(5),Consolidado bit,
					Note varchar(250),InvTypeID int,CustomerID int,
					DMon bit,DTue bit,DWed bit,DThu bit,DFri bit,DSat bit,
					CDay bit,CFri bit,CSat bit,DeliveryPayment bit,
					LargeVolumes bit,HighValue bit,Fragile bit,
					DevOrders bit,Documents bit,OrdNum int) x
				Left Outer Join [log].[CarrierZones] y On @EntityID=y.CarrierID
					and x.Name=y.Name
				Where y.CarrierZoneID Is Null and len(rtrim(x.Name))>0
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
	OBJECT_ID(N'[log].[uspGetCarriers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarriersDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriersDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarriersIng]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriersIng]
GO

Create Or Alter Procedure [log].[uspGetCarriers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,a.Name,a.Active,a.OwnCarrier,
			a.DirDispatch,a.DCarrierZoneID
			From [log].[Carriers] a
			Where a.Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [log].[uspGetCarriersDes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,a.Name,a.Active,a.OwnCarrier,
			a.DirDispatch,a.DCarrierZoneID
			From [log].[Carriers] a
			Where a.Enabled=1 and a.Incomes<>3
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [log].[uspGetCarriersIng]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,a.Name,a.Active,a.OwnCarrier,
			a.DirDispatch,a.DCarrierZoneID
			From [log].[Carriers] a
			Where a.Enabled=1 and a.Incomes<>1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspAddCrudCarriers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspAddCrudCarriers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudCarriers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudCarriers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspDelCrudCarriers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspDelCrudCarriers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspActCrudCarriers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspActCrudCarriers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudCarriers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudCarriers]
GO

Create Or Alter Procedure [log].[uspDelCrudCarriers] 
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
		Delete From [log].[Carriers]
			Where CarrierID In (Select CarrierID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierID int))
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

Create Or Alter Procedure [log].[uspActCrudCarriers] 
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
		Update [log].[Carriers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [log].[Carriers]
			Where CarrierID In (Select CarrierID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierID int))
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

Create Or Alter Procedure [log].[uspAddCrudCarriers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathCarrierZones varchar(100),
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
			Insert Into [log].[Carriers]
				(name,active,shortname,supplierid,dcarrierzoneid,addressstreet,
				addressnumber,addressfloor,cityid,postalcode,contact,
				schedule,phone,fax,email,note,pickuptimestop,
				pickuptime,pickuprequest,shipfileemail,shipfileesp,
				shipfiletxt,shipfilexls,shipfilepdf,shipfilezip,
				shiptxtheader,shiptxtschema,shiptxtfixed,shiptxtseparator,
				owncarrier,dirdispatch,incomes,CreUser)
				Select name,Active,shortname,supplierid,dcarrierzoneid,addressstreet,
					addressnumber,addressfloor,cityid,postalcode,Contact,
					schedule,phone,fax,email,note,pickuptimestop,
					pickuptime,pickuprequest,shipfileemail,shipfileesp,
					shipfiletxt,shipfilexls,shipfilepdf,shipfilezip,
					shiptxtheader,shiptxtschema,shiptxtfixed,shiptxtseparator,
					owncarrier,dirdispatch,incomes,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,ShortName varchar(20),
					SupplierID int,	DCarrierZoneID int,AddressStreet varchar(80),
					AddressFloor tinyint,AddressNumber varchar(10),
					CityID int,PostalCode char(8),Contact varchar(200),
					Schedule varchar(200),Phone varchar(200),
					Fax varchar(200),Email varchar(200),Note varchar(250),
					PickupTime char(5),PickupRequest bit,PickupTimeStop bit,
					ShipFileEmail varchar(250),ShipFileEsp bit,
					ShipFileTxt bit,ShipFileXls bit,ShipFilePdf bit,
					ShipFileZip bit,ShipTxtHeader bit,ShipTxtSchema bit,
					ShipTxtFixed bit,ShipTxtSeparator char(1),
					OwnCarrier bit,DirDispatch bit,Incomes tinyint)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [log].[uspUpdCrudCarrierZones] @XmlPathCarrierZones,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [log].[uspUpdCrudCarriers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathCarrierZones varchar(100),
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
			Update [log].[Carriers]
				Set name=x.name,Active=x.Active,shortname=x.shortname,
					owncarrier=x.owncarrier,supplierid=x.supplierid,
					dcarrierzoneid=x.dcarrierzoneid,addressstreet=x.addressstreet,
					addressnumber=x.addressnumber,pickuptimestop=x.pickuptimestop,
					addressfloor=x.addressfloor,cityid=x.cityid,
					postalcode=x.postalcode,contact=x.Contact,
					schedule=x.schedule,phone=x.phone,fax=x.fax,
					email=x.email,note=x.note,dirdispatch=x.dirdispatch,
					pickuptime=x.pickuptime,pickuprequest=x.pickuprequest,
					shipfileemail=x.shipfileemail,shipfileesp=x.shipfileesp,
					shipfiletxt=x.shipfiletxt,shipfilexls=x.shipfilexls,
					shipfilepdf=x.shipfilepdf,shipfilezip=x.shipfilezip,
					shiptxtheader=x.shiptxtheader,shiptxtschema=x.shiptxtschema,
					shiptxtfixed=x.shiptxtfixed,shiptxtseparator=x.shiptxtseparator,
					incomes=x.incomes,UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[Carriers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierID int,Name varchar(50),Active bit,ShortName varchar(20),
					SupplierID int,DCarrierZoneID int,AddressStreet varchar(80),
					AddressFloor tinyint,AddressNumber varchar(10),
					CityID int,PostalCode char(8),Contact varchar(200),
					Schedule varchar(200),Phone varchar(200),
					Fax varchar(200),Email varchar(200),Note varchar(250),
					OwnCarrier bit,DirDispatch bit,Incomes tinyint,
					PickupTime char(5),PickupRequest bit,PickupTimeStop bit,
					ShipFileEmail varchar(250),ShipFileEsp bit,
					ShipFileTxt bit,ShipFileXls bit,ShipFilePdf bit,
					ShipFileZip bit,ShipTxtHeader bit,ShipTxtSchema bit,
					ShipTxtFixed bit,ShipTxtSeparator char(1)) x
				Where a.CarrierID=x.CarrierID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select CarrierID 
				From OpenXml (@iDoc,@XmlPath,2) With (CarrierID int))	
			Exec sp_xml_removedocument @iDoc
			Exec [log].[uspUpdCrudCarrierZones] @XmlPathCarrierZones,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [log].[uspGetCrudCarriers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(700),@Sql varchar(1000)
		Set @Source='[log].[vCarriers]'
		Set @Columns='CarrierID,name,shortname,active,enabled,postalcode,
			dcarrierzoneid,supplierid,suppliername,addressstreet,addressnumber,addressfloor,phone,
			cityid,cityname,citypostalcode,provcode,provincename,
			fax,email,contact,schedule,pickuptime,pickuprequest,pickuptimestop,note,
			shipfileemail,shipfileesp,shipfiletxt,shipfilexls,shipfilepdf,
			shipfilezip,shiptxtheader,shiptxtschema,shiptxtfixed,shiptxtseparator,
			owncarrier,dirdispatch,incomes,upduser,upddate,creuser,credate' 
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
