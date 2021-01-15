Create Or Alter Procedure [log].[uspGetCarriersDest] 
(
	@AgentID int,@CityID int,
	@CarrierID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,CarrierName=b.Name,b.Active,
			a.DeliveryHour,a.CDay,a.CFri,a.CSat,
			b.PickupTime,b.PickupRequest,a.DeliveryPayment,
			a.LargeVolumes,a.HighValue,a.Fragile,
			a.DevOrders,a.Documents,
			a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,
			OrdNum=case when a.EntityType='A' then 1
				when a.EntityType='C' then 2 else 3 end
			From [log].[CarrierCoverage] a
			Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
			Where (a.EntityType='A' and a.EntityID=@AgentID) Or
				(a.EntityType='C' and a.EntityID=@CityID) Or
				(a.EntityType='P' and a.EntityID=(Select ProvinceID
				From [gen].[Cities] Where CityID=@CityID))
				and b.Enabled=1
				and b.CarrierID=@CarrierID
		Union
		Select a.CarrierID,CarrierName=b.Name,b.Active,
			a.DeliveryHour,a.CDay,a.CFri,a.CSat,
			b.PickupTime,b.PickupRequest,a.DeliveryPayment,
			a.LargeVolumes,a.HighValue,a.Fragile,
			a.DevOrders,a.Documents,
			a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,
			OrdNum=case when a.EntityType='A' then 1
				when a.EntityType='C' then 2 else 3 end
			From [log].[CarrierCoverage] a
			Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
			Where (a.EntityType='A' and a.EntityID=@AgentID) Or
				(a.EntityType='C' and a.EntityID=@CityID) Or
				(a.EntityType='P' and a.EntityID=(Select ProvinceID
				From [gen].[Cities] Where CityID=@CityID))
				and b.Enabled=1
				and b.CarrierID<>@CarrierID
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
