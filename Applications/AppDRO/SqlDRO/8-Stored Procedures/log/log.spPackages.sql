Create Or Alter Procedure [log].[uspUpdPackages]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetail varchar(100),
	@UserLog varchar(20),@PackID int Output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)
	Begin Try
		Set @PackID=0
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Insert Into [log].[Packages]
			(CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityID,EntityName,
				AgentID,AgentName,Address,CityID,PostalCode,AddressNote,
				Priority,DeliveryPayment,ColdType,Note,UpdUser)
			Select CarrierID,ServiceTypeID,ShipTypeID,Boxes,EntityID,EntityName,
				AgentID,AgentName,Address,CityID,PostalCode,isnull(AddressNote,''),
				Priority,DeliveryPayment,ColdType,isnull(Note,''),@UserLog
				From OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierID int,ServiceTypeID int,
					ShipTypeID int,Boxes int,EntityID int,EntityName varchar(60),
					AgentID int,AgentName varchar(60),Address varchar(100),
					CityID int,PostalCode varchar(8),AddressNote varchar(200),
					Priority int,DeliveryPayment bit,
					ColdType int,Note varchar(250))
		Set @PackID=(Select Scope_Identity())
		Insert Into [256DRO].[log].[PackagesDetail]
			(PackID,SendID)
			Select @PackID,SendID
				From OpenXml (@iDoc,@XmlPathDetail,2) 
				With (SendID int)
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [log].[uspGetPackServiceCode]
(
	@CarrierID int,@ShipTypeID int,
	@ColdType int,@Urgent bit,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ServiceTypeID,ServiceTypeName=a.Name,
			ServiceCode=case when b.ServiceCode is not null then 
				b.ServiceCode else a.ServiceCode end
			From [log].[ServiceTypes] a
			Left Outer Join [log].[ServiceTypesCarr] b On b.CarrierID=@CarrierID
				and a.ServiceTypeID=b.ServiceTypeID
			Where a.ShipTypeID=@ShipTypeID and a.ColdType=@ColdType
				and a.Urgent=@Urgent
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [log].[uspGetPackCarrierZone]
(
	@AgentID int,@CityID int,
	@CarrierID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select CarrierZoneID=isnull(c.CarrierZoneID,d.CarrierZoneID),
			CarrierZoneName=isnull(c.Name,isnull(d.name,''))
			From [log].[Carriers] a
			Left Outer Join [log].[CarrierCoverage] b On a.CarrierID=b.CarrierID
				and ((b.EntityType='A' and b.EntityID=@AgentID) or
					(b.EntityType='C' and b.EntityID=@CityID) or 
					(b.EntityType='P' and b.EntityID=(Select ProvinceID From [gen].[Cities] Where CityID=@CityID)))
			Left Outer Join [log].[CarrierZones] c On c.CarrierID=a.CarrierID 
				and b.CarrierZoneID=c.CarrierZoneID
			Left Outer Join [log].[CarrierZones] d On d.CarrierID=a.CarrierID 
				and d.Name='GENERAL'
			Where a.CarrierID=@CarrierID
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


Create Or Alter Procedure [log].[uspGetDocsPackagesDetail]
(
	@PackID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select *
			From [log].[vPackagesDetail]
			Where PackID=@PackID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
