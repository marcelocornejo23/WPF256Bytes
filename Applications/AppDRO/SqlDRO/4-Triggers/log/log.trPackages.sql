Create Or Alter Trigger [log].[fdPackages] On [log].[Packages] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [log].[Shipments]
			Where PackID In (Select PackID From Deleted Where ShipTypeID=9)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [log].[fiPackages] On [log].[Packages] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [log].[PackagesBoxes]
			(PackID,BoxNum)
			Select i.PackID,
				BoxNum=row_number() over(partition by i.PackID order by i.PackID)
				From Inserted i
				Cross Apply [tmp].[ufnNumbers](1,i.Boxes,1)
				Where i.BoxGeneric=0
				Order By i.PackID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [log].[fuPackages] On [log].[Packages] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete y From [log].[PackagesBoxes] y
			Left Outer Join (Select PackID=a.PackID,BoxNum=b.BoxNum 
				From Inserted a
				Left Outer Join [log].[PackagesBoxes] b On a.PackID=b.PackID
				Where b.BoxNum>a.Boxes and b.ShipID=0) z On y.PackID=z.PackID
			Where y.PackID=z.PackID and y.BoxNum=z.BoxNum
		Insert Into [log].[PackagesBoxes]
			(PackID,BoxNum)
			Select y.PackID,y.BoxNum From (
			Select PackID=i.PackID,
				BoxNum=row_number() over(partition by i.PackID order by i.PackID)
				From Inserted i
				Cross Apply [tmp].[ufnNumbers](1,i.Boxes,1)
				Where i.BoxGeneric=0) y
			Left Outer Join [log].[PackagesBoxes] z On y.PackID=z.PackID
				and y.BoxNum=z.BoxNum
			Where z.BoxNum is null
			Order By y.PackID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [log].[fiPackagesDetail] On [log].[PackagesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @ShipTypeID tinyint=1
		Update [sal].[WorkOrders] Set PackID=z.PackID
			From [sal].[WorkOrders] y,
			(Select a.SendID,a.PackID From Inserted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=2
		Update [pur].[WorkOrdersDev] Set PackID=z.PackID
			From [pur].[WorkOrdersDev] y,
			(Select a.SendID,a.PackID From Inserted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=3
		Update [sto].[WorkOrdersDes] Set PackID=z.PackID
			From [sto].[WorkOrdersDes] y,
			(Select a.SendID,a.PackID From Inserted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=4
		Update [sal].[WorkOrdersRej] Set PackID=z.PackID
			From [sal].[WorkOrdersRej] y,
			(Select a.SendID,a.PackID From Inserted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=5
		Update [log].[DeliveryNotes] Set PackID=z.PackID
			From [log].[DeliveryNotes] y,
			(Select a.SendID,a.PackID From Inserted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.DocID=z.SendID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [log].[fdPackagesDetail] On [log].[PackagesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @ShipTypeID tinyint=1
		Update [sal].[WorkOrders] Set PackID=0
			From [sal].[WorkOrders] y,
			(Select a.SendID From Deleted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=2
		Update [pur].[WorkOrdersDev] Set PackID=0
			From [pur].[WorkOrdersDev] y,
			(Select a.SendID From Deleted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=3
		Update [sto].[WorkOrdersDes] Set PackID=0
			From [sto].[WorkOrdersDes] y,
			(Select a.SendID From Deleted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=4
		Update [sal].[WorkOrdersRej] Set PackID=0
			From [sal].[WorkOrdersRej] y,
			(Select a.SendID From Deleted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=5
		Update [log].[DeliveryNotes] Set PackID=0
			From [log].[DeliveryNotes] y,
			(Select a.SendID From Deleted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.DocID=z.SendID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [log].[fuPackagesBoxes] On [log].[PackagesBoxes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(ShipID)
			Update [log].[Packages]
				Set StdID=case when z.BoxDes=0 then ' ' when z.BoxDes=y.Boxes then 'X'
					else 'P' end
				From [log].[Packages] y,
				(Select a.PackID,BoxDes=sum(case when b.ShipID=0 then 0 else 1 end)
					From [log].[Packages] a
					Left Outer Join [log].[PackagesBoxes] b On a.PackID=b.PackID
					Where a.PackID In (Select PackID From Inserted Group By PackID)
					Group By a.PackID) z
				Where y.PackID=z.PackID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

