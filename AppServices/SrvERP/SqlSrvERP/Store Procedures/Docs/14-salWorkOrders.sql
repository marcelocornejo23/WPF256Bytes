Use [256SRV]
GO

Create Or Alter Procedure [sal].[uspUpdFromErpWorkOrders]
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
			Set Identity_Insert [256DRO].[sal].[WorkOrders] On
			Insert Into [256DRO].[sal].[WorkOrders]
				(WorkID,InvTypeID,FacTypeID,FacItemID,
					CustomerID,AgentID,CarrierID,
					PrepType,ColdType,Priority,
					PackID,ShipID,ShipDate,
					PrnNum,PrnUser,PrnDate,PreUser,PreDate,
					UpdUser,UpdDate,CreUser,CreDate)
				Select a.WorkID,a.InvTypeID,a.FacTypeID,a.FacItemID,
					a.CustomerID,a.AgentID,a.CarrierID,
					b.PreType,b.ColType,b.Priority,
					b.SPackID,b.ShipID,c.UpdDate,
					b.PrnID,b.PrnUser,b.PrnDate,b.PreUser,b.PreDate,
					b.UpdUser,b.UpdDate,b.ProUser,b.ProDate
					From [256DRO].[sal].[Orders] a
					Left Outer Join [ERPBosch].[Sales].[JobOrders] b On a.WorkID=b.JobID
					Left Outer Join [ERPBosch].[Logistics].[Shipments] c On b.ShipID=c.ShipID
					Left Outer Join [256DRO].[sal].[WorkOrders] z On a.WorkID=z.WorkID
					Where a.WorkID>0 and z.WorkID is null and b.JobID is not null
					Group By a.WorkID,a.InvTypeID,a.FacTypeID,a.FacItemID,
						a.CustomerID,a.AgentID,a.CarrierID,
						b.PreType,b.ColType,b.Priority,
						b.SPackID,b.ShipID,c.UpdDate,
						b.PrnID,b.PrnUser,b.PrnDate,b.PreUser,b.PreDate,
						b.UpdUser,b.UpdDate,b.ProUser,b.ProDate
			Set Identity_Insert [256DRO].[sal].[WorkOrders] Off
			Update [256DRO].[dbo].[Parameters]
				Set PrnNum=isnull((Select Top 1 PrnNum+1 From [256DRO].[sal].[WorkOrders] Order By PrnNum Desc),1)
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
