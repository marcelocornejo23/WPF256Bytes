IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCarrierCoverage]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCarrierCoverage]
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
			Select EntityType='C',EntityID=a.CityID,ProvinceName=isnull(b.Name,''),
				CityName=a.Name,LogAgentName='',
				Active=case when z.CarrierZoneID is null then 0 else 1 end,
				OrdNum=isnull(z.OrdNum,0),DeliveryHour=isnull(z.DeliveryHour,''),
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
					and (a.CityID=@CityID or @CityID=0)
		If @SearchType=2
			Select EntityType='A',EntityID=a.CustomerID,ProvinceName=isnull(c.Name,''),
				CityName=isnull(b.Name,''),LogAgentName=a.Name,
				Active=case when z.CarrierZoneID is null then 0 else 1 end,
				OrdNum=isnull(z.OrdNum,0),DeliveryHour=isnull(z.DeliveryHour,''),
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
		If @SearchType=3
			Select EntityType='P',EntityID=a.ProvinceID,ProvinceName=a.Name,
				CityName='',LogAgentName='',
				Active=case when z.CarrierZoneID is null then 0 else 1 end,
				OrdNum=isnull(z.OrdNum,0),DeliveryHour=isnull(z.DeliveryHour,''),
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
		If @SearchType=4
			Select a.EntityType,a.EntityID,ProvinceName=isnull(b.Name,''),
				CityName='',LogAgentName='',
				Active=1,a.OrdNum,a.DeliveryHour,
				a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,a.CDay,a.CFri,a.CSat,
				a.DeliveryPayment,a.LargeVolumes,a.HighValue,a.Fragile,
				a.DevOrders,a.Documents,a.IsCustom
				From [log].[CarrierCoverage] a
				Left Outer Join [gen].[Provinces] b On a.EntityID=b.ProvinceID
				Where a.CarrierID=@CarrierID and a.CarrierZoneID=@CarrierZoneID
					and a.EntityType='P'
			Union
			Select a.EntityType,a.EntityID,ProvinceName=isnull(c.Name,''),
				CityName=isnull(b.Name,''),LogAgentName='',
				Active=1,a.OrdNum,a.DeliveryHour,
				a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,a.CDay,a.CFri,a.CSat,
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
				Active=1,a.OrdNum,a.DeliveryHour,
				a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,a.CDay,a.CFri,a.CSat,
				a.DeliveryPayment,a.LargeVolumes,a.HighValue,a.Fragile,
				a.DevOrders,a.Documents,a.IsCustom
				From [log].[CarrierCoverage] a
				Left Outer Join [sal].[Customers] b On a.EntityID=b.CustomerID
				Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
				Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
				Where a.CarrierID=@CarrierID and a.CarrierZoneID=@CarrierZoneID
					and a.EntityType='A'
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [log].[uspUpdCarrierCoverage]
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
			Select @CarrierID=x.CarrierID,@CarrierZoneID=x.CarrierZoneID
			From OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierID int,CarrierZoneID int) x

			Update [log].[CarrierZones]
				Set DMon=x.ZonDMon,DTue=x.ZonDTue,DWed=x.ZonDWed,
					DThu=x.ZonDThu,DFri=x.ZonDFri,DSat=x.ZonDSat,
					CDay=x.ZonCDay,CFri=x.ZonCFri,CSat=x.ZonCSat,
					DeliveryPayment=x.ZonDeliveryPayment,
					LargeVolumes=x.ZonLargeVolumes,
					Fragile=x.ZonFragile,HighValue=x.ZonHighValue,
					DevOrders=x.ZonDevOrders,Documents=x.ZonDocuments
				From [log].[CarrierZones] y,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierID int,CarrierZoneID int,
					ZonDMon bit,ZonDTue bit,ZonDWed bit,
					ZonDThu bit,ZonDFri bit,ZonDSat bit,
					ZonCDay bit,ZonCFri bit,ZonCSat bit,
					ZonDeliveryPayment bit,ZonFragile bit,
					ZonLargeVolumes bit,ZonHighValue bit,
					ZonDevOrders bit,ZonDocuments bit) x
				Where y.CarrierID=x.CarrierID
					and y.CarrierZoneID=x.CarrierZoneID

			Delete a From [log].[CarrierCoverage] a
				Left Outer Join OpenXml (@iDoc,@XmlPathDetail,2) 
				With (EntityType char(1),EntityID int,Active bit) x
				On a.EntityType=x.EntityType 
					and a.EntityID=x.EntityID and x.Active=0
				Where a.CarrierID=@CarrierID
					and a.CarrierZoneID=@CarrierZoneID
					and a.EntityType=x.EntityType
					and a.EntityID=x.EntityID

			Update [log].[CarrierCoverage]
				Set OrdNum=x.OrdNum,DeliveryHour=x.DeliveryHour,
				DMon=x.DMon,DTue=x.DTue,DWed=x.DWed,
				DThu=x.DThu,DFri=x.DFri,DSat=x.DSat,
				CDay=x.CDay,CFri=x.CFri,CSat=x.CSat,
				DeliveryPayment=x.DeliveryPayment,
				LargeVolumes=x.LargeVolumes,
				HighValue=x.HighValue,Fragile=x.Fragile,
				DevOrders=x.DevOrders,Documents=x.Documents,
				IsCustom=x.IsCustom
				From [log].[CarrierCoverage] y,
					OpenXml (@iDoc,@XmlPathDetail,2) 
					With (EntityType char(1),EntityID int,
						OrdNum int,Active bit,DeliveryHour int,
						DMon bit,DTue bit,DWed bit,DThu bit,
						DFri bit,DSat bit,CDay bit,CFri bit,
						CSat bit,IsCustom bit,
						DeliveryPayment bit,LargeVolumes bit,
						HighValue bit,Fragile bit,
						DevOrders bit,Documents bit) x
				Where y.CarrierID=@CarrierID
					and y.CarrierZoneID=@CarrierZoneID
					and y.EntityType=x.EntityType
					and y.EntityID=x.EntityID

			Insert Into [log].[CarrierCoverage]
				(CarrierID,CarrierZoneID,EntityType,EntityID,
					OrdNum,DeliveryHour,
					DMon,DTue,DWed,DThu,DFri,DSat,CDay,CFri,CSat,
					DeliveryPayment,LargeVolumes,HighValue,Fragile,
					DevOrders,Documents,IsCustom,UpdUser)
				Select @CarrierID,@CarrierZoneID,
					x.EntityType,x.EntityID,
					x.OrdNum,x.DeliveryHour,
					x.DMon,x.DTue,x.DWed,x.DThu,x.DFri,x.DSat,
					x.CDay,x.CFri,x.CSat,
					x.DeliveryPayment,x.LargeVolumes,
					x.HighValue,x.Fragile,
					x.DevOrders,x.Documents,x.IsCustom,@UserLog
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (EntityType char(1),EntityID int,
						OrdNum int,Active bit,DeliveryHour int,
						DMon bit,DTue bit,DWed bit,DThu bit,
						DFri bit,DSat bit,CDay bit,CFri bit,
						CSat bit,IsCustom bit,
						DeliveryPayment bit,LargeVolumes bit,
						HighValue bit,Fragile bit,
						DevOrders bit,Documents bit) x
					Left Outer Join [log].[CarrierCoverage] y On 
						y.CarrierID=@CarrierID
						and y.CarrierZoneID=@CarrierZoneID
						and y.EntityType=x.EntityType
						and y.EntityID=x.EntityID
					Where x.Active=1 and y.EntityType Is Null
			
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
