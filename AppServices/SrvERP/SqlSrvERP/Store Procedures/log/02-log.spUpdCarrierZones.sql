IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdFromErpCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdFromErpCarrierZones]
GO

Create Procedure [log].[uspUpdFromErpCarrierZones]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Update [256DRO].[log].[CarrierZones]
				Set DeliveryHour=z.DeliveryHour,PickupTime=z.PickupTime,DeliveryPayment=z.DeliveryPayment,
					DMon=z.DMon,DTue=z.DTue,DWed=z.DWed,DThu=z.DThu,DFri=z.DFri,DSat=z.DSat,
					CDay=z.CDay,CFri=z.CFri,CSat=z.CSat,LargeVolumes=1,HighValue=1,DevOrders=1,Documents=1
			From [256DRO].[log].[CarrierZones] y,
			(Select b.CarrierZoneID,DeliveryHour=a.HourDel,PickupTime=a.HourMax,
				DeliveryPayment=a.ConReem,a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,a.CDay,a.CFri,a.CSat
				From [ERPBosch].[Logistics].[Carriers] a
				Left Outer Join [256DRO].[log].[CarrierZones] b On [256SRV].[erp].[ufnGetCarrierID](a.CarrierID)=b.CarrierID
				Where a.CarrierID Not In (5,58,65) and 
					(a.Active=1 or a.CarrierID In (Select SCarrierID From [ERPBosch].[Sales].[JobOrders] Group By SCarrierID))
					and b.CarrierZoneID is not null) z
			Where y.CarrierZoneID=z.CarrierZoneID
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
