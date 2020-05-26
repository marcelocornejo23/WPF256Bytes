IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudCarrierZoneCarr]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudCarrierZoneCarr]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudCarrierZoneCarr]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudCarrierZoneCarr]
GO

Create Procedure [log].[uspGetCrudCarrierZoneCarr] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierZoneID,a.Name,a.CarrierID,a.ZonDefault,
			a.Active,a.PickupTime,CarrierName=isnull(b.Name,'')
			From [log].[CarrierZones] a
			Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
			Where a.CarrierID=@EntityID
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

Create Procedure [log].[uspUpdCrudCarrierZoneCarr]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [log].[CarrierZones]
				Set Active=x.Active,ZonDefault=x.ZonDefault,PickupTime=x.PickupTime,
					UpdUser=@UserLog,UpdDate=getdate()
				From [log].[CarrierZones] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierZoneID int,Active bit,ZonDefault bit,PickupTime char(5)) x
				Where a.CarrierZoneID=x.CarrierZoneID
			Insert Into [log].[CarrierZones]
				(Name,CarrierID,Active,ZoneDefault,PickupTime)
				Select Name,@EntityID,Active,ZoneDefault,PickupTime
				From OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierZoneID int,Name varchar(50),Active bit,
					ZonDefault bit,PickupTime char(5)) x
				Left Outer Join [log].[CarrierZones] y On @EntityID=y.CarrierID
					and x.Name=y.Name
				Where y.CarrierZoneID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
