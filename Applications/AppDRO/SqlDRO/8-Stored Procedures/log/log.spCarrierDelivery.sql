IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCarrierDelivery]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCarrierDelivery]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarrierDelivery]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarrierDelivery]
GO

Create Procedure [log].[uspGetCarrierDelivery]
(
	@ProvinceID int,@CityID int,@CarrierID int,
	@SearchType int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		If @SearchType=1
			Select EntityType='P',EntityID=a.ProvinceID,ProvinceName=a.Name,
				CityName='',LogAgentName='',
				OrdNum=isnull(z.OrdNum,0),
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,'')
				From [gen].[Provinces] a
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='P'
					and a.ProvinceID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
		If @SearchType=2
			Select EntityType='C',EntityID=a.CityID,ProvinceName=isnull(b.Name,''),
				CityName=a.Name,LogAgentName='',
				OrdNum=isnull(z.OrdNum,0),
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,'')
				From [gen].[Cities] a
				Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='C'
					and a.CityID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Where (a.ProvinceID=@ProvinceID or @ProvinceID=0)
		If @SearchType=3
			Select EntityType='A',EntityID=a.CustomerID,ProvinceName=isnull(c.Name,''),
				CityName=isnull(b.Name,''),LogAgentName=a.Name,
				OrdNum=isnull(z.OrdNum,0),
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,'')
				From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='A'
					and a.CustomerID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Where a.ATypeID>0 and a.Active=1
					and (b.ProvinceID=@ProvinceID or @ProvinceID=0) 
					and (b.CityID=@CityID or @CityID=0)
		If @SearchType=4
			Select EntityType='P',EntityID=b.ProvinceID,ProvinceName=b.Name,
				CityName='',LogAgentName='',
				OrdNum=isnull(z.OrdNum,0),
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,'')
				From [log].[CarrierCoverage] a
				Left Outer Join [gen].[Provinces] b On a.EntityID=b.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='P'
					and b.ProvinceID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Where a.CarrierID=@CarrierID and a.EntityType='P'
			Union
			Select EntityType='C',EntityID=b.CityID,ProvinceName=isnull(c.Name,''),
				CityName=isnull(b.Name,''),LogAgentName='',
				OrdNum=isnull(z.OrdNum,0),
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,'')
				From [log].[CarrierCoverage] a
				Left Outer Join [gen].[Cities] b On a.EntityID=b.CityID
				Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='C'
					and b.CityID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Where a.CarrierID=@CarrierID and a.EntityType='C'
					and (b.ProvinceID=@ProvinceID or @ProvinceID=0)
			Union
			Select EntityType='A',EntityID=b.CityID,ProvinceName=isnull(d.Name,''),
				CityName=isnull(c.Name,''),LogAgentName=isnull(b.Name,''),
				OrdNum=isnull(z.OrdNum,0),
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,'')
				From [log].[CarrierCoverage] a
				Left Outer Join [sal].[Customers] b On a.EntityID=b.CustomerID
				Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
				Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='A'
					and b.CustomerID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Where a.CarrierID=@CarrierID and a.EntityType='A'
					and (c.ProvinceID=@ProvinceID or @ProvinceID=0) 
					and (b.CityID=@CityID or @CityID=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


