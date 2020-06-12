IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarrierCoverage]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarrierCoverage]
GO

Create Procedure [log].[uspGetCarrierCoverage]
(
	@CarrierID int,@CarrierZoneID int,
	@ProvinceID int,@CityID int,
	@SearchType int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		If @SearchType=1
			Select a.EntityType,a.EntityID,ProvinceName=isnull(b.Name,''),
				CityName='',LogAgentName='',
				a.OrdNum,a.Active,a.DeliveryHour,
				a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.CDay,a.CFri,a.CSat,
				a.DeliveryPayment,a.LargeVolumes,a.HighValue,a.Fragile,
				a.DevOrders,a.Documents,a.IsCustom
				From [log].[CarrierCoverage] a
				Left Outer Join [gen].[Provinces] b On a.EntityID=b.ProvinceID
				Where a.CarrierID=@CarrierID and a.CarrierZoneID=@CarrierZoneID
					and a.EntityType='P'
			Union
			Select a.EntityType,a.EntityID,ProvinceName=isnull(c.Name,''),
				CityName=isnull(b.Name,''),LogAgentName='',
				a.OrdNum,a.Active,a.DeliveryHour,
				a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.CDay,a.CFri,a.CSat,
				a.DeliveryPayment,a.LargeVolumes,a.HighValue,a.Fragile,
				a.DevOrders,a.Documents,a.IsCustom
				From [log].[CarrierCoverage] a
				Left Outer Join [gen].[Cities] b On a.EntityID=b.CityID
				Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
				Where a.CarrierID=@CarrierID and a.CarrierZoneID=@CarrierZoneID
					and a.EntityType='C'
			Union
			Select a.EntityType,a.EntityID,ProvinceName=isnull(d.Name,''),
				CityName=isnull(c.Name,''),LogAgentName=isnull(b.Name,''),
				a.OrdNum,a.Active,a.DeliveryHour,
				a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.CDay,a.CFri,a.CSat,
				a.DeliveryPayment,a.LargeVolumes,a.HighValue,a.Fragile,
				a.DevOrders,a.Documents,a.IsCustom
				From [log].[CarrierCoverage] a
				Left Outer Join [sal].[Customers] b On a.EntityID=b.CustomerID
				Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
				Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
				Where a.CarrierID=@CarrierID and a.CarrierZoneID=@CarrierZoneID
					and a.EntityType='A'
		If @SearchType=2
			Select EntityType='P',EntityID=a.ProvinceID,ProvinceName=a.Name,
				CityName='',LogAgentName='',
				OrdNum=isnull(z.OrdNum,0),Active=isnull(z.Active,0),DeliveryHour=isnull(z.DeliveryHour,''),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),LargeVolumes=isnull(z.LargeVolumes,0),
				HighValue=isnull(z.HighValue,0),Fragile=isnull(z.Fragile,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0),
				IsCustom=isnull(z.IsCustom,0)
				From [gen].[Provinces] a
				Left Outer Join [log].[CarrierCoverage] z On z.CarrierID=@CarrierID
					and z.CarrierZoneID=@CarrierZoneID
					and z.EntityType='P'
					and a.ProvinceID=z.EntityID
		If @SearchType=3
			Select EntityType='C',EntityID=a.CityID,ProvinceName=isnull(b.Name,''),
				CityName=a.Name,LogAgentName='',
				OrdNum=isnull(z.OrdNum,0),Active=isnull(z.Active,0),DeliveryHour=isnull(z.DeliveryHour,''),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),LargeVolumes=isnull(z.LargeVolumes,0),
				HighValue=isnull(z.HighValue,0),Fragile=isnull(z.Fragile,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0),
				IsCustom=isnull(z.IsCustom,0)
				From [gen].[Cities] a
				Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.CarrierID=@CarrierID
					and z.CarrierZoneID=@CarrierZoneID
					and z.EntityType='C'
					and a.CityID=z.EntityID
				Where (a.ProvinceID=@ProvinceID or @ProvinceID=0)
		If @SearchType=4
			Select EntityType='A',EntityID=a.CustomerID,ProvinceName=isnull(c.Name,''),
				CityName=isnull(b.Name,''),LogAgentName=a.Name,
				OrdNum=isnull(z.OrdNum,0),Active=isnull(z.Active,0),DeliveryHour=isnull(z.DeliveryHour,''),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),LargeVolumes=isnull(z.LargeVolumes,0),
				HighValue=isnull(z.HighValue,0),Fragile=isnull(z.Fragile,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0),
				IsCustom=isnull(z.IsCustom,0)
				From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.CarrierID=@CarrierID
					and z.CarrierZoneID=@CarrierZoneID
					and z.EntityType='A'
					and a.CustomerID=z.EntityID
				Where a.ATypeID>0 and a.Active=1
					and (b.ProvinceID=@ProvinceID or @ProvinceID=0) 
					and (b.CityID=@CityID or @CityID=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO



