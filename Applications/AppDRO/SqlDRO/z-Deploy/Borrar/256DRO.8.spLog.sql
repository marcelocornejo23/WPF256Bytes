IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetBoxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetBoxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspAddCrudBoxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspAddCrudBoxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudBoxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudBoxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspDelCrudBoxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspDelCrudBoxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspActCrudBoxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspActCrudBoxes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudBoxes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudBoxes]
GO

Create Procedure [log].[uspGetBoxes]
As
Begin
	Select BoxID,Name,Active
		From [log].[Boxes]
		Where Enabled=1
End	
GO

Create Procedure [log].[uspAddCrudBoxes]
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
			Insert Into [log].[Boxes]
				(Name,Active,BoxTypeID,Cold,SizeHeight,SizeLength,
					SizeWeight,SizeWidth,ProductID,CreUser)
				Select Name,Active,BoxTypeID,Cold,SizeHeight,SizeLength,
					SizeWeight,SizeWidth,ProductID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,BoxTypeID tinyint,
						Cold bit,SizeHeight int,SizeLength int,
						SizeWeight int,SizeWidth int,ProductID int)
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

Create Procedure [log].[uspUpdCrudBoxes]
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
			Update [log].[Boxes]
				Set Name=x.Name,Active=x.Active,BoxTypeID=x.BoxTypeID,
					Cold=x.Cold,SizeHeight=x.SizeHeight,
					SizeLength=x.SizeLength,SizeWeight=x.SizeWeight,
					SizeWidth=x.SizeWidth,ProductID=x.ProductID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[Boxes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BoxID int,Name varchar(50),Active bit,
						BoxTypeID tinyint,Cold bit,
						SizeHeight int,SizeLength int,
						SizeWeight int,SizeWidth int,ProductID int) x
				Where a.BoxID=x.BoxID	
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

Create Procedure [log].[uspDelCrudBoxes] 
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
		Delete From [log].[Boxes]
			Where BoxID In (Select BoxID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BoxID int))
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

Create Procedure [log].[uspActCrudBoxes] 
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
		Update [log].[Boxes]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [log].[Boxes]
			Where BoxID In (Select BoxID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BoxID int))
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


Create Procedure [log].[uspGetCrudBoxes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[log].[Boxes]'
		Set @Columns='BoxID,name,active,enabled,boxtypeid,cold,productid,
			sizeheight,sizelength,sizeweight,sizewidth,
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
	OBJECT_ID(N'[log].[uspGetBoxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetBoxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspAddCrudBoxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspAddCrudBoxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudBoxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudBoxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspDelCrudBoxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspDelCrudBoxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspActCrudBoxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspActCrudBoxTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudBoxTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudBoxTypes]
GO

Create Procedure [log].[uspGetBoxTypes]
As
Begin
	Select BoxTypeID,Name,Active
		From [log].[BoxTypes]
		Where Enabled=1
End	
GO

Create Procedure [log].[uspAddCrudBoxTypes]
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
			Insert Into [log].[BoxTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit)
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

Create Procedure [log].[uspUpdCrudBoxTypes]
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
			Update [log].[BoxTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[BoxTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BoxTypeID int,Name varchar(50),Active bit) x
				Where a.BoxTypeID=x.BoxTypeID	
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

Create Procedure [log].[uspDelCrudBoxTypes] 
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
		Delete From [log].[BoxTypes]
			Where BoxTypeID In (Select BoxTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BoxTypeID int))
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

Create Procedure [log].[uspActCrudBoxTypes] 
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
		Update [log].[BoxTypes]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [log].[BoxTypes]
			Where BoxTypeID In (Select BoxTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BoxTypeID int))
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


Create Procedure [log].[uspGetCrudBoxTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[log].[BoxTypes]'
		Set @Columns='BoxTypeID,name,active,enabled,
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
As
Begin
	Select a.CarrierID,a.Name,a.Active,a.OwnCarrier,
		a.DirDispatch,a.DCarrierID
		From [log].[Carriers] a
		Where a.Enabled=1
End	
GO

Create Procedure [log].[uspGetCarriersDispatch]
As
Begin
	Select a.CarrierID,a.Name,a.Active,a.OwnCarrier,a.DirDispatch,
		a.DCarrierID,DCarrierName=isnull(c.Name,''),
		Address=rtrim(a.AddressStreet)+
		case when a.AddressNumber='' then '' else ' Nº '+a.AddressNumber end+
		case when a.AddressFloor=0 then '' else ' Piso '+
		Right('00'+Convert(varchar(2),a.AddressFloor),2) end,
		a.CityID,a.PostalCode,
		CityName=isnull(b.Name,''),ProvinceID=isnull(b.provinceid,'')
		From [log].[Carriers] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Left Outer Join [log].[Carriers] c On a.DCarrierID=c.CarrierID
		Where a.CarrierID in (Select CarrierID From [log].[Packages]
			Where State=' ' Group By CarrierID)
			and a.Enabled=1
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
			Exec [log].[uspUpdCrudCarrierZoneCarr] @XmlPathCarrierZones,@XmlEntity,@EntityID,@UserLog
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
			Exec [log].[uspUpdCrudCarrierZoneCarr] @XmlPathCarrierZones,@XmlEntity,@EntityID,@UserLog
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
			cityid,cityname,citypostalcode,provinceid,provincename,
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarrierZone]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarrierZone]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspAddCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspAddCrudCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspDelCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspDelCrudCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspActCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspActCrudCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudCarrierZones]
GO

Create Procedure [log].[uspGetCarrierZones]
As
Begin
	Select CarrierZoneID,Name,Active,CarrierID
		From [log].[CarrierZones]
		Where Enabled=1
End	
GO

Create Procedure [log].[uspGetCarrierZone]
	(
		@CarrierID int,
		@ProvinceID char(2),@CityID int,
		@LogType char(1),@LogAgentID int
	)
As
Begin
	Declare @CarrierZoneID int=(Select a.CarrierZoneID
		From [log].[CarrierZonesDetail]  a
		Left Outer Join [log].[CarrierZones] b On a.CarrierZoneID=b.CarrierZoneID
		Where a.LogType=@LogType
			and a.LogAgentID=@LogAgentID
			and b.CarrierID=@CarrierID and b.Active=1 and b.Enabled=1)
	If @CarrierZoneID is null
		Begin
			Set @CarrierZoneID=(Select a.CarrierZoneID
				From [log].[CarrierZonesDetail]  a
				Left Outer Join [log].[CarrierZones] b On a.CarrierZoneID=b.CarrierZoneID
				Where a.CityID=@CityID and a.CityID<>0 and a.LogAgentID=0
					and b.CarrierID=@CarrierID and b.Active=1 and b.Enabled=1)
			If @CarrierZoneID is null
				Begin
					Set @CarrierZoneID=(Select a.CarrierZoneID
						From [log].[CarrierZonesDetail]  a
						Left Outer Join [log].[CarrierZones] b On a.CarrierZoneID=b.CarrierZoneID
						Where a.ProvinceID=@ProvinceID and a.ProvinceID<>'  ' and a.LogAgentID=0
							and b.CarrierID=@CarrierID and b.Active=1 and b.Enabled=1)
					If @CarrierZoneID is null
						Set @CarrierZoneID=(Select Top 1 CarrierZoneID
							From [log].[CarrierZones] 
							Where CarrierID=@CarrierID and ZonDefault=1)
				End
		End
	Select CarrierZoneID,Name
		From [log].[CarrierZones]
		Where CarrierZoneID=@CarrierZoneID and Enabled=1
End	
GO
Create Procedure [log].[uspAddCrudCarrierZones]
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
			Insert Into [log].[CarrierZones]
				(Name,Active,CarrierID,ZonDefault,PickupTime,CreUser)
				Select Name,Active,CarrierID,ZonDefault,PickupTime,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,CarrierID int,
						ZonDefault bit,PickupTime char(5))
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

Create Procedure [log].[uspUpdCrudCarrierZones]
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
			Update [log].[CarrierZones]
				Set Name=x.Name,Active=x.Active,CarrierID=x.CarrierID,
					ZonDefault=x.ZonDefault,PickupTime=x.PickupTime,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[CarrierZones] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierZoneID int,Name varchar(50),Active bit,
						CarrierID int,ZonDefault bit,PickupTime char(5)) x
				Where a.CarrierZoneID=x.CarrierZoneID	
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

Create Procedure [log].[uspDelCrudCarrierZones] 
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
		Delete From [log].[CarrierZones]
			Where CarrierZoneID In (Select CarrierZoneID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierZoneID int))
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

Create Procedure [log].[uspActCrudCarrierZones] 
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
		Update [log].[CarrierZones] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [log].[CarrierZones]
			Where CarrierZoneID In (Select CarrierZoneID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierZoneID int))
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


Create Procedure [log].[uspGetCrudCarrierZones] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[log].[CarrierZones]'
		Set @Columns='CarrierZoneID,name,active,enabled,carrierid,
			zondefault,pickuptime,upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[log].[uspUpdCrudCarrierZoneCarr]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudCarrierZoneCarr]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudCarrierZoneCarr]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudCarrierZoneCarr]
GO

Create Procedure [log].[uspGetCrudCarrierZoneCarr] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierZoneID,a.Name,a.CarrierID,a.ZonDefault,
			a.Active,a.PickupTime,CarrierName=isnull(b.Name,'')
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

Create Procedure [log].[uspUpdCrudCarrierZoneCarr]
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
			Update [log].[CarrierZones]
				Set Active=x.Active,ZonDefault=x.ZonDefault,PickupTime=x.PickupTime
				From [log].[CarrierZones] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierZoneID int,Active bit,ZonDefault bit,PickupTime char(5)) x
				Where a.CarrierID=@EntityID and a.CarrierZoneID=x.CarrierZoneID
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
	OBJECT_ID(N'[log].[uspGetDeliveryPerson]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetDeliveryPerson]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspAddCrudDeliveryPerson]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspAddCrudDeliveryPerson]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudDeliveryPerson]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudDeliveryPerson]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspDelCrudDeliveryPerson]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspDelCrudDeliveryPerson]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspActCrudDeliveryPerson]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspActCrudDeliveryPerson]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudDeliveryPerson]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudDeliveryPerson]
GO


Create Procedure [log].[uspGetDeliveryPerson]
As
Begin
	Select DPersonID,Name,Active
		From [log].[DeliveryPerson]
		Where Enabled=1
End	
GO

Create Procedure [log].[uspAddCrudDeliveryPerson]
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
			Insert Into [log].[DeliveryPerson]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit)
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

Create Procedure [log].[uspUpdCrudDeliveryPerson]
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
			Update [log].[DeliveryPerson]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[DeliveryPerson] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DPersonID int,Name varchar(50),Active bit) x
				Where a.DPersonID=x.DPersonID	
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

Create Procedure [log].[uspDelCrudDeliveryPerson] 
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
		Delete From [log].[DeliveryPerson]
			Where DPersonID In (Select DPersonID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DPersonID int))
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

Create Procedure [log].[uspActCrudDeliveryPerson] 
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
		Update [log].[DeliveryPerson] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [log].[DeliveryPerson]
			Where DPersonID In (Select DPersonID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DPersonID int))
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

Create Procedure [log].[uspGetCrudDeliveryPerson] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[log].[DeliveryPerson]'
		Set @Columns='DPersonID,name,active,enabled,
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
	OBJECT_ID(N'[log].[uspGetPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspAddCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspAddCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspDelCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspDelCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspActCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspActCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudPanelGroups]
GO

Create Procedure [log].[uspGetPanelGroups]
As
Begin
	Select PanelGroupID,Name,Active
		From [log].[PanelGroups]
		Where Enabled=1
End	
GO

Create Procedure [log].[uspAddCrudPanelGroups]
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
			Insert Into [log].[PanelGroups]
				(Name,Active,OrdNum,CreUser)
				Select Name,Active,OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,OrdNum tinyint)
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

Create Procedure [log].[uspUpdCrudPanelGroups]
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
			Update [log].[PanelGroups]
				Set Name=x.Name,Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[PanelGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PanelGroupID int,Name varchar(50),
						Active bit,OrdNum tinyint) x
				Where a.PanelGroupID=x.PanelGroupID	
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

Create Procedure [log].[uspDelCrudPanelGroups] 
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
		Delete From [log].[PanelGroups]
			Where PanelGroupID In (Select PanelGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PanelGroupID int))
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

Create Procedure [log].[uspActCrudPanelGroups] 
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
		Update [log].[PanelGroups] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [log].[PanelGroups]
			Where PanelGroupID In (Select PanelGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PanelGroupID int))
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


Create Procedure [log].[uspGetCrudPanelGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[log].[PanelGroups]'
		Set @Columns='PanelGroupID,name,active,enabled,ordnum,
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
	OBJECT_ID(N'[log].[uspGetSchedules]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetSchedules]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspAddCrudSchedules]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspAddCrudSchedules]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudSchedules]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudSchedules]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspDelCrudSchedules]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspDelCrudSchedules]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspActCrudSchedules]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspActCrudSchedules]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudSchedules]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudSchedules]
GO

Create Procedure [log].[uspGetSchedules]
As
Begin
	Select ScheduleID,Name,Active
		From [log].[Schedules]
		Where Enabled=1
End	
GO

Create Procedure [log].[uspAddCrudSchedules]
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
			Insert Into [log].[Schedules]
				(Name,Active,DMon,DTue,DWed,DThu,DFri,DSat,HourIni,HourEnd,CreUser)
				Select Name,Active,DMon,DTue,DWed,DThu,DFri,DSat,HourIni,HourEnd,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,DMon bit,DTue bit,DWed bit,
						DThu bit,DFri bit,DSat bit,HourIni char(5),HourEnd char(5))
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

Create Procedure [log].[uspUpdCrudSchedules]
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
			Update [log].[Schedules]
				Set Name=x.Name,Active=x.Active,DMon=x.DMon,DTue=x.DTue,
					DWed=x.DWed,DThu=x.DThu,DFri=x.DFri,DSat=x.DSat,
					HourIni=x.HourIni,HourEnd=x.HourEnd,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[Schedules] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ScheduleID int,Name varchar(50),Active bit,DMon bit,
						DTue bit,DWed bit,DThu bit,DFri bit,DSat bit,
						HourIni char(5),HourEnd char(5)) x
				Where a.ScheduleID=x.ScheduleID	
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

Create Procedure [log].[uspDelCrudSchedules] 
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
		Delete From [log].[Schedules]
			Where ScheduleID In (Select ScheduleID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ScheduleID int))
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

Create Procedure [log].[uspActCrudSchedules] 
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
		Update [log].[Schedules] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [log].[Schedules]
			Where ScheduleID In (Select ScheduleID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ScheduleID int))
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


Create Procedure [log].[uspGetCrudSchedules] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[log].[Schedules]'
		Set @Columns='ScheduleID,name,active,enabled,
			DMon,DTue,DWed,DThu,DFri,DSat,HourIni,HourEnd,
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
	OBJECT_ID(N'[log].[uspGetServiceTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetServiceTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspAddCrudServiceTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspAddCrudServiceTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudServiceTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudServiceTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspDelCrudServiceTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspDelCrudServiceTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudServiceTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudServiceTypes]
GO

Create Procedure [log].[uspGetServiceTypes]
As
Begin
	Select ServiceTypeID,Name
		From [log].[ServiceTypes]
End	
GO

Create Procedure [log].[uspAddCrudServiceTypes]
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
			Insert Into [log].[ServiceTypes]
				(Name,ServiceCode,ShipTypeID,ColdType,Urgent,CreUser)
				Select Name,ServiceCode,ShipTypeID,ColdType,Urgent,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,ServiceCode varchar(10),
						ShipTypeID tinyint,ColdType tinyint,Urgent bit)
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

Create Procedure [log].[uspUpdCrudServiceTypes]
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
			Update [log].[ServiceTypes]
				Set Name=x.Name,ServiceCode=x.ServiceCode,
					ShipTypeID=x.ShipTypeID,ColdType=x.ColdType,
					Urgent=x.Urgent,UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[ServiceTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ServiceTypeID int,Name varchar(50),
						ServiceCode varchar(10),ShipTypeID tinyint,
						ColdType tinyint,Urgent bit) x
				Where a.ServiceTypeID=x.ServiceTypeID	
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

Create Procedure [log].[uspDelCrudServiceTypes] 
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
		Delete From [log].[ServiceTypes]
			Where ServiceTypeID In (Select ServiceTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ServiceTypeID int))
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

Create Procedure [log].[uspGetCrudServiceTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[log].[ServiceTypes]'
		Set @Columns='ServiceTypeID,name,servicecode,shiptypeid,
			coldtype,urgent,upduser,upddate,creuser,credate' 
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
	OBJECT_ID(N'[log].[uspRepPreShipments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspRepPreShipments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspRepShipments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspRepShipments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdReEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdReEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdShipments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdShipments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdPreDispatchs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdPreDispatchs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetPenDispatchs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetPenDispatchs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetPackageBox]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetPackageBox]
GO

Create Procedure [log].[uspGetPackageBox]
(
	@PackID int,@BoxNum int
)
As
Begin
	Select b.ShipTypeID,b.PackID,b.Boxes,BoxDes=1,a.ShipID,
		b.ColdType,b.EntityName,b.LogAgentName,
		ProvinceID=isnull(c.ProvinceID,''),CityName=isnull(c.Name,''),
		b.Priority,b.DeliveryPayment,b.NotDispatch,b.LargeVolume,b.ReEntry
		From [log].[PackagesBoxes] a
		Left Outer Join [log].[Packages] b On a.PackID=b.PackID
		Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
		Where a.PackID=@PackID and a.BoxNum=@BoxNum
End	
GO

Create Procedure [log].[uspGetPenDispatchs]
(
	@CarrierID int,@CarrierZoneID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.ShipTypeID,a.PackID,a.UpdDate,a.Boxes,
			PackCode=convert(char(1),a.ShipTypeID)+
				Right('000000000'+Convert(varchar(9),a.PackID),9),
			a.CarrierID,CarrierName=isnull(f.Name,''),
			BoxDes=sum(case when b.ShipID=0 then 0 else 1 end),
			a.ColdType,a.EntityName,a.LogAgentName,
			ProvinceID=isnull(c.ProvinceID,''),CityName=isnull(c.Name,''),
			a.Priority,a.DeliveryPayment,a.NotDispatch,a.LargeVolume,a.ReEntry,
			RouteOrd=isnull(d.RouteOrd,0),
			CarrierZoneID=case when d.CarrierZoneID is not null then d.CarrierZoneID 
					when e.CarrierZoneID is not null then e.CarrierZoneID else 0 end,
			CarrierZoneName=isnull(g.Name,''),
			LogType=case when a.ShipTypeID=1 or a.ShipTypeID=4 then 'C'
				when a.ShipTypeID=2 or a.ShipTypeID=3 then 'P'
				when a.ShipTypeID=9 then 'T' else ' ' end,a.LogAgentID
			From [log].[Packages] a
			Left Outer Join [log].[PackagesBoxes] b On a.PackID=b.PackID
			Left Outer Join [gen].[Cities] c On a.CityID=c.CityID
			Left Outer Join [log].[vCarrierZonesDetail] d On a.CarrierID=d.CarrierID
				and ((case when a.ShipTypeID=1 or a.ShipTypeID=4 then 'C'
						when a.ShipTypeID=2 or a.ShipTypeID=3 then 'P'
						when a.ShipTypeID=9 then 'T' else ' ' end=d.LogType
					and a.LogAgentID=d.LogAgentID 
					and a.CityID=d.CityID and c.ProvinceID=d.ProvinceID) or 
					(a.CityID=d.CityID and d.CityID<>0 and d.LogAgentID=0) or
					(c.ProvinceID=d.ProvinceID and d.ProvinceID<>' ' 
						and d.CityID=0 and d.LogAgentID=0))
			Left Outer Join [log].[CarrierZones] e On a.CarrierID=e.CarrierID
				and e.ZonDefault=1 
			Left Outer Join [log].[Carriers] f On a.CarrierID=f.CarrierID
			Left Outer Join [log].[CarrierZones] g On g.CarrierZoneID=
				case when d.CarrierZoneID is not null then d.CarrierZoneID 
					when e.CarrierZoneID is not null then e.CarrierZoneID else 0 end
			Where @CarrierID=0 OR (a.CarrierID=@CarrierID 
				and case when d.CarrierZoneID is not null then d.CarrierZoneID 
					when e.CarrierZoneID is not null then e.CarrierZoneID else 0 end=@CarrierZoneID
				and (a.State=' ' or a.State='P'))
			Group By a.ShipTypeID,a.PackID,a.UpdDate,a.Boxes,a.CarrierID,
				a.ColdType,a.EntityName,a.LogAgentName,a.LogAgentID,
				c.ProvinceID,c.Name,a.Priority,a.DeliveryPayment,
				a.NotDispatch,a.LargeVolume,a.ReEntry,
				d.RouteOrd,d.CarrierZoneID,e.CarrierZoneID,
				f.Name,g.Name
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [log].[uspUpdPreDispatchs]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPackagesBoxCod varchar(100),@XmlPathPackagesReEnt varchar(100),
		@XmlPathPackagesDetail varchar(100),@XmlPathPackagesBoxes varchar(100),
		@UserLog varchar(20),@RetVal Varchar(20) output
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

			Insert Into [log].[Packages]
				(CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityName,
					LogAgentID,LogAgentName,Address,CityID,PostalCode,AddressNote,
					Priority,DeliveryPayment,NotDispatch,ColdType,LargeVolume,
					Note,UpdUser)
				Select DCarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityName,
					LogAgentID,LogAgentName,Address,CityID,PostalCode,AddressNote,
					Priority,DeliveryPayment,NotDispatch,ColdType,LargeVolume,
					Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DCarrierID int,ServiceTypeID int,
						ShipTypeID int,Boxes int,EntityName varchar(60),
						LogAgentID int,LogAgentName varchar(60),Address varchar(100),
						CityID int,PostalCode varchar(8),AddressNote varchar(200),
						Priority int,DeliveryPayment bit,NotDispatch bit,
						ColdType int,LargeVolume bit,Note varchar(250))
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(20),@EntityID)

			Insert Into [log].[PreShipments]
				(PackID,DCarrierID,CarrierID,CarrierZoneID,UpdUser)
				Select @EntityID,DCarrierID,CarrierID,CarrierZoneID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DCarrierID int,CarrierID int,CarrierZoneID int,DPersonID int)

			Insert Into [log].[PreDispatchsBoxes]
				(PackID,PackCode)
				Select @EntityID,x.PackCode
					From OpenXml (@iDoc,@XmlPathPackagesBoxCod,2) 
					With (PackCode varchar(13)) x
					Where x.PackCode is not null

			Insert Into [log].[PreDispatchsReEnt]
				(PackID,PackCode,Note)
				Select @EntityID,x.PackCode,x.Note
					From OpenXml (@iDoc,@XmlPathPackagesReEnt,2) 
					With (PackCode varchar(13),Note varchar(250)) x
					Where x.PackCode is not null
					Group By x.PackCode,x.Note

			Insert Into [log].[PackagesDetail]
				(PackID,SendID)
				Select @EntityID,PackID
					From OpenXml (@iDoc,@XmlPathPackagesDetail,2) 
					With (PackID int)
					Where PackID In (Select SendID
						From [log].[PreDispatchsBoxes] 
						Where PackID=@EntityID 
						Group By SendID)

			--Insert Into [log].[PackagesBoxes]
			--	(PackID,BoxNum,BoxID,Weight)
			--	Select @EntityID,BoxNum,BoxID,Weight
			--		From OpenXml (@iDoc,@XmlPathPackagesBoxes,2) 
			--		With (BoxNum int,BoxID int,Weight int)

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

Create Procedure [log].[uspUpdShipments]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPackagesBoxCod varchar(100),@XmlPathPackagesReEnt varchar(100),
		@UserLog varchar(20),@RetVal Varchar(20) output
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
			Insert Into [log].[Shipments]
				(CarrierID,CarrierZoneID,DPersonID,UpdUser)
				Select CarrierID,CarrierZoneID,DPersonID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierID int,CarrierZoneID int,DPersonID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(20),@EntityID)

			Insert Into [log].[ShipmentsBoxes]
				(ShipID,PackCode)
				Select @EntityID,x.PackCode
					From OpenXml (@iDoc,@XmlPathPackagesBoxCod,2) 
					With (PackCode varchar(13)) x
					Where x.PackCode is not null

			Insert Into [log].[ShipmentsReEnt]
				(ShipID,PackCode,Note)
				Select @EntityID,x.PackCode,x.Note
					From OpenXml (@iDoc,@XmlPathPackagesReEnt,2) 
					With (PackCode varchar(13),Note varchar(250)) x
						Where x.PackCode is not null
					Group By x.PackCode,x.Note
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

Create Procedure [log].[uspUpdReEntries]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPackagesBoxCod varchar(100),@XmlPathPackagesReEnt varchar(100),
		@UserLog varchar(20),@RetVal Varchar(20) output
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
			Insert Into [log].[ReEntries]
				(UpdUser) Select @UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(20),@EntityID)

			Insert Into [log].[ReEntriesBoxes]
				(REntID,PackCode,ShipID,ShipDate)
				Select @EntityID,x.PackCode,x.ShipID,y.UpdDate
					From OpenXml (@iDoc,@XmlPathPackagesBoxCod,2) 
					With (PackCode varchar(13),ShipID int) x
					Left Outer Join [log].[Shipments] y On x.ShipID=y.ShipID
					Where x.PackCode is not null

			Insert Into [log].[ReEntriesReEnt]
				(REntID,PackCode,Note)
				Select @EntityID,x.PackCode,x.Note
					From OpenXml (@iDoc,@XmlPathPackagesReEnt,2) 
					With (PackCode varchar(13),Note varchar(250)) x
					Where x.PackCode is not null
					Group By x.PackCode,x.Note	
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

Create Procedure [log].[uspRepPreShipments]
(
	@ShipID int,
	@CarrierID int,@CarrierZoneID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.*,b.Docs
		From [log].[vPreShipments] a
		Cross Apply [log].[ufnGetShipDocs](a.ShipTypeID,a.PackID) b
		Where a.ShipID=@ShipID or 
			(@ShipID=0 
				and (a.CarrierID=@CarrierID or @CarrierID=0)
				and (a.CarrierZoneID=@CarrierZoneID or @CarrierZoneID=0)
				and a.UpdDate>=@DateIni 
				and a.UpdDate<dateadd(dd,1,@DateEnd))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [log].[uspRepShipments]
(
	@ShipID int,
	@CarrierID int,@CarrierZoneID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.*,b.Docs
		From [log].[vShipments] a
		Cross Apply [log].[ufnGetShipDocs](a.ShipTypeID,a.PackID) b
		Where a.ShipID=@ShipID or 
			(@ShipID=0 
				and (a.CarrierID=@CarrierID or @CarrierID=0)
				and (a.CarrierZoneID=@CarrierZoneID or @CarrierZoneID=0)
				and a.UpdDate>=@DateIni 
				and a.UpdDate<dateadd(dd,1,@DateEnd))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetShipmentsFilesSum]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetShipmentsFilesSum]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetShipmentsFilesDet]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetShipmentsFilesDet]
IF EXISTS(SELECT 1 from sys.views where name='vShipmentsFilesDet' and type='v')
	DROP VIEW [log].[vShipmentsFilesDet]
IF EXISTS(SELECT 1 from sys.views where name='vShipmentsFilesSum' and type='v')
	DROP VIEW [log].[vShipmentsFilesSum]
GO

Create View [log].[vShipmentsFilesSum]
As
Select DispatchID=ltrim(str(c.CarrierID))+'-'+ltrim(str(a.ShipID)),
	a.ShipID,a.UpdDate,c.CarrierID,c.CarrierName,a.FilDate
	From [log].[Shipments] a
	Left Outer Join [log].[ShipmentsBoxes] b On a.ShipID=b.ShipID
	Left Outer Join [log].[vPackages] c On b.PackID=c.PackID
	Where b.ShipTypeID<>9
	Group By a.ShipID,a.UpdDate,a.FilDate,
		c.CarrierID,c.CarrierName
Union
Select DispatchID=ltrim(str(e.CarrierID))+'-'+ltrim(str(a.ShipID)),
	a.ShipID,a.UpdDate,e.CarrierID,e.CarrierName,f.FilDate
	From [log].[Shipments] a
	Left Outer Join [log].[ShipmentsBoxes] b On a.ShipID=b.ShipID
	Left Outer Join [log].[Packages] c On b.PackID=c.PackID
	Left Outer Join [log].[PreDispatchsBoxes] d On c.PackID=d.PackID
	Left Outer Join [log].[vPackages] e On d.SendID=e.PackID
	Left Outer Join [log].[PreShipments] f On c.PackID=f.PackID
	Where b.ShipTypeID=9
	Group By a.ShipID,a.UpdDate,f.FilDate,
		e.CarrierID,e.CarrierName
GO

Create Procedure [log].[uspGetShipmentsFilesSum]
(
	@DateIni char(8),@DateEnd char(8)
)
As
Begin
	Select a.DispatchID,a.ShipID,a.UpdDate,a.CarrierID,a.CarrierName,
		Process=case when a.FilDate is null then 1 else 0 end,
		b.ShipFileTxt,b.ShipFileXls,b.ShipFilePdf,b.ShipFileEsp,
		b.ShipFileEmail,b.ShipFileZip,b.ShipTxtHeader,
		b.ShipTxtSchema,b.ShipTxtFixed,b.ShipTxtSeparator
		From [log].[vShipmentsFilesSum] a
		Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
		Where a.UpdDate>=@DateIni and a.UpdDate<dateadd(dd,1,@DateEnd)
			and (b.ShipFileTxt=1 Or b.ShipFileXls=1 or b.ShipFilePdf=1)
End	
GO

Create View [log].[vShipmentsFilesDet]
As
Select DispatchID=ltrim(str(c.CarrierID))+'-'+ltrim(str(a.ShipID)),
	a.ShipID,ShipDate=a.UpdDate,
	c.CarrierID,c.CarrierName,CarrierZoneName=isnull(d.Name,''),
	c.ShipTypeID,c.PackID,c.UpdDate,
	c.LogAgentID,c.LogAgentName,c.EntityName,
	c.ProvinceID,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
	c.ColdType,c.Priority,c.DeliveryPayment,c.LargeVolume,
	c.NotDispatch,c.ServiceCode,c.ServiceTypeName,
	c.ReEntry,Boxes=count(b.PackCode)
	From [log].[Shipments] a
	Left Outer Join [log].[ShipmentsBoxes] b On a.ShipID=b.ShipID
	Left Outer Join [log].[vPackages] c On b.PackID=c.PackID
	Left Outer Join [log].[CarrierZones] d On a.CarrierZoneID=d.CarrierZoneID
	Where b.ShipTypeID<>9
	Group By a.ShipID,a.UpdDate,c.ShipTypeID,c.PackID,c.UpdDate,
		c.CarrierID,c.CarrierName,d.Name,c.ReEntry,
		c.LogAgentID,c.LogAgentName,c.EntityName,
		c.ProvinceID,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
		c.ColdType,c.Priority,c.DeliveryPayment,c.LargeVolume,
		c.NotDispatch,c.ServiceCode,c.ServiceTypeName
Union
Select DispatchID=ltrim(str(e.CarrierID))+'-'+ltrim(str(a.ShipID)),
	a.ShipID,ShipDate=a.UpdDate,
	e.CarrierID,e.CarrierName,CarrierZoneName=isnull(g.Name,''),
	e.ShipTypeID,e.PackID,e.UpdDate,
	e.LogAgentID,e.LogAgentName,e.EntityName,
	e.ProvinceID,e.ProvinceName,e.CityName,e.PostalCode,e.Address,
	e.ColdType,e.Priority,e.DeliveryPayment,e.LargeVolume,
	e.NotDispatch,e.ServiceCode,e.ServiceTypeName,
	c.ReEntry,Boxes=count(d.PackCode)
	From [log].[Shipments] a
	Left Outer Join [log].[ShipmentsBoxes] b On a.ShipID=b.ShipID
	Left Outer Join [log].[Packages] c On b.PackID=c.PackID
	Left Outer Join [log].[PreDispatchsBoxes] d On c.PackID=d.PackID
	Left Outer Join [log].[vPackages] e On d.SendID=e.PackID
	Left Outer Join [log].[PreShipments] f On e.PackID=f.PackID
	Left Outer Join [log].[CarrierZones] g On f.CarrierZoneID=g.CarrierZoneID
	Where b.ShipTypeID=9
	Group By a.ShipID,a.UpdDate,e.ShipTypeID,e.PackID,e.UpdDate,
		e.CarrierID,e.CarrierName,g.Name,c.ReEntry,
		e.LogAgentID,e.LogAgentName,e.EntityName,
		e.ProvinceID,e.ProvinceName,e.CityName,e.PostalCode,e.Address,
		e.ColdType,e.Priority,e.DeliveryPayment,e.LargeVolume,
		e.NotDispatch,e.ServiceCode,e.ServiceTypeName
GO


Create Procedure [log].[uspGetShipmentsFilesDet]
(
	@DispatchList varchar(max)
)
As
Begin

	Select a.*,Comprobantes=b.Docs
		From [log].[vShipmentsFilesDet] a
		Cross Apply [log].[ufnGetShipDocs](ShipTypeID,PackID) b
		Left Outer Join dbo.ufnSplitList(@DispatchList) z ON a.DispatchID = z.Value
		Where z.Value is not null
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetShipTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetShipTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspAddCrudShipTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspAddCrudShipTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudShipTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudShipTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspDelCrudShipTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspDelCrudShipTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspActCrudShipTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspActCrudShipTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudShipTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudShipTypes]
GO

Create Procedure [log].[uspGetShipTypes]
As
Begin
	Select ShipTypeID,Name
		From [log].[ShipTypes]
End	
GO

Create Procedure [log].[uspAddCrudShipTypes]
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
			Insert Into [log].[ShipTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50))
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

Create Procedure [log].[uspUpdCrudShipTypes]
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
			Update [log].[ShipTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[ShipTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ShipTypeID int,Name varchar(50)) x
				Where a.ShipTypeID=x.ShipTypeID	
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

Create Procedure [log].[uspDelCrudShipTypes] 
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
		Delete From [log].[ShipTypes]
			Where ShipTypeID In (Select ShipTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ShipTypeID int))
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

Create Procedure [log].[uspGetCrudShipTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[log].[ShipTypes]'
		Set @Columns='ShipTypeID,name,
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


