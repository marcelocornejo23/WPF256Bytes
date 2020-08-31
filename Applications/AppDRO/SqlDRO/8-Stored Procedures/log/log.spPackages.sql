IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetPackCarrierZone]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetPackCarrierZone]
GO

Create Or Alter Procedure [log].[uspGetPackCarrierZone]
	(
		@CarrierID int,
		@ProvCode char(2),@CityID int,
		@LogType char(1),@LogAgentID int
	)
As
Begin
	Declare @ProvinceID int=(Select ProvinceID From [gen].[Provinces] Where ProvCode=@ProvCode)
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
						Where a.ProvinceID=@ProvinceID and a.ProvinceID<>0 and a.LogAgentID=0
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
