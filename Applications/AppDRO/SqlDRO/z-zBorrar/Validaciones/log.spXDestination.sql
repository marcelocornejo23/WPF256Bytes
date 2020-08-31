IF EXISTS(SELECT 1 from sys.views where name='vCarriersDest' and type='v')
	DROP VIEW [log].[vCarriersDest]
GO

Create Or Alter View [log].[vCarriersDest]
As
	Select a.CarrierID,a.Name,a.Active,a.Enabled,a.SignDispatchNotes,
		a.OwnCarrier,a.DeliveryPayment,a.DCarrierZoneID,
		DCarrierName=case when c.Name is null then '' else c.Name end,
		DMon=case when a.DCarrierZoneID=0 then a.DMon else b.DMon end,
		DTue=case when a.DCarrierZoneID=0 then a.DTue else b.DTue end,
		DWed=case when a.DCarrierZoneID=0 then a.DWed else b.DWed end,
		DThu=case when a.DCarrierZoneID=0 then a.DThu else b.DThu end,
		DFri=case when a.DCarrierZoneID=0 then a.DFri else b.DFri end,
		DSat=case when a.DCarrierZoneID=0 then a.DSat else b.DSat end,
		CBox=case when a.DCarrierZoneID=0 then a.CBox else b.CBox end,
		DirDispatch=case when a.DCarrierZoneID=0 then a.DirDispatch else b.DirDispatch end,
		PickupTime=case when a.DCarrierZoneID=0 then a.PickupTime else b.PickupTime end,
		PickupRequest=case when a.DCarrierZoneID=0 then a.PickupRequest else b.PickupRequest end,
		LargeVolumes=case when (a.DCarrierZoneID<>0 and b.LargeVolumes=1 and a.LargeVolumes=1)
			or (a.DCarrierZoneID=0 and a.LargeVolumes=1) then 1 else 0 end
		From [log].[Carriers] a
		Left Outer Join [log].[CarrierZones] b On a.DCarrierZoneID=b.CarrierZoneID
		Left Outer Join [log].[Carriers] c On b.CarrierID=c.CarrierID
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarriersCity]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriersCity]
go

--Create Or Alter Procedure [log].[uspGetCarriersCity] 
--	(
--		@CityID int,@UserLog varchar(20)
--	)
--As
--Begin
--	Set Xact_Abort, NoCount On
--	Declare @Flag int
--	Begin Try
--		If @CityID=0
--			Select a.CarrierID,CarrierName=a.Name,OrdNum=0,a.Active,
--				a.DeliveryHour,a.CDay,a.CFri,a.CSat,
--				a.PickupTime,a.PickupRequest,a.DeliveryPayment,
--				a.SignDispatchNotes,a.LargeVolumes,
--				a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat
--				From [log].[Carriers] a
--				Where a.Enabled=1
--		Else
--			Select a.CarrierID,CarrierName=b.Name,a.OrdNum,
--				Active=case when b.Active=0 then 0 else a.Active end,
--				b.DeliveryHour,a.CDay,a.CFri,a.CSat,
--				b.PickupTime,b.PickupRequest,b.DeliveryPayment,
--				b.SignDispatchNotes,b.LargeVolumes,
--				b.DMon,b.DTue,b.DWed,b.DThu,b.DFri,a.DSat
--				From [log].[DestinationsLis] a
--				Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
--				Where a.CityID=@CityID
--					and b.Enabled=1
--		Set @Flag=@@Rowcount
--	End Try
--	Begin Catch
--		Set @Flag=-1
--		Declare @ErrorID int,@RaisError bit=1
--		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
--	End Catch
--End
--Return @Flag
--GO