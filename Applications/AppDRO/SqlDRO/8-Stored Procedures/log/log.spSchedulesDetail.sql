IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdSchedulesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdSchedulesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetSchedulesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetSchedulesDetail]
GO

Create Procedure [log].[uspGetSchedulesDetail]
(
	@ScheduleID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,CarrierName=a.Name,b.CarrierZoneID,CarrierZoneName=b.Name,
			a.DCarrierZoneID,DCarrierZoneName=isnull(c.Name,''),
			DCarrierID=isnull(c.CarrierID,0),DCarrierName=isnull(d.Name,''),
			Cold=0,OrdNum=isnull(z.OrdNum,99),ScheduleID=isnull(z.ScheduleID,0),
			Active=isnull(z.Active,0),PickupTime=case when a.DCarrierZoneID=0 
				then b.PickupTime else c.PickupTime end,
			a.OwnCarrier,a.DirDispatch
		From [log].[Carriers] a
		Left Outer Join [log].[CarrierZones] b On a.CarrierID=b.CarrierID
		Left Outer Join [log].[CarrierZones] c On a.DCarrierZoneID=c.CarrierZoneID
		Left Outer Join [log].[Carriers] d On c.CarrierID=d.CarrierID
		Left Outer Join [log].[SchedulesDetail] z On b.CarrierZoneID=z.CarrierZoneID
			and z.Cold=0
		Where a.Active=1
			and (@ScheduleID=0 or z.ScheduleID=@ScheduleID)
		Union
		Select a.CarrierID,CarrierName=a.Name,b.CarrierZoneID,CarrierZoneName=b.Name,
			a.DCarrierZoneID,DCarrierZoneName=isnull(c.Name,''),
			DCarrierID=isnull(c.CarrierID,0),DCarrierName=isnull(d.Name,''),
			Cold=1,OrdNum=isnull(z.OrdNum,99),ScheduleID=isnull(z.ScheduleID,0),
			Active=isnull(z.Active,0),PickupTime=case when a.DCarrierZoneID=0 
				then b.PickupTime else c.PickupTime end,
			a.OwnCarrier,a.DirDispatch
		From [log].[Carriers] a
		Left Outer Join [log].[CarrierZones] b On a.CarrierID=b.CarrierID
		Left Outer Join [log].[CarrierZones] c On a.DCarrierZoneID=c.CarrierZoneID
		Left Outer Join [log].[Carriers] d On c.CarrierID=d.CarrierID
		Left Outer Join [log].[SchedulesDetail] z On b.CarrierZoneID=z.CarrierZoneID
			and z.Cold=1
		Where a.Active=1
			and (@ScheduleID=0 or z.ScheduleID=@ScheduleID)
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [log].[uspUpdSchedulesDetail]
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
			Declare @ScheduleID int
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)	
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Select @ScheduleID=ScheduleID
				From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (ScheduleID int)
			Update [log].[SchedulesDetail]
				Set OrdNum=z.OrdNum,Active=z.Active,
					UpdUser=@UserLog,UpdDate=getdate()
				From [log].[SchedulesDetail] y,
				(Select CarrierZoneID,OrdNum,Active
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (CarrierZoneID int,OrdNum int,Active bit)) z
				Where y.ScheduleID=@ScheduleID 
					and y.CarrierZoneID=z.CarrierZoneID
			Insert Into [log].[SchedulesDetail]
				(ScheduleID,CarrierZoneID,OrdNum,Active)
				Select @ScheduleID,y.CarrierZoneID,y.OrdNum,y.Active
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (CarrierZoneID int,OrdNum int,Active bit) y
					Left Outer Join [log].[SchedulesDetail] z On 
						z.ScheduleID=@ScheduleID 
						and z.CarrierZoneID=y.CarrierZoneID
					Where z.ScheduleID is null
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
