IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudCarrierZones]
GO


Create Procedure [log].[uspGetCrudCarrierZones] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierZoneID,a.Name,a.Active,
			a.CarrierID,CarrierName=isnull(b.Name,''),
			b.OwnCarrier,b.DirDispatch,DCarrierID=isnull(b.DCarrierID,0),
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

Create Procedure [log].[uspUpdCrudCarrierZones]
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
			Delete From [log].[CarrierZones]
				Where CarrierID=@EntityID and rtrim(Name) Not In 
				(Select rtrim(Name) From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50)))
			Update [log].[CarrierZones]
				Set Active=x.Active,DeliveryHour=x.DeliveryHour,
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
					With (CarrierZoneID int,Active bit,DeliveryHour int,
						ZonDefault bit,PickupTime char(5),Consolidado bit,
						InvTypeID int,CustomerID int,
						DMon bit,DTue bit,DWed bit,DThu bit,DFri bit,DSat bit,
					CDay bit,CFri bit,CSat bit,DeliveryPayment bit,
					LargeVolumes bit,HighValue bit,Fragile bit,
					DevOrders bit,Documents bit) x
				Where a.CarrierZoneID=x.CarrierZoneID
			Insert Into [log].[CarrierZones]
				(CarrierID,Name,Active,ZonDefault,PickupTime,UpdUser)
				Select @EntityID,x.Name,x.Active,x.ZonDefault,x.PickupTime,@UserLog
				From OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierZoneID int,Name varchar(50),Active bit,
					ZonDefault bit,PickupTime char(5)) x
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
	OBJECT_ID(N'[log].[uspGetCarriersCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriersCity]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarriers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarriersDispatch]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriersDispatch]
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


Create Procedure [log].[uspGetCarriersCity] 
	(
		@CityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @CityID=0
			Select a.CarrierID,CarrierName=a.Name,OrdNum=0,a.Active,
				a.DeliveryHour,a.CDay,a.CFri,a.CSat,
				a.PickupTime,a.PickupRequest,a.DeliveryPayment,
				a.SignDispatchNotes,a.LargeVolumes,
				a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat
				From [log].[Carriers] a
				Where a.Enabled=1
		Else
			Select a.CarrierID,CarrierName=b.Name,a.OrdNum,
				Active=case when b.Active=0 then 0 else a.Active end,
				b.DeliveryHour,a.CDay,a.CFri,a.CSat,
				b.PickupTime,b.PickupRequest,b.DeliveryPayment,
				b.SignDispatchNotes,b.LargeVolumes,
				b.DMon,b.DTue,b.DWed,b.DThu,b.DFri,a.DSat
				From [log].[DestinationsLis] a
				Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
				Where a.CityID=@CityID
					and b.Enabled=1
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

Create Procedure [log].[uspGetCarriers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,a.Name,a.Active,a.OwnCarrier,
			a.DirDispatch,a.DCarrierID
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

Create Procedure [log].[uspGetCarriersDispatch]
(
	@Filter bit, @UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,a.Name,a.Active,a.OwnCarrier,a.DirDispatch,
			a.DCarrierID,DCarrierName=isnull(c.Name,''),
			Address=rtrim(a.AddressStreet)+
			case when a.AddressNumber='' then '' else ' Nº '+a.AddressNumber end+
			case when a.AddressFloor=0 then '' else ' Piso '+
			Right('00'+Convert(varchar(2),a.AddressFloor),2) end,
			a.CityID,a.PostalCode,
			CityName=isnull(b.Name,''),ProvCode=isnull(b.provcode,''),
			a.DeliveryPayment,a.LargeVolumes,a.SignDispatchNotes,a.PickupRequest
			From [log].[Carriers] a
			Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
			Left Outer Join [log].[Carriers] c On a.DCarrierID=c.CarrierID
			Where (@Filter=0 or a.CarrierID in (Select CarrierID From [log].[Packages]
				Where StdID=' ' Group By CarrierID))
				and a.Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [log].[uspAddCrudCarriers]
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
				(name,active,shortname,supplierid,dcarrierid,addressstreet,
				addressnumber,addressfloor,cityid,postalcode,contact,
				schedule,phone,fax,email,note,deliverypayment,
				pickuptime,pickuprequest,shipfileemail,shipfileesp,
				shipfiletxt,shipfilexls,shipfilepdf,shipfilezip,
				shiptxtheader,shiptxtschema,shiptxtfixed,shiptxtseparator,
				signdispatchnotes,largevolumes,panelgroupid,
				dmon,dtue,dwed,dthu,dfri,dsat,cday,cfri,csat,cbox,
				owncarrier,dirdispatch,deliveryhour,CreUser)
				Select name,Active,shortname,supplierid,dcarrierid,addressstreet,
					addressnumber,addressfloor,cityid,postalcode,Contact,
					schedule,phone,fax,email,note,deliverypayment,
					pickuptime,pickuprequest,shipfileemail,shipfileesp,
					shipfiletxt,shipfilexls,shipfilepdf,shipfilezip,
					shiptxtheader,shiptxtschema,shiptxtfixed,shiptxtseparator,
					signdispatchnotes,largevolumes,panelgroupid,
					dmon,dtue,dwed,dthu,dfri,dsat,cday,cfri,csat,cbox,
					owncarrier,dirdispatch,deliveryhour,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,ShortName varchar(20),
					SupplierID int,	DCarrierID int,AddressStreet varchar(80),
					AddressFloor tinyint,AddressNumber varchar(10),
					CityID int,PostalCode char(8),Contact varchar(200),
					Schedule varchar(200),Phone varchar(200),
					Fax varchar(200),Email varchar(200),Note varchar(250),
					DeliveryPayment bit,PickupTime char(5),PickupRequest bit,
					ShipFileEmail varchar(250),ShipFileEsp bit,
					ShipFileTxt bit,ShipFileXls bit,ShipFilePdf bit,
					ShipFileZip bit,ShipTxtHeader bit,ShipTxtSchema bit,
					ShipTxtFixed bit,ShipTxtSeparator char(1),
					DMon bit,DTue bit,DWed bit,DThu bit,DFri bit,DSat bit,
					CDay bit,CFri bit,CSat bit,CBox char(5),
					SignDispatchNotes bit,LargeVolumes bit,PanelGroupID tinyint,
					OwnCarrier bit,DirDispatch bit,DeliveryHour tinyint)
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

Create Procedure [log].[uspUpdCrudCarriers]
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
					dcarrierid=x.dcarrierid,addressstreet=x.addressstreet,
					addressnumber=x.addressnumber,
					addressfloor=x.addressfloor,cityid=x.cityid,
					postalcode=x.postalcode,contact=x.Contact,
					schedule=x.schedule,phone=x.phone,fax=x.fax,
					email=x.email,note=x.note,panelgroupid=x.panelgroupid,
					signdispatchnotes=x.signdispatchnotes,
					largevolumes=x.largevolumes,deliverypayment=x.deliverypayment,
					pickuptime=x.pickuptime,pickuprequest=x.pickuprequest,
					shipfileemail=x.shipfileemail,shipfileesp=x.shipfileesp,
					shipfiletxt=x.shipfiletxt,shipfilexls=x.shipfilexls,
					shipfilepdf=x.shipfilepdf,shipfilezip=x.shipfilezip,
					shiptxtheader=x.shiptxtheader,shiptxtschema=x.shiptxtschema,
					shiptxtfixed=x.shiptxtfixed,shiptxtseparator=x.shiptxtseparator,
					dmon=x.dmon,dtue=x.dtue,dwed=x.dwed,
					dthu=x.dthu,dfri=x.dfri,dsat=x.dsat,
					cday=x.cday,cfri=x.cfri,csat=x.csat,cbox=x.cbox,
					dirdispatch=x.dirdispatch,deliveryhour=x.deliveryhour,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[Carriers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierID int,Name varchar(50),Active bit,ShortName varchar(20),
					SupplierID int,DCarrierID int,AddressStreet varchar(80),
					AddressFloor tinyint,AddressNumber varchar(10),
					CityID int,PostalCode char(8),Contact varchar(200),
					Schedule varchar(200),Phone varchar(200),
					Fax varchar(200),Email varchar(200),Note varchar(250),
					DeliveryPayment bit,PickupTime char(5),PickupRequest bit,
					ShipFileEmail varchar(250),ShipFileEsp bit,
					ShipFileTxt bit,ShipFileXls bit,ShipFilePdf bit,
					ShipFileZip bit,ShipTxtHeader bit,ShipTxtSchema bit,
					ShipTxtFixed bit,ShipTxtSeparator char(1),
					DMon bit,DTue bit,DWed bit,DThu bit,DFri bit,DSat bit,
					CDay bit,CFri bit,CSat bit,CBox char(5),
					SignDispatchNotes bit,LargeVolumes bit,PanelGroupID tinyint,
					OwnCarrier bit,DirDispatch bit,DeliveryHour tinyint) x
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

Create Procedure [log].[uspDelCrudCarriers] 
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

Create Procedure [log].[uspActCrudCarriers] 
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

Create Procedure [log].[uspGetCrudCarriers] 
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
			dcarrierid,supplierid,addressstreet,addressnumber,addressfloor,phone,
			cityid,cityname,citypostalcode,provcode,provincename,
			fax,email,contact,schedule,deliveryhour,deliverypayment,
			pickuptime,pickuprequest,note,
			shipfileemail,shipfileesp,shipfiletxt,shipfilexls,shipfilepdf,
			shipfilezip,shiptxtheader,shiptxtschema,shiptxtfixed,shiptxtseparator,
			dmon,dtue,dwed,dthu,dfri,dsat,cday,cfri,csat,cbox,
			owncarrier,dirdispatch,deliveryhour,
			signdispatchnotes,largevolumes,panelgroupid,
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