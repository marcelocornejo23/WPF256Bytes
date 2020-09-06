IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdFromErpCarrierDelivery]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdFromErpCarrierDelivery]
GO

Create Procedure [log].[uspUpdFromErpCarrierDelivery]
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
			Insert Into [256DRO].[log].[CarrierDelivery]
				(CarrierID,EntityType,EntityID,OrdNum,Active,UpdUser,UpdDate)
				Select a.CarrierID,EntityType='C',a.EntityID,OrdNum=0,Active=1,a.UpdUser,a.UpdDate
					From (
							Select CarrierID=[256SRV].[erp].[ufnGetCarrierID](SCarrierID),EntityID=CityID,UpdUser,UpdDate,
								row_number() over (partition by scarrierid,cityid order by upddate desc) as rn
								From [ERPBosch].[Logistics].[ShipRoutes] as z)
					as a
					Left Outer Join [256DRO].[log].[CarrierDelivery] b On a.CarrierID=b.CarrierID
						and b.EntityType='C' and a.EntityID=b.EntityID
					Where b.CarrierID is null and a.rn=1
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
