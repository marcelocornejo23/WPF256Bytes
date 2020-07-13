IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdCarrierCoverage]'))
	Drop Trigger [log].[fdCarrierCoverage]
GO

Create Trigger [log].[fdCarrierCoverage] On [log].[CarrierCoverage] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete a From [log].[CarrierDelivery] a
			Left Outer Join 
			(
				Select d.CarrierID,d.EntityType,d.EntityID
				From Deleted d
				Union
				Select d.CarrierID,EntityType='C',EntityID=c.CityID
				From Deleted d
				Left Outer Join [gen].[Cities] c On c.ProvinceID=d.EntityID
				Left Outer Join [log].[CarrierDelivery] z On d.CarrierID=z.CarrierID
					and z.EntityType='C' and c.CityID=z.EntityID
				Where d.EntityType='P' and z.CarrierID is not null
				Union
				Select d.CarrierID,EntityType='A',EntityID=c.CityID
				From Deleted d
				Left Outer Join [gen].[Cities] c On c.ProvinceID=d.EntityID
				Left Outer Join [sal].[Customers] y On c.CityID=y.CityID
				Left Outer Join [log].[CarrierDelivery] z On d.CarrierID=z.CarrierID
					and z.EntityType='A' and y.CustomerID=z.EntityID
				Where d.EntityType='P' and z.CarrierID is not null
				Union
				Select d.CarrierID,EntityType='A',EntityID=y.CustomerID
				From Deleted d
				Left Outer Join [sal].[Customers] y On d.EntityID=y.CityID
				Left Outer Join [log].[CarrierDelivery] z On d.CarrierID=z.CarrierID
					and z.EntityType='A' and y.CustomerID=z.EntityID
				Where d.EntityType='C' and z.CarrierID is not null
			) b On a.CarrierID=b.CarrierID
				and a.EntityType=b.EntityType
				and a.EntityID=b.EntityID
			Where a.CarrierID is not null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
