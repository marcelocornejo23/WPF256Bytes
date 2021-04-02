Create Or Alter Procedure [log].[uspUpdPackages]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetail varchar(100),
	@UserLog varchar(20),@PackID int Output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)
	Begin Try
		Set @PackID=0
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Insert Into [log].[Packages]
			(CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityName,
				AgentID,AgentName,Address,CityID,PostalCode,AddressNote,
				Priority,DeliveryPayment,NotDispatch,ColdType,LargeVolumes,
				Note,UpdUser)
			Select CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityName,
				AgentID,AgentName,Address,CityID,PostalCode,isnull(AddressNote,''),
				Priority,DeliveryPayment,NotDispatch,ColdType,LargeVolumes,
				isnull(Note,''),@UserLog
				From OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierID int,ServiceTypeID int,
					ShipTypeID int,Boxes int,EntityName varchar(60),
					AgentID int,AgentName varchar(60),Address varchar(100),
					CityID int,PostalCode varchar(8),AddressNote varchar(200),
					Priority int,DeliveryPayment bit,NotDispatch bit,
					ColdType int,LargeVolumes bit,Note varchar(250))
		Set @PackID=(Select Scope_Identity())
		Insert Into [256DRO].[log].[PackagesDetail]
			(PackID,SendID)
			Select @PackID,SendID
				From OpenXml (@iDoc,@XmlPathDetail,2) 
				With (SendID int)
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO



IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetPackCarrierZone]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetPackCarrierZone]
GO

Create Or Alter Procedure [log].[uspGetPackCarrierZone]
(
	@CarrierID int,
	@ProvCode char(2),@CityID int,
	@AgentType char(1),@AgentID int
)
As
Begin
	Declare @ProvinceID int=(Select ProvinceID From [gen].[Provinces] Where ProvCode=@ProvCode)
	Declare @CarrierZoneID int=(Select a.CarrierZoneID
		From [log].[CarrierZonesDetail]  a
		Left Outer Join [log].[CarrierZones] b On a.CarrierZoneID=b.CarrierZoneID
		Where a.AgetType=@AgentType
			and a.AgentID=@AgentID
			and b.CarrierID=@CarrierID and b.Active=1 and b.Enabled=1)
	If @CarrierZoneID is null
		Begin
			Set @CarrierZoneID=(Select a.CarrierZoneID
				From [log].[CarrierZonesDetail]  a
				Left Outer Join [log].[CarrierZones] b On a.CarrierZoneID=b.CarrierZoneID
				Where a.CityID=@CityID and a.CityID<>0 and a.AgentID=0
					and b.CarrierID=@CarrierID and b.Active=1 and b.Enabled=1)
			If @CarrierZoneID is null
				Begin
					Set @CarrierZoneID=(Select a.CarrierZoneID
						From [log].[CarrierZonesDetail]  a
						Left Outer Join [log].[CarrierZones] b On a.CarrierZoneID=b.CarrierZoneID
						Where a.ProvinceID=@ProvinceID and a.ProvinceID<>0 and a.AgentID=0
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetPackServiceCode]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetPackServiceCode]
GO

Create Or Alter Procedure [log].[uspGetPackServiceCode]
(
	@CarrierID int,@ShipTypeID int,
	@ColdType int,@Urgent bit,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ServiceTypeID,ServiceTypeName=a.Name,
			ServiceCode=case when b.ServiceCode is not null then 
				b.ServiceCode else a.ServiceCode end
			From [log].[ServiceTypes] a
			Left Outer Join [log].[ServiceTypesCarr] b On b.CarrierID=@CarrierID
				and a.ServiceTypeID=b.ServiceTypeID
			Where a.ShipTypeID=@ShipTypeID and a.ColdType=@ColdType
				and a.Urgent=@Urgent
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
