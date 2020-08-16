IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdFromErpReEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdFromErpReEntries]
GO

Create Procedure [log].[uspUpdFromErpReEntries]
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
			Set Identity_Insert [256DRO].[log].[ReEntries] On
			Insert Into [256DRO].[log].[ReEntries]
				(REntID,UpdUser,UpdDate)
				Select a.ReInID,a.UpdUser,a.UpdDate
					From [ERPBosch].[Logistics].[ReInPacks] a
					Left Outer Join [256DRO].[log].[ReEntries] b On a.ReInID=b.REntID
					Where b.REntID is null
			Set Identity_Insert [256DRO].[log].[ReEntries] Off
			Insert Into [256DRO].[log].[ReEntriesBoxes]
				(REntID,PackCode,ShipID,ShipDate)
				Select a.ReInID,PackCode=str(d.ShipTypeID,1)+
					Right('000000000'+Convert(varchar(9),c.PackID),9)+
					Right('000'+Convert(varchar(3),c.BoxNum),3),ShipID=0,ShipDate=y.UpdDate
					From [ERPBosch].[Logistics].[ReInPackDet] a
					Left Outer Join [ERPBosch].[Logistics].[vShipPack] b On a.PackID=b.SPackID
					Left Outer Join [256DRO].[log].[PackagesBoxes] c On a.PackID=c.PackID
					Left Outer Join [256DRO].[log].[Packages] d On c.PackID=d.PackID
					Left Outer Join [ERPBosch].[Logistics].[ReInPacks] y On a.ReInID=y.ReInID
					Left Outer Join [256DRO].[log].[ReEntriesBoxes] z On a.ReInID=z.REntID
						and str(d.ShipTypeID,1)+Right('000000000'+Convert(varchar(9),c.PackID),9)+
						Right('000'+Convert(varchar(3),c.BoxNum),3)=z.PackCode
					Where c.PackID is not null
						and z.PackCode is null
			Insert Into [256DRO].[log].[ReEntriesReEnt]
				(REntID,PackCode,Note)
				Select a.ReInID,PackCode=str(d.ShipTypeID,1)+
					Right('000000000'+Convert(varchar(9),c.PackID),9)+
					Right('000'+Convert(varchar(3),c.BoxNum),3),Note=''
					From [ERPBosch].[Logistics].[ReInPackDet] a
					Left Outer Join [ERPBosch].[Logistics].[vShipPack] b On a.PackID=b.SPackID
					Left Outer Join [256DRO].[log].[PackagesBoxes] c On a.PackID=c.PackID
					Left Outer Join [256DRO].[log].[Packages] d On c.PackID=d.PackID
					Left Outer Join [256DRO].[log].[ReEntriesReEnt] z On a.ReInID=z.REntID
						and str(d.ShipTypeID,1)+Right('000000000'+Convert(varchar(9),c.PackID),9)+
						Right('000'+Convert(varchar(3),c.BoxNum),3)=z.PackCode
					Where c.PackID is not null
						and z.PackCode is null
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
