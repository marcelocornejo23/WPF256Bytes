Create Or Alter Function [log].[ufnGetCarriersDest] 
(
	@AgentID int,@CityID int,
	@CarrierID int,@NotDispatch bit,
	@UserLog varchar(20)
)
Returns Table
As
Return
(
	Select a.CarrierID,CarrierName=a.Name,a.Active,
		CarrierZoneID=isnull(b.CarrierZoneID,0),
		CarrierZoneName=isnull(c.Name,isnull(d.name,'')),
		DeliveryHour=isnull(b.DeliveryHour,0),
		CDay=isnull(b.CDay,0),CFri=isnull(b.CFri,0),
		CSat=isnull(b.CSat,0),
		PickupTime=isnull(a.PickupTime,0),
		PickupRequest=isnull(a.PickupRequest,0),
		DeliveryPayment=isnull(b.DeliveryPayment,0),
		LargeVolumes=isnull(b.LargeVolumes,0),
		HighValue=isnull(b.HighValue,0),
		Fragile=isnull(b.Fragile,0),
		DevOrders=isnull(b.DevOrders,0),
		Documents=isnull(b.Documents,0),
		DMon=isnull(b.DMon,0),
		DTue=isnull(b.DTue,0),
		DWed=isnull(b.DWed,0),
		DThu=isnull(b.DThu,0),
		DFri=isnull(b.DFri,0),
		DSat=isnull(b.DSat,0),
		OrdNum=case when b.EntityType='A' then 1
			when b.EntityType='C' then 2 else 3 end
		From [log].[Carriers] a
		Left Outer Join [log].[CarrierCoverage] b On a.CarrierID=b.CarrierID
			and ((b.EntityType='A' and b.EntityID=@AgentID) or
				(b.EntityType='C' and b.EntityID=@CityID) or 
				(b.EntityType='P' and b.EntityID=(Select ProvinceID From [gen].[Cities] Where CityID=@CityID)))
		Left Outer Join [log].[CarrierZones] c On c.CarrierID=a.CarrierID 
			and b.CarrierZoneID=c.CarrierZoneID
		Left Outer Join [log].[CarrierZones] d On d.CarrierID=a.CarrierID 
			and d.Name='GENERAL'
		Where a.CarrierID=@CarrierID 
			or (a.CarrierID=999 and @NotDispatch=1)
	Union
	Select a.CarrierID,CarrierName=b.Name,b.Active,
		a.CarrierZoneID,CarrierZoneName=isnull(c.name,''),
		a.DeliveryHour,a.CDay,a.CFri,a.CSat,
		b.PickupTime,b.PickupRequest,a.DeliveryPayment,
		a.LargeVolumes,a.HighValue,a.Fragile,
		a.DevOrders,a.Documents,
		a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,
		OrdNum=case when a.EntityType='A' then 1
			when a.EntityType='C' then 2 else 3 end
		From [log].[CarrierCoverage] a
		Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
		Left Outer Join [log].[CarrierZones] c On c.CarrierID=a.CarrierID 
			and c.CarrierZoneID=a.CarrierZoneID
		Where (a.EntityType='A' and a.EntityID=@AgentID) Or
			(a.EntityType='C' and a.EntityID=@CityID) Or
			(a.EntityType='P' and a.EntityID=(Select ProvinceID
			From [gen].[Cities] Where CityID=@CityID))
			and b.Enabled=1
			and b.CarrierID<>@CarrierID
)
GO

Create Or Alter Procedure [log].[uspGetCarriersDest] 
(
	@AgentID int,@CityID int,
	@CarrierID int,@NotDispatch bit,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select * From [log].[ufnGetCarriersDest](@AgentID,@CityID,@CarrierID,@NotDispatch,@UserLog)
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

