IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdFromErpCarrierCoverage]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdFromErpCarrierCoverage]
GO

Create Procedure [log].[uspUpdFromErpCarrierCoverage]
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
			Insert Into [256DRO].[log].[CarrierCoverage]
				(CarrierID,CarrierZoneID,EntityType,EntityID,DeliveryHour,DMon,DTue,DWed,DThu,DFri,DSat,
					CDay,CFri,CSat,DeliveryPayment,LargeVolumes,HighValue,Fragile,DevOrders,Documents,IsCustom,UpdUser,UpdDate)
				Select CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID),
					CarrierZoneID=c.CarrierZoneID,EntiType='C',EntityID=a.CityID,
					DeliveryHour=a.HourDel,c.DMon,c.DTue,c.DWed,c.DThu,c.DFri,a.DSat,a.CDay,a.CFri,a.CSat,
					c.DeliveryPayment,c.LargeVolumes,c.HighValue,c.Fragile,c.DevOrders,c.Documents,
					IsCustom=case when a.DSat<>c.DSat or a.CDay<>c.CDay or a.CFri<>c.CFri or a.CSat<>c.CSat then 1 else 0 end,
					a.UpdUser,a.UpdDate
					From [ERPBosch].[Logistics].[ShipRoutes] a
					Left Outer Join [256DRO].[log].[CarrierCoverage] b On [256SRV].[erp].[ufnGetCarrierID](a.SCarrierID)=b.CarrierID
						and b.EntityType='C' and a.CityID=b.EntityID
					Left Outer Join [256DRO].[log].[CarrierZones] c On [256SRV].[erp].[ufnGetCarrierID](a.SCarrierID)=c.CarrierID
					Where a.SCarrierID not in (29)
						and c.CarrierZoneID is not null
						and b.CarrierZoneID is null
				Union
				Select CarrierID=b.CarrierID,CarrierZoneID=b.CarrierZoneID,EntiType='P',EntityID=a.ProvinceID,
					b.DeliveryHour,b.DMon,b.DTue,b.DWed,b.DThu,b.DFri,b.DSat,b.CDay,b.CFri,b.CSat,
					b.DeliveryPayment,b.LargeVolumes,b.HighValue,b.Fragile,b.DevOrders,b.Documents,
					IsCustom=0,b.UpdUser,b.UpdDate
					From [256DRO].[gen].[Provinces] a
					Left Outer Join [256DRO].[log].[CarrierZones] b On b.CarrierID=29
					Left Outer Join [256DRO].[log].[CarrierCoverage] c On b.CarrierZoneID=c.CarrierZoneID
						and c.EntityType='P' and a.ProvinceID=c.EntityID
					Where c.CarrierZoneID is null
			Update [256DRO].[log].[CarrierCoverage]
				Set DeliveryHour=z.DeliveryHour,DMon=z.DMon,DTue=z.DTue,DWed=z.DWed,DThu=z.DThu,DFri=z.DFri,DSat=z.DSat,
					CDay=z.CDay,CFri=z.CFri,CSat=z.CSat,DeliveryPayment=z.DeliveryPayment,LargeVolumes=z.LargeVolumes,
					HighValue=z.HighValue,DevOrders=z.DevOrders,Documents=z.Documents,UpdUser=z.UpdUser,UpdDate=z.UpdDate
				From [256DRO].[log].[CarrierCoverage] y,
				(Select CarrierID=[256SRV].[erp].[ufnGetCarrierID](a.SCarrierID),
					CarrierZoneID=c.CarrierZoneID,EntiType='C',EntityID=a.CityID,
					DeliveryHour=a.HourDel,c.DMon,c.DTue,c.DWed,c.DThu,c.DFri,a.DSat,a.CDay,a.CFri,a.CSat,
					c.DeliveryPayment,c.LargeVolumes,c.HighValue,c.Fragile,c.DevOrders,c.Documents,
					IsCustom=case when a.DSat<>c.DSat or a.CDay<>c.CDay or a.CFri<>c.CFri or a.CSat<>c.CSat then 1 else 0 end,
					a.UpdUser,a.UpdDate
					From [ERPBosch].[Logistics].[ShipRoutes] a
					Left Outer Join [256DRO].[log].[CarrierCoverage] b On [256SRV].[erp].[ufnGetCarrierID](a.SCarrierID)=b.CarrierID
						and b.EntityType='C' and a.CityID=b.EntityID
					Left Outer Join [256DRO].[log].[CarrierZones] c On [256SRV].[erp].[ufnGetCarrierID](a.SCarrierID)=c.CarrierID
					Where a.SCarrierID not in (29)
						and c.CarrierZoneID is not null) z
				Where y.CarrierZoneID=z.CarrierZoneID
					and y.EntityType='C' and y.EntityID=z.EntityID
					and z.UpdDate>y.UpdDate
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
