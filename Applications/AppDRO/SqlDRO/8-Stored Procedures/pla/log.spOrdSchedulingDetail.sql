IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pla].[uspUpdOrdSchedulingDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pla].[uspUpdOrdSchedulingDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pla].[uspGetOrdSchedulingDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pla].[uspGetOrdSchedulingDetail]
GO

Create Or Alter Procedure [pla].[uspGetOrdSchedulingDetail]
(
	@ScheduleID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,CarrierName=a.Name,
			CarrierZoneID=isnull(b.CarrierZoneID,0),CarrierZoneName=isnull(b.Name,''),
			a.DCarrierZoneID,DCarrierZoneName=isnull(c.Name,''),
			DCarrierID=isnull(c.CarrierID,0),DCarrierName=isnull(d.Name,''),
			Cold=0,OrdNum=isnull(z.OrdNum,99999),ScheduleID=@ScheduleID,
			Active=isnull(z.Active,0),PickupTime=case when a.DCarrierZoneID=0
				then isnull(b.PickupTime,0) else c.PickupTime end,
			a.OwnCarrier,a.DirDispatch,a.PickupTimeStop,
			e.OrdPrioID,OrdPrioName=e.Name,e.PriorityIni
		From [log].[Carriers] a
		Left Outer Join [log].[CarrierZones] b On a.CarrierID=b.CarrierID
		Left Outer Join [log].[CarrierZones] c On a.DCarrierZoneID=c.CarrierZoneID
		Left Outer Join [log].[Carriers] d On c.CarrierID=d.CarrierID
		Left Outer Join [pla].[OrdPriorities] e On e.OrdPrioID is not null
		Left Outer Join [pla].[OrdSchedulingDetail] z On z.Cold=0
			and e.OrdPrioID=z.OrdPrioID
			and b.CarrierZoneID=z.CarrierZoneID
			and z.ScheduleID=@ScheduleID
		Where a.Active=1
		Union
		Select a.CarrierID,CarrierName=a.Name,
			CarrierZoneID=isnull(b.CarrierZoneID,0),CarrierZoneName=isnull(b.Name,''),
			a.DCarrierZoneID,DCarrierZoneName=isnull(c.Name,''),
			DCarrierID=isnull(c.CarrierID,0),DCarrierName=isnull(d.Name,''),
			Cold=1,OrdNum=isnull(z.OrdNum,99999),ScheduleID=@ScheduleID,
			Active=isnull(z.Active,0),PickupTime=case when a.DCarrierZoneID=0 
				then isnull(b.PickupTime,0) else c.PickupTime end,
			a.OwnCarrier,a.DirDispatch,a.PickupTimeStop,
			e.OrdPrioID,OrdPrioName=e.Name,e.PriorityIni
		From [log].[Carriers] a
		Left Outer Join [log].[CarrierZones] b On a.CarrierID=b.CarrierID
		Left Outer Join [log].[CarrierZones] c On a.DCarrierZoneID=c.CarrierZoneID
		Left Outer Join [log].[Carriers] d On c.CarrierID=d.CarrierID
		Left Outer Join [pla].[OrdPriorities] e On e.OrdPrioID is not null
		Left Outer Join [pla].[OrdSchedulingDetail] z On z.Cold=1
			and z.ScheduleID=@ScheduleID
			and e.OrdPrioID=z.OrdPrioID
			and b.CarrierZoneID=z.CarrierZoneID
		Where a.Active=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [pla].[uspUpdOrdSchedulingDetail]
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
				From OpenXml (@iDoc,@XmlPath,2) 
					With (ScheduleID int)
			Update [pla].[OrdSchedulingDetail]
				Set OrdNum=z.OrdNum,Active=z.Active,
					UpdUser=@UserLog,UpdDate=getdate()
				From [pla].[OrdSchedulingDetail] y,
				(Select OrdPrioID,Cold,CarrierZoneID,OrdNum,Active
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (OrdPrioID int,Cold bit,CarrierZoneID int,
						OrdNum int,Active bit)) z
				Where y.ScheduleID=@ScheduleID 
					and y.OrdPrioID=z.OrdPrioID
					and y.Cold=z.Cold
					and y.CarrierZoneID=z.CarrierZoneID
			Insert Into [pla].[OrdSchedulingDetail]
				(ScheduleID,OrdPrioID,Cold,CarrierZoneID,OrdNum,Active,UpdUser)
				Select @ScheduleID,y.OrdPrioID,y.Cold,y.CarrierZoneID,y.OrdNum,y.Active,@UserLog
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (OrdPrioID int,Cold bit,CarrierZoneID int,
						OrdNum int,Active bit) y
					Left Outer Join [pla].[OrdSchedulingDetail] z On 
						z.ScheduleID=@ScheduleID 
						and y.OrdPrioID=z.OrdPrioID
						and y.Cold=z.Cold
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
