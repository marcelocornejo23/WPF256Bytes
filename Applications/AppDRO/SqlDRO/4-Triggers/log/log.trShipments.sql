IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fiShipmentsBoxes]'))
	Drop Trigger [log].[fiShipmentsBoxes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdShipmentsBoxes]'))
	Drop Trigger [log].[fdShipmentsBoxes]
GO

Create Trigger [log].[fiShipmentsBoxes] On [log].[ShipmentsBoxes] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [log].[PackagesBoxes]
			Set ShipID=z.ShipID
			From [log].[PackagesBoxes] y,
			(Select ShipID,PackID,BoxNum
				From Inserted) z
			Where y.PackID=z.PackID and y.BoxNum=z.BoxNum

		Update [log].[Packages]
			Set CarrierID=z.CarrierID
			From [log].[Packages] y,
			(Select a.PackID,b.CarrierID
				From Inserted a
				Left Outer Join [log].[Shipments] b On a.ShipID=b.ShipID
				Left Outer Join [log].[Packages] c On a.PackID=c.PackID
				Where b.CarrierID<>c.CarrierID) z
			Where y.PackID=z.PackID 

		Declare @ShipTypeID tinyint=1
		Update [sal].[WorkOrders] Set ShipID=z.ShipID,ShipDate=z.UpdDate
			From [sal].[WorkOrders] y,
			(Select i.ShipID,s.UpdDate,b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Shipments] s On i.ShipID=s.ShipID
				Where a.ShipTypeID=@ShipTypeID
				Group By i.ShipID,s.UpdDate,b.SendID
				Union
			Select i.ShipID,s.UpdDate,d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Left Outer Join [log].[Shipments] s On i.ShipID=s.ShipID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID
				Group By i.ShipID,s.UpdDate,d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=2
		Update [pur].[Devolutions] Set ShipID=z.ShipID,ShipDate=z.UpdDate
			From [pur].[Devolutions] y,
			(Select i.ShipID,s.UpdDate,b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Shipments] s On i.ShipID=s.ShipID
				Where a.ShipTypeID=@ShipTypeID
				Group By i.ShipID,s.UpdDate,b.SendID
				Union
			Select i.ShipID,s.UpdDate,d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Left Outer Join [log].[Shipments] s On i.ShipID=s.ShipID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID
				Group By i.ShipID,s.UpdDate,d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=3
		Update [sto].[Destructions] Set ShipID=z.ShipID,ShipDate=z.UpdDate
			From [sto].[Destructions] y,
			(Select i.ShipID,s.UpdDate,b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Shipments] s On i.ShipID=s.ShipID
				Where a.ShipTypeID=@ShipTypeID
				Group By i.ShipID,s.UpdDate,b.SendID
				Union
			Select i.ShipID,s.UpdDate,d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Left Outer Join [log].[Shipments] s On i.ShipID=s.ShipID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID
				Group By i.ShipID,s.UpdDate,d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=4
		Update [sal].[DevRejected] Set ShipID=z.ShipID,ShipDate=z.UpdDate
			From [sal].[DevRejected] y,
			(Select i.ShipID,s.UpdDate,b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Shipments] s On i.ShipID=s.ShipID
				Where a.ShipTypeID=@ShipTypeID
				Group By i.ShipID,s.UpdDate,b.SendID
				Union
			Select i.ShipID,s.UpdDate,d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Left Outer Join [log].[Shipments] s On i.ShipID=s.ShipID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID
				Group By i.ShipID,s.UpdDate,d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=5
		Update [log].[DeliveryNotes] Set ShipID=z.ShipID,ShipDate=z.UpdDate
			From [log].[DeliveryNotes] y,
			(Select i.ShipID,s.UpdDate,b.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Shipments] s On i.ShipID=s.ShipID
				Where a.ShipTypeID=@ShipTypeID
				Group By i.ShipID,s.UpdDate,b.SendID
				Union
			Select i.ShipID,s.UpdDate,d.SendID From Inserted i
				Left Outer Join [log].[Packages] a On i.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Left Outer Join [log].[Shipments] s On i.ShipID=s.ShipID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID
				Group By i.ShipID,s.UpdDate,d.SendID) z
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

Create Trigger [log].[fdShipmentsBoxes] On [log].[ShipmentsBoxes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [log].[PackagesBoxes]
			Set ShipID=0
			From [log].[PackagesBoxes] y,
			(Select PackID,BoxNum
				From Deleted) z
			Where y.PackID=z.PackID and y.BoxNum=z.BoxNum

		Declare @ShipTypeID tinyint=1
		Update [sal].[WorkOrders] Set ShipID=0,ShipDate=null
			From [sal].[WorkOrders] y,
			(Select b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID
				Group By b.SendID
				Union
			Select d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID
				Group By d.SendID) z
			Where y.WorkID=z.SendID
		Set @ShipTypeID=2
		Update [pur].[Devolutions] Set ShipID=0,ShipDate=null
			From [pur].[Devolutions] y,
			(Select b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID
				Group By b.SendID
				Union
			Select d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID
				Group By d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=3
		Update [sto].[Destructions] Set ShipID=0,ShipDate=null
			From [sto].[Destructions] y,
			(Select b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID
				Group By b.SendID
				Union
			Select d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID
				Group By d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=4
		Update [sal].[DevRejected] Set ShipID=0,ShipDate=null
			From [sal].[DevRejected] y,
			(Select b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID
				Group By b.SendID
				Union
			Select d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID
				Group By d.SendID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=5
		Update [log].[DeliveryNotes] Set ShipID=0,ShipDate=null
			From [log].[DeliveryNotes] y,
			(Select b.SendID From Deleted d
				Left Outer Join [log].[Packages] a On d.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Where a.ShipTypeID=@ShipTypeID
				Group By b.SendID
				Union
			Select d.SendID From Deleted x
				Left Outer Join [log].[Packages] a On x.PackID=a.PackID
				Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
				Left Outer Join [log].[Packages] c On b.SendID=c.PackID
				Left Outer Join [log].[PackagesDetail] d On c.PackID=d.PackID
				Where a.ShipTypeID=9 and c.ShipTypeID=@ShipTypeID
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
