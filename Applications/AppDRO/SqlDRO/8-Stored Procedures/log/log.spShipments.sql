IF EXISTS(SELECT 1 from sys.views where name='vCarrierCoverage' and type='v')
	DROP VIEW [log].[vCarrierCoverage]
GO
Create Or Alter View [log].[vCarrierCoverage]
As
	Select a.CarrierID,a.CarrierZoneID,CarrierZoneName=a.Name,
		Active=case when c.Active is not null then c.Active 
			when d.Active=0 then 0 else a.Active end,
		d.Enabled,a.ZonDefault,a.PickupTime,
		EntityType=isnull(b.EntityType,''),
		EntityID=isnull(b.EntityID,0),
		OrdNum=isnull(c.OrdNum,0)
		From [log].[CarrierZones] a
		Left Outer Join [log].[CarrierCoverage] b On a.CarrierZoneID=b.CarrierZoneID
		Left Outer Join [log].[CarrierDelivery] c On a.CarrierID=c.CarrierID
			and b.EntityType=c.EntityType and b.EntityID=c.EntityID
		Left Outer Join [log].[Carriers] d On a.CarrierID=d.CarrierID
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspRepReEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspRepReEntries]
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
	OBJECT_ID(N'[log].[uspGetPenDispatchs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetPenDispatchs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetPackageBox]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetPackageBox]
GO

Create Or Alter Procedure [log].[uspGetPackageBox]
(
	@PackID int,@BoxNum int
)
As
Begin
	Select b.ShipTypeID,b.PackID,b.Boxes,BoxDes=1,a.ShipID,
		b.ColdType,b.EntityName,b.LogAgentName,
		ProvCode=isnull(c.ProvCode,''),CityName=isnull(c.Name,''),
		b.Priority,b.DeliveryPayment,b.NotDispatch,b.LargeVolumes,b.ReEntry
		From [log].[PackagesBoxes] a
		Left Outer Join [log].[Packages] b On a.PackID=b.PackID
		Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
		Where a.PackID=@PackID and a.BoxNum=@BoxNum
End	
GO

Create Or Alter Procedure [log].[uspGetPenDispatchs]
(
	@CarrierID int,@CarrierZoneID int,
	@ReEntries bit,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.ShipTypeID,a.PackID,a.UpdDate,a.Boxes,
			PackCode=convert(char(1),a.ShipTypeID)+
				Right('000000000'+Convert(varchar(9),a.PackID),9),
			a.CarrierID,CarrierName=isnull(f.Name,''),
			BoxDes=sum(case when b.ShipID=0 then 0 else 1 end),
			a.ColdType,a.EntityName,
			LogAgentName=case when a.LogAgentName='' then a.EntityName else a.LogAgentName end,
			ProvCode=isnull(c.ProvCode,''),CityName=isnull(c.Name,''),
			a.Priority,a.DeliveryPayment,a.NotDispatch,a.LargeVolumes,a.ReEntry,
			RouteOrd=isnull(d.OrdNum,0),
			CarrierZoneID=case when d.CarrierZoneID is not null then d.CarrierZoneID 
					when e.CarrierZoneID is not null then e.CarrierZoneID else 0 end,
			CarrierZoneName=isnull(g.Name,''),
			LogType=case when a.ShipTypeID=1 or a.ShipTypeID=4 then 'C'
				when a.ShipTypeID=2 or a.ShipTypeID=3 then 'P'
				when a.ShipTypeID=9 then 'T' else ' ' end,a.LogAgentID
			From [log].[Packages] a
			Left Outer Join [log].[PackagesBoxes] b On a.PackID=b.PackID
			Left Outer Join [gen].[Cities] c On a.CityID=c.CityID
			Left Outer Join [log].[vCarrierCoverage] d On a.CarrierID=d.CarrierID
				and ((case when a.ShipTypeID=1 or a.ShipTypeID=4 then 'A'
						when a.ShipTypeID=2 or a.ShipTypeID=3 then 'X'
						when a.ShipTypeID=9 then 'X' else ' ' end=d.EntityType
					and a.LogAgentID=d.EntityID) or
					(a.CityID=d.EntityID and d.EntityType='C') or
					(c.ProvinceID=d.EntityID and d.EntityType='P'))
			Left Outer Join [log].[CarrierZones] e On a.CarrierID=e.CarrierID
				and e.ZonDefault=1 
			Left Outer Join [log].[Carriers] f On a.CarrierID=f.CarrierID
			Left Outer Join [log].[CarrierZones] g On g.CarrierZoneID=
				case when d.CarrierZoneID is not null then d.CarrierZoneID 
					when e.CarrierZoneID is not null then e.CarrierZoneID else 0 end
			Where @CarrierID=0 OR (a.CarrierID=@CarrierID 
				and (@CarrierZoneID=0 or case when d.CarrierZoneID is not null then d.CarrierZoneID 
					when e.CarrierZoneID is not null then e.CarrierZoneID else 0 end=@CarrierZoneID)
				and (a.StdID=' ' or a.StdID='P'))
				and (@ReEntries=0 or a.ReEntry>0)
			Group By a.ShipTypeID,a.PackID,a.UpdDate,a.Boxes,a.CarrierID,
				a.ColdType,a.EntityName,a.LogAgentName,a.LogAgentID,
				c.ProvCode,c.Name,a.Priority,a.DeliveryPayment,
				a.NotDispatch,a.LargeVolumes,a.ReEntry,
				d.OrdNum,d.CarrierZoneID,e.CarrierZoneID,
				f.Name,g.Name
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create Or Alter Procedure [log].[uspUpdShipments]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),@XmlPathPackage varchar(100),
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
			Declare @PackID int=0
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			If (Select Boxes From OpenXml (@iDoc,@XmlPath,2) With (Boxes int))>0
				Begin
					Insert Into [log].[Packages]
						(CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityName,
							LogAgentID,LogAgentName,Address,CityID,PostalCode,AddressNote,
							Priority,DeliveryPayment,NotDispatch,ColdType,LargeVolumes,
							Note,UpdUser)
						Select CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityName,
							LogAgentID,LogAgentName,Address,CityID,PostalCode,isnull(AddressNote,''),
							Priority,DeliveryPayment,NotDispatch,ColdType,LargeVolumes,
							isnull(Note,''),@UserLog
							From OpenXml (@iDoc,@XmlPathPackage,2) 
							With (CarrierID int,ServiceTypeID int,
								ShipTypeID int,Boxes int,EntityName varchar(60),
								LogAgentID int,LogAgentName varchar(60),Address varchar(100),
								CityID int,PostalCode varchar(8),AddressNote varchar(200),
								Priority int,DeliveryPayment bit,NotDispatch bit,
								ColdType int,LargeVolumes bit,Note varchar(250))
					Set @PackID=(Select Scope_Identity())
				End

			Insert Into [log].[Shipments]
				(CarrierID,CarrierZoneID,DPersonID,DCarrierZoneID,PackID,UpdUser)
				Select CarrierID,CarrierZoneID,DPersonID,DCarrierZoneID,@PackID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierID int,CarrierZoneID int,DPersonID int,DCarrierZoneID int)
			Declare @ShipID int=(Select Scope_Identity())
			Set @RetVal=Right('0000000000'+Convert(varchar(10),@ShipID),10)+
						Right('0000000000'+Convert(varchar(10),@PackID),10)

			Insert Into [log].[ShipmentsBoxes]
				(ShipID,PackCode)
				Select @ShipID,x.PackCode
					From OpenXml (@iDoc,@XmlPathPackagesBoxCod,2) 
					With (PackCode varchar(13)) x
					Where x.PackCode is not null

			Insert Into [log].[ShipmentsReEnt]
				(ShipID,PackCode,Note)
				Select @ShipID,x.PackCode,x.Note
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

Create Or Alter Procedure [log].[uspUpdReEntries]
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

Create Or Alter Procedure [log].[uspRepShipments]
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
				and a.ShipDate>=@DateIni 
				and a.ShipDate<dateadd(dd,1,@DateEnd))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [log].[uspRepReEntries]
(
  	@PackID int,
	@CarrierID int,@CarrierZoneID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.*
		From [log].[vReEntries] a
		Where a.PackID=@PackID or 
			(@PackID=0 
				and (a.CarrierID=@CarrierID or @CarrierID=0)
				and (a.CarrierZoneID=@CarrierZoneID or @CarrierZoneID=0)
				and a.RenDate>=@DateIni 
				and a.RenDate<dateadd(dd,1,@DateEnd))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO