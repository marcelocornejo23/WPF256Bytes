IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarriersDest]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriersDest]
go

--Create Or Alter Procedure [log].[uspGetCarriersDest] 
--	(
--		@LogAgentID int,@CityID int,@UserLog varchar(20)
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