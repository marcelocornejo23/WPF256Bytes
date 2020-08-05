IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdFromErpPackages]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdFromErpPackages]
GO

Create Procedure [log].[uspUpdFromErpPackages]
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
			Set Identity_Insert [256DRO].[log].[Packages] On
			Insert Into [256DRO].[log].[Packages]
				(PackID,CarrierID,ServiceTypeID,ShipTypeID,Boxes,
					EntityName,LogAgentID,LogAgentName,Address,CityID,PostalCode,
					AddressNote,Priority,DeliveryPayment,NotDispatch,ColdType,
					LargeVolumes,Note,StdID,ReEntry,UpdDate,UpdUser)		
				Select PackID=a.SPackID,CarrierID=case when a.CarrierID=5 then 64
					when a.CarrierID in (2,58) then 999 when a.CarrierID=3 then 998
					else a.CarrierID end,
					ServiceTypeID=isnull(c.ServiceTypeID,0),
					ShipTypeID=case when SUBSTRING(a.packid,1,1)='1' then 1
						when SUBSTRING(a.packid,1,1)='2' then 2
						when SUBSTRING(a.packid,1,1)='3' then 3
						when SUBSTRING(a.packid,1,1)='4' then 5 else 0 end,
						Boxes=case when a.Boxes=0 then 1 else a.Boxes end,
					a.EntityName,a.LogAgentID,a.LogAgentName,Address=ShipAddress,
					CityID=ShipCityID,PostalCode=isnull(ShipPostalCode,''),AddressNote='',
					Priority=ISNULL(a.Priority,3),DeliveryPayment=ConReem,NotDispatch=0,
					ColdType=case when Cold=0 then 1 else 2 end,LargeVolumes=0,
					Note=isnull(ShipNote,''),State=' ',ReEntry=a.ReInBox,a.UpdDate,a.UpdUser
				From [ERPBosch].[Logistics].[vShipPack] a
				Left Outer Join [256DRO].[log].[ServiceTypes] c On CONVERT(int,SUBSTRING(packid,1,1))=c.ShipTypeID
					and case when Cold=0 then 1 else 2 end=c.ColdType
					and case when Cold=1 then 1 when a.Priority<3 then 1 else 0 end=c.Urgent
				Left Outer Join [256DRO].[log].[Carriers] d On case when a.CarrierID=5 then 64
					when a.CarrierID in (2,58) then 999 when a.CarrierID=3 then 998
					else a.CarrierID end=d.CarrierID
				Left Outer Join [256DRO].[log].[Packages] z On a.SPackID=z.PackID
				Where d.CarrierID is not null 
					and a.SPackID not in (13544,23886,51731) 
					and z.PackID is null
			Set Identity_Insert [256DRO].[log].[Packages] Off
			Insert Into [256DRO].[log].[PackagesDetail]
				(PackID,SendID)
				Select a.SPackID,a.JobID
					From [ERPBosch].[Logistics].[ShipPackagingDet] a
					Left Outer Join [256DRO].[log].[Packages] b On a.SPackID=b.PackID
					Left Outer Join [256DRO].[log].[PackagesDetail] z On a.SPackID=z.PackID
						and a.JobID=z.SendID
					Where b.PackID is not null and z.PackID is null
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
