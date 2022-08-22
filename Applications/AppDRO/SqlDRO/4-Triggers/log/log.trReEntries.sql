Create Or Alter Trigger [log].[fiReEntriesBoxes] On [log].[ReEntriesBoxes] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [log].[PackagesBoxes]
			Set ShipID=0
			From [log].[PackagesBoxes] y,
			(Select PackID,BoxNum
				From Inserted) z
			Where y.PackID=z.PackID and y.BoxNum=z.BoxNum

		Update [log].[Packages]
			Set ReEntry=1
			From [log].[Packages]
			Where PackID In (Select PackID From Inserted Group By PackID)

		Declare @ShipTypeID tinyint=1
		Update [sal].[WorkOrders] Set ShipID=0,ShipDate=null
			From [sal].[WorkOrders] y,
			(Select b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.StdID=' '
				Group By b.SendID
				Union
			Select d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.StdID=' '
				Group By d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=2
		Update [pur].[WorkOrdersDev] Set ShipID=0,ShipDate=null
			From [pur].[WorkOrdersDev] y,
			(Select b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.StdID=' '
				Group By b.SendID
				Union
			Select d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.StdID=' '
				Group By d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=3
		Update [sto].[WorkOrdersDes] Set ShipID=0,ShipDate=null
			From [sto].[WorkOrdersDes] y,
			(Select b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.StdID=' '
				Group By b.SendID
				Union
			Select d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.StdID=' '
				Group By d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=4
		Update [sal].[WorkOrdersRej] Set ShipID=0,ShipDate=null
			From [sal].[WorkOrdersRej] y,
			(Select b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.StdID=' '
				Group By b.SendID
				Union
			Select d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.StdID=' '
				Group By d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=5
		Update [log].[DeliveryNotes] Set ShipID=0,ShipDate=null
			From [log].[DeliveryNotes] y,
			(Select b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.StdID=' '
				Group By b.SendID
				Union
			Select d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.StdID=' '
				Group By d.SendID) z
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

Create Or Alter Trigger [log].[fdReEntriesBoxes] On [log].[ReEntriesBoxes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [log].[PackagesBoxes]
			Set ShipID=z.ShipID
			From [log].[PackagesBoxes] y,
			(Select ShipID,PackID,BoxNum
				From Deleted) z
			Where y.PackID=z.PackID and y.BoxNum=z.BoxNum

		Update [log].[Packages]
			Set ReEntry=0
			From [log].[Packages]
			Where PackID In (Select PackID From Deleted Group By PackID)

		Declare @ShipTypeID tinyint=1
		Update [sal].[WorkOrders] Set ShipID=z.ShipID,ShipDate=z.ShipDate
			From [sal].[WorkOrders] y,
			(Select d.ShipID,d.ShipDate,b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.StdID='X'
				Group By d.ShipID,d.ShipDate,b.SendID
				Union
			Select x.ShipID,x.ShipDate,d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.StdID='X'
				Group By x.ShipID,x.ShipDate,d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=2
		Update [pur].[WorkOrdersDev] Set ShipID=z.ShipID,ShipDate=z.ShipDate
			From [pur].[Devolutions] y,
			(Select d.ShipID,d.ShipDate,b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.StdID='X'
				Group By d.ShipID,d.ShipDate,b.SendID
				Union
			Select x.ShipID,x.ShipDate,d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.StdID='X'
				Group By x.ShipID,x.ShipDate,d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=3
		Update [sto].[WorkOrdersDes] Set ShipID=z.ShipID,ShipDate=z.ShipDate
			From [sto].[WorkOrdersDes] y,
			(Select d.ShipID,d.ShipDate,b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.StdID='X'
				Group By d.ShipID,d.ShipDate,b.SendID
				Union
			Select x.ShipID,x.ShipDate,d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and a.StdID='X'
				Group By x.ShipID,x.ShipDate,d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=4
		Update [sal].[WorkOrdersRej] Set ShipID=z.ShipID,ShipDate=z.ShipDate
			From [sal].[WorkOrdersRej] y,
			(Select d.ShipID,d.ShipDate,b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.StdID='X'
				Group By d.ShipID,d.ShipDate,b.SendID
				Union
			Select x.ShipID,x.ShipDate,d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and a.StdID='X'
				Group By x.ShipID,x.ShipDate,d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=5
		Update [log].[DeliveryNotes] Set ShipID=z.ShipID,ShipDate=z.ShipDate
			From [log].[DeliveryNotes] y,
			(Select d.ShipID,d.ShipDate,b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.StdID='X'
				Group By d.ShipID,d.ShipDate,b.SendID
				Union
			Select x.ShipID,x.ShipDate,d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and a.StdID='X'
				Group By x.ShipID,x.ShipDate,d.SendID) z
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
