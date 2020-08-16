IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdFromErpDeliveryNotes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdFromErpDeliveryNotes]
GO

Create Procedure [log].[uspUpdFromErpDeliveryNotes]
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
			Set Identity_Insert [256DRO].[log].[DeliveryNotes] On
			Insert Into [256DRO].[log].[DeliveryNotes]
				(DocID,Destination,AddressStreet,AddressNumber,AddressFloor,AddressNote,CityID,PostalCode,
					Priority,CarrierID,NotDispatch,ColdType,FixCarrier,PackID,ShipID,ShipDate,Note,CreUser,CreDate)
				Select a.DocID,Destination=rtrim(a.EntityName)+' '+rtrim(a.ShipEntityName),AddressStreet=a.ShipAddress,
					AddressNumber='',AddressFloor='',AddressNote='',CityID=a.ShipCityID,PostalCode='',a.Priority,
					CarrierID=case when a.SCarrierID=5 then 64
						when a.SCarrierID in (2,58) then 999 when a.SCarrierID=3 then 998
						else a.SCarrierID end,
					NotDispatch=0,ColdType=case when a.Cold=1 then 2 else 1 end,FixCarrier=0,PackID=a.SPackID,
					ShipID=isnull(b.ShipID,0),ShipDate=b.UpdDate,a.ShipNote,a.UpdUser,a.UpdDate
					From [ERPBosch].[Logistics].[ShipVar] a
					Left Outer Join [256DRO].[log].[Shipments] b On a.ShipID=b.ERPShipID
						and b.CarrierID=case when a.SCarrierID=5 then 64
						when a.SCarrierID in (2,58) then 999 when a.SCarrierID=3 then 998
						else a.SCarrierID end
					Left Outer Join [256DRO].[log].[DeliveryNotes] z On a.DocID=z.DocID
					Where z.DocID is null 
			Set Identity_Insert [256DRO].[log].[DeliveryNotes] Off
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
