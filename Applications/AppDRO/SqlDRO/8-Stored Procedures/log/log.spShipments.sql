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
		ProvCode=isnull(c.ProvCode,''),CityName=isnull(c.Name,''),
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
			a.ColdType,a.EntityName,
			LogAgentName=case when a.LogAgentName='' then a.EntityName else a.LogAgentName end,
			ProvCode=isnull(c.ProvCode,''),CityName=isnull(c.Name,''),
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
					(c.ProvinceID=d.ProvinceID and d.ProvinceID<>0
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
				c.ProvCode,c.Name,a.Priority,a.DeliveryPayment,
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