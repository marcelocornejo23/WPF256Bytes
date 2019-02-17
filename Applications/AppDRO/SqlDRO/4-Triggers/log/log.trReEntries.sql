IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fiReEntriesBoxes]'))
	Drop Trigger [log].[fiReEntriesBoxes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdReEntriesBoxes]'))
	Drop Trigger [log].[fdReEntriesBoxes]
GO

Create Trigger [log].[fiReEntriesBoxes] On [log].[ReEntriesBoxes] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [log].[PackagesBoxes]
			Set ShipID=0
			From [log].[PackagesBoxes] y,
			(Select PackID,BoxNum
				From Inserted) z
			Where y.PackID=z.PackID and y.BoxNum=z.BoxNum

		Declare @ShipTypeID tinyint=1
		Update [sal].[WorkOrders] Set ShipID=0,ShipDate=null
			From [sal].[WorkOrders] y,
			(Select b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.State=' '
				Group By b.SendID
				Union
			Select d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.State=' '
				Group By d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=2
		Update [pur].[Devolutions] Set ShipID=0,ShipDate=null
			From [pur].[Devolutions] y,
			(Select b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.State=' '
				Group By b.SendID
				Union
			Select d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.State=' '
				Group By d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=3
		Update [sto].[Destructions] Set ShipID=0,ShipDate=null
			From [sto].[Destructions] y,
			(Select b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.State=' '
				Group By b.SendID
				Union
			Select d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.State=' '
				Group By d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=4
		Update [sal].[DevRejected] Set ShipID=0,ShipDate=null
			From [sal].[DevRejected] y,
			(Select b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.State=' '
				Group By b.SendID
				Union
			Select d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.State=' '
				Group By d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=5
		Update [log].[DeliveryNotes] Set ShipID=0,ShipDate=null
			From [log].[DeliveryNotes] y,
			(Select b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.State=' '
				Group By b.SendID
				Union
			Select d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.State=' '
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

Create Trigger [log].[fdReEntriesBoxes] On [log].[ReEntriesBoxes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [log].[PackagesBoxes]
			Set ShipID=z.ShipID
			From [log].[PackagesBoxes] y,
			(Select ShipID,PackID,BoxNum
				From Deleted) z
			Where y.PackID=z.PackID and y.BoxNum=z.BoxNum

		Declare @ShipTypeID tinyint=1
		Update [sal].[WorkOrders] Set ShipID=z.ShipID,ShipDate=z.ShipDate
			From [sal].[WorkOrders] y,
			(Select d.ShipID,d.ShipDate,b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.State='X'
				Group By d.ShipID,d.ShipDate,b.SendID
				Union
			Select x.ShipID,x.ShipDate,d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.State='X'
				Group By x.ShipID,x.ShipDate,d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=2
		Update [pur].[Devolutions] Set ShipID=z.ShipID,ShipDate=z.ShipDate
			From [pur].[Devolutions] y,
			(Select d.ShipID,d.ShipDate,b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.State='X'
				Group By d.ShipID,d.ShipDate,b.SendID
				Union
			Select x.ShipID,x.ShipDate,d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and c.State='X'
				Group By x.ShipID,x.ShipDate,d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=3
		Update [sto].[Destructions] Set ShipID=z.ShipID,ShipDate=z.ShipDate
			From [sto].[Destructions] y,
			(Select d.ShipID,d.ShipDate,b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.State='X'
				Group By d.ShipID,d.ShipDate,b.SendID
				Union
			Select x.ShipID,x.ShipDate,d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and a.State='X'
				Group By x.ShipID,x.ShipDate,d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=4
		Update [sal].[DevRejected] Set ShipID=z.ShipID,ShipDate=z.ShipDate
			From [sal].[DevRejected] y,
			(Select d.ShipID,d.ShipDate,b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.State='X'
				Group By d.ShipID,d.ShipDate,b.SendID
				Union
			Select x.ShipID,x.ShipDate,d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and a.State='X'
				Group By x.ShipID,x.ShipDate,d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=5
		Update [log].[DeliveryNotes] Set ShipID=z.ShipID,ShipDate=z.ShipDate
			From [log].[DeliveryNotes] y,
			(Select d.ShipID,d.ShipDate,b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID and a.State='X'
				Group By d.ShipID,d.ShipDate,b.SendID
				Union
			Select x.ShipID,x.ShipDate,d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID and a.State='X'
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
