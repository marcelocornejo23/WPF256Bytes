IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdFromErpShipments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdFromErpShipments]
GO

Create Procedure [log].[uspUpdFromErpShipments]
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
			Insert Into [256DRO].[log].[Shipments]
				(ERPShipID,CarrierID,CarrierZoneID,DPersonID,DCarrierZoneID,PackID,FilUser,FilDate,UpdUser,UpdDate)
				Select a.ShipID,CarrierID=case when c.CarrierID=5 then 64
					when c.CarrierID in (2,58) then 999 when c.CarrierID=3 then 998	else c.CarrierID end,
					CarrierZoneID=isnull(d.CarrierZoneID,0),a.DelEmplID,
					DCarrierZoneID=0,PackID=0,a.FilUser,a.FilDate,a.UpdUser,a.UpdDate
					From [ERPBosch].[Logistics].[Shipments] a
					Left Outer Join [ERPBosch].[Logistics].[ShipmentDet] b On a.ShipID=b.ShipID
					Left Outer Join [ERPBosch].[Logistics].[vShipPack] c On b.PackID=c.SPackID
					Left Outer Join [256DRO].[log].[CarrierZones] d On case when c.CarrierID=5 then 64
						when c.CarrierID=2 then 999 when c.CarrierID=3 then 998
						else c.CarrierID end=d.CarrierID and rtrim(d.Name)='GENERAL'
					Left Outer Join [256DRO].[log].[Shipments] z On a.ShipID=z.ERPShipID
						and case when c.CarrierID=5 then 64
								when c.CarrierID in (2,58) then 999 when c.CarrierID=3 then 998
								else c.CarrierID end=z.CarrierID
					Where z.ShipID is null
					and case when c.CarrierID=5 then 64
							when c.CarrierID in (2,58) then 999 
							when c.CarrierID=3 then 998
							else c.CarrierID end is not null
					Group By a.ShipID,c.CarrierID,d.CarrierZoneID,a.DelEmplID,
						a.FilUser,a.FilDate,a.UpdUser,a.UpdDate

			Insert Into [256DRO].[log].[ShipmentsBoxes]
				(ShipID,PackCode)
				Select y.ShipID,PackCode=str(w.ShipTypeID,1)+
					Right('000000000'+Convert(varchar(9),x.PackID),9)+
					Right('000'+Convert(varchar(3),x.BoxNum),3)
					From [ERPBosch].[Logistics].[Shipments] a
					Left Outer Join [ERPBosch].[Logistics].[ShipmentDet] b On a.ShipID=b.ShipID
					Left Outer Join [ERPBosch].[Logistics].[vShipPack] c On b.PackID=c.SPackID
					Left Outer Join [256DRO].[log].[PackagesBoxes] x On b.PackID=x.PackID
					Left Outer Join [256DRO].[log].[Packages] w On x.PackID=w.PackID
					Left Outer Join [256DRO].[log].[Shipments] y On a.ShipID=y.ERPShipID
						and case when c.CarrierID=5 then 64
								when c.CarrierID in (2,58) then 999 
								when c.CarrierID=3 then 998
								else c.CarrierID end=y.CarrierID
					Left Outer Join [256DRO].[log].[ShipmentsBoxes] z On y.ShipID=z.ShipID
						and str(w.ShipTypeID,1)+
							Right('000000000'+Convert(varchar(9),x.PackID),9)+
							Right('000'+Convert(varchar(3),x.BoxNum),3)=z.PackCode
					Where y.ShipID is not null
						and z.PackCode is null
						and c.SPackID is not null
						and c.SPackID not in (13544,23886,51731) 

			--marcadas despachadas, sin despachos
			Update [256DRO].[log].[PackagesBoxes]
				Set ShipID=999999
				From [256DRO].[log].[PackagesBoxes] y,
				(Select a.SPackID from [ERPBosch].[Logistics].[ShipPackaging] a
					left outer join [ERPBosch].[Logistics].[ShipPackagingDet] b On a.SPackID=b.SPackID
					left outer join [ERPBosch].[Sales].[JobOrders] c on b.JobID=c.JobID
					where a.State IN ('X','C') and c.ShipID=0) z
				Where y.PackID=z.SPackID
					and y.ShipID=0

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
