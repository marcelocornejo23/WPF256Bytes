IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[log].[ufnGetCarrierCoverageA]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [log].[ufnGetCarrierCoverageA]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[log].[ufnGetCarrierCoverageC]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [log].[ufnGetCarrierCoverageC]
GO

Create Or Alter Function [log].[ufnGetCarrierCoverageA]
(
	@CarrierID int
)
Returns Table
As
Return
(
Select z.CustomerID From 
	(Select a.CustomerID
	From [sal].[Customers] a
	Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
	Left Outer Join [log].[CarrierCoverage] c On c.CarrierID=@CarrierID
		and c.EntityType='P'
		and b.ProvinceID=c.EntityID
	Where a.ATypeID>0 and a.Active=1
		and c.EntityID Is Not Null
	Union
	Select a.CustomerID
	From [sal].[Customers] a
	Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
	Left Outer Join [log].[CarrierCoverage] c On c.CarrierID=@CarrierID
		and c.EntityType='C'
		and b.CityID=c.EntityID
	Where a.ATypeID>0 and a.Active=1
		and c.EntityID Is Not Null
	Union
	Select a.CustomerID
	From [sal].[Customers] a
	Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
	Left Outer Join [log].[CarrierCoverage] c On c.CarrierID=@CarrierID
		and c.EntityType='A'
		and a.CustomerID=c.EntityID
	Where a.ATypeID>0 and a.Active=1
		and c.EntityID Is Not Null) z
Group By z.CustomerID
)
GO

Create Or Alter Function [log].[ufnGetCarrierCoverageC]
(
	@CarrierID int
)
Returns Table
As
Return
(
Select z.CityID From 
	(Select a.CityID
	From [gen].[Cities] a
	Left Outer Join [log].[CarrierCoverage] b On b.CarrierID=@CarrierID
		and b.EntityType='P'
		and a.ProvinceID=b.EntityID
	Where b.EntityID Is Not Null
	Union
	Select a.CityID
	From [gen].[Cities] a
	Left Outer Join [log].[CarrierCoverage] b On b.CarrierID=@CarrierID
		and b.EntityType='C'
		and a.CityID=b.EntityID
	Where b.EntityID Is Not Null) z
Group By z.CityID
)
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCarrierDelivery]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCarrierDelivery]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarrierDelivery]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarrierDelivery]
GO

Create Or Alter Procedure [log].[uspGetCarrierDelivery]
(
	@ProvinceID int,@CityID int,@CarrierID int,
	@SearchType int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		If @SearchType=1
			Select EntityType='C',EntityID=a.CityID,ProvinceName=isnull(b.Name,''),
				CityName=a.Name,LogAgentName='',
				LevNum=0,OrdNum=isnull(v.OrdNum,99),
				Active=case when isnull(y.Active,0)=0 then 0 else isnull(v.Active,1) end,
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,''),
				DeliveryHour=isnull(z.DeliveryHour,0),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),Fragile=isnull(z.Fragile,0),
				HighValue=isnull(z.HighValue,0),LargeVolumes=isnull(z.LargeVolumes,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0)
				From [gen].[Cities] a
				Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='C'
					and a.CityID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Left Outer Join [log].[ufnGetCarrierCoverageC](@CarrierID) w 
					On a.CityID=w.CityID
				Left Outer Join [log].[CarrierDelivery] v On z.CarrierID=v.CarrierID
					and v.EntityType='C' and a.CityID=v.EntityID
				Where a.Active=1
					and (a.ProvinceID=@ProvinceID or @ProvinceID=0)
					and (a.CityID=@CityID or @CityID=0)
					and (@CarrierID=0 or W.CityID is not null)
			Union
			Select EntityType='C',EntityID=a.CityID,ProvinceName=isnull(b.Name,''),
				CityName=a.Name,LogAgentName='',
				LevNum=0,OrdNum=isnull(v.OrdNum,99),
				Active=case when isnull(y.Active,0)=0 then 0 else isnull(v.Active,1) end,
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,''),
				DeliveryHour=isnull(z.DeliveryHour,0),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),Fragile=isnull(z.Fragile,0),
				HighValue=isnull(z.HighValue,0),LargeVolumes=isnull(z.LargeVolumes,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0)
				From [gen].[Cities] a
				Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='P'
					and b.ProvinceID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Left Outer Join [log].[CarrierCoverage] x On x.EntityType='C'
					and a.CityID=x.EntityID and x.CarrierID=z.CarrierID
				Left Outer Join [log].[ufnGetCarrierCoverageC](@CarrierID) w 
					On a.CityID=w.CityID
				Left Outer Join [log].[CarrierDelivery] v On z.CarrierID=v.CarrierID
					and v.EntityType='C' and a.CityID=v.EntityID
				Where a.Active=1 and z.CarrierID is not null
					and (a.ProvinceID=@ProvinceID or @ProvinceID=0)
					and (a.CityID=@CityID or @CityID=0)
					and (@CarrierID=0 or W.CityID is not null)
					and x.EntityID Is Null
		If @SearchType=2
			Select EntityType='A',EntityID=a.CustomerID,ProvinceName=isnull(c.Name,''),
				CityName=isnull(b.Name,''),LogAgentName=a.Name,
				LevNum=0,OrdNum=isnull(v.OrdNum,99),
				Active=case when isnull(y.Active,0)=0 then 0 else isnull(v.Active,1) end,
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,''),
				DeliveryHour=isnull(z.DeliveryHour,0),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),Fragile=isnull(z.Fragile,0),
				HighValue=isnull(z.HighValue,0),LargeVolumes=isnull(z.LargeVolumes,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0)
				From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='A'
					and a.CustomerID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Left Outer Join [log].[CarrierDelivery] v On z.CarrierID=v.CarrierID
					and v.EntityType='A' and a.CustomerID=v.EntityID
				Where a.ATypeID>0 and a.Active=1
					and (b.ProvinceID=@ProvinceID or @ProvinceID=0) 
					and (b.CityID=@CityID or @CityID=0)
					and (@CarrierID=0 or a.CustomerID In (Select CustomerID 
					From [log].[ufnGetCarrierCoverageA](@CarrierID)))
			Union
			Select EntityType='A',EntityID=a.CustomerID,ProvinceName=isnull(c.Name,''),
				CityName=isnull(b.Name,''),LogAgentName=a.Name,
				LevNum=1,OrdNum=isnull(v.OrdNum,99),
				Active=case when isnull(y.Active,0)=0 then 0 else isnull(v.Active,1) end,
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,''),
				DeliveryHour=isnull(z.DeliveryHour,0),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),Fragile=isnull(z.Fragile,0),
				HighValue=isnull(z.HighValue,0),LargeVolumes=isnull(z.LargeVolumes,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0)
				From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='C'
					and b.CityID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Left Outer Join [log].[CarrierCoverage] x On x.EntityType='A'
					and a.CustomerID=x.EntityID and x.CarrierID=z.CarrierID
				Left Outer Join [log].[CarrierDelivery] v On z.CarrierID=v.CarrierID
					and v.EntityType='A' and a.CustomerID=v.EntityID
				Where a.ATypeID>0 and a.Active=1 and z.CarrierID is not null
					and (b.ProvinceID=@ProvinceID or @ProvinceID=0) 
					and (b.CityID=@CityID or @CityID=0)
					and (@CarrierID=0 or a.CustomerID In (Select CustomerID 
					From [log].[ufnGetCarrierCoverageA](@CarrierID)))
					and x.EntityID Is Null
			Union
			Select EntityType='A',EntityID=a.CustomerID,ProvinceName=isnull(c.Name,''),
				CityName=isnull(b.Name,''),LogAgentName=a.Name,
				LevNum=1,OrdNum=isnull(v.OrdNum,99),
				Active=case when isnull(y.Active,0)=0 then 0 else isnull(v.Active,1) end,
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,''),
				DeliveryHour=isnull(z.DeliveryHour,0),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),Fragile=isnull(z.Fragile,0),
				HighValue=isnull(z.HighValue,0),LargeVolumes=isnull(z.LargeVolumes,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0)
				From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='P'
					and c.ProvinceID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Left Outer Join [log].[CarrierCoverage] x On x.EntityType='A'
					and a.CustomerID=x.EntityID and x.CarrierID=z.CarrierID
				Left Outer Join [log].[CarrierDelivery] v On z.CarrierID=v.CarrierID
					and v.EntityType='A' and a.CustomerID=v.EntityID
				Where a.ATypeID>0 and a.Active=1 and z.CarrierID is not null
					and (b.ProvinceID=@ProvinceID or @ProvinceID=0) 
					and (b.CityID=@CityID or @CityID=0)
					and (@CarrierID=0 or a.CustomerID In (Select CustomerID 
					From [log].[ufnGetCarrierCoverageA](@CarrierID)))
					and x.EntityID Is Null
		If @SearchType=3
			Select EntityType='P',EntityID=a.ProvinceID,ProvinceName=a.Name,
				CityName='',LogAgentName='',
				LevNum=0,OrdNum=isnull(v.OrdNum,99),
				Active=case when isnull(y.Active,0)=0 then 0 else isnull(v.Active,1) end,
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,''),
				DeliveryHour=isnull(z.DeliveryHour,0),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),Fragile=isnull(z.Fragile,0),
				HighValue=isnull(z.HighValue,0),LargeVolumes=isnull(z.LargeVolumes,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0)
				From [gen].[Provinces] a
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='P'
					and a.ProvinceID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Left Outer Join [log].[CarrierDelivery] v On z.CarrierID=v.CarrierID
					and v.EntityType='P' and a.ProvinceID=v.EntityID
				Where (@ProvinceID=0 or a.ProvinceID=@ProvinceID) 
					and (@CarrierID=0 Or a.ProvinceID In 
					(Select EntityID From [log].[CarrierCoverage]
						Where EntityType='P' and CarrierID=@CarrierID))
		If @SearchType=4
			Select EntityType='P',EntityID=b.ProvinceID,ProvinceName=b.Name,
				CityName='',LogAgentName='',
				LevNum=0,OrdNum=isnull(v.OrdNum,99),
				Active=case when isnull(y.Active,0)=0 then 0 else isnull(v.Active,1) end,
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,''),
				DeliveryHour=isnull(z.DeliveryHour,0),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),Fragile=isnull(z.Fragile,0),
				HighValue=isnull(z.HighValue,0),LargeVolumes=isnull(z.LargeVolumes,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0)
				From [log].[CarrierCoverage] a
				Left Outer Join [gen].[Provinces] b On a.EntityID=b.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='P'
					and b.ProvinceID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Left Outer Join [log].[CarrierDelivery] v On z.CarrierID=v.CarrierID
					and a.EntityType=v.EntityType and a.EntityID=v.EntityID
				Where a.CarrierID=@CarrierID and a.EntityType='P'
			Union
			Select EntityType='C',EntityID=b.CityID,ProvinceName=isnull(c.Name,''),
				CityName=isnull(b.Name,''),LogAgentName='',
				LevNum=0,OrdNum=isnull(v.OrdNum,99),
				Active=case when isnull(y.Active,0)=0 then 0 else isnull(v.Active,1) end,
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,''),
				DeliveryHour=isnull(z.DeliveryHour,0),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),Fragile=isnull(z.Fragile,0),
				HighValue=isnull(z.HighValue,0),LargeVolumes=isnull(z.LargeVolumes,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0)
				From [log].[CarrierCoverage] a
				Left Outer Join [gen].[Cities] b On a.EntityID=b.CityID
				Left Outer Join [gen].[Provinces] c On b.ProvinceID=c.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='C'
					and b.CityID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Left Outer Join [log].[CarrierDelivery] v On z.CarrierID=v.CarrierID
					and a.EntityType=v.EntityType and a.EntityID=v.EntityID
				Where a.CarrierID=@CarrierID and a.EntityType='C'
					and (b.ProvinceID=@ProvinceID or @ProvinceID=0)
			Union
			Select EntityType='A',EntityID=b.CityID,ProvinceName=isnull(d.Name,''),
				CityName=isnull(c.Name,''),LogAgentName=isnull(b.Name,''),
				LevNum=0,OrdNum=isnull(v.OrdNum,99),
				Active=case when isnull(y.Active,0)=0 then 0 else isnull(v.Active,1) end,
				CarrierID=isnull(z.CarrierID,0),CarrierName=isnull(y.Name,''),
				DeliveryHour=isnull(z.DeliveryHour,0),
				DMon=isnull(z.DMon,0),DTue=isnull(z.DTue,0),DWed=isnull(z.DWed,0),
				DThu=isnull(z.DThu,0),DFri=isnull(z.DFri,0),DSat=isnull(z.DSat,0),
				CDay=isnull(z.CDay,0),CFri=isnull(z.CFri,0),CSat=isnull(z.CSat,0),
				DeliveryPayment=isnull(z.DeliveryPayment,0),Fragile=isnull(z.Fragile,0),
				HighValue=isnull(z.HighValue,0),LargeVolumes=isnull(z.LargeVolumes,0),
				DevOrders=isnull(z.DevOrders,0),Documents=isnull(z.Documents,0)
				From [log].[CarrierCoverage] a
				Left Outer Join [sal].[Customers] b On a.EntityID=b.CustomerID
				Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
				Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
				Left Outer Join [log].[CarrierCoverage] z On z.EntityType='A'
					and b.CustomerID=z.EntityID
				Left Outer Join [log].[Carriers] y On z.CarrierID=y.CarrierID
				Left Outer Join [log].[CarrierDelivery] v On z.CarrierID=v.CarrierID
					and a.EntityType=v.EntityType and a.EntityID=v.EntityID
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

Create Or Alter Procedure [log].[uspUpdCarrierDelivery]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @CarrierID int,@CarrierZoneID int
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [log].[CarrierDelivery]
				Set Active=z.Active,OrdNum=z.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [log].[CarrierDelivery] y,
				OpenXml (@iDoc,@XmlPathDetail,2) 
					With (CarrierID int,EntityType char(1),EntityID int,
						Active bit,OrdNum int) z
				Where y.CarrierID=z.CarrierID
					and y.EntityType=z.EntityType
					and y.EntityID=z.EntityID
			Insert Into [log].[CarrierDelivery]
				(CarrierID,EntityType,EntityID,Active,OrdNum,UpdUser)
				Select x.CarrierID,x.EntityType,x.EntityID,x.Active,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (CarrierID int,EntityType char(1),EntityID int,
						Active bit,OrdNum int) x
					Left Outer Join [log].[CarrierDelivery] y On 
						y.CarrierID=x.CarrierID
						and y.EntityType=x.EntityType
						and y.EntityID=x.EntityID
					Where y.CarrierID is null
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO












