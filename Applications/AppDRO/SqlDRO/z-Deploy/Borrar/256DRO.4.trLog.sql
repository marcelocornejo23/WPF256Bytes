IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdCarriers]'))
	Drop Trigger [log].[fdCarriers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fiCarriers]'))
	Drop Trigger [log].[fiCarriers]
GO

Create Trigger [log].[fiCarriers] On [log].[Carriers] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [log].[CarrierZones]
			(Name,Active,ZonDefault,CarrierID,PickupTime,UpdUser,UpdDate)
			Select 'GENERAL',1,1,CarrierID,PickupTime,CreUser,CreDate
				From Inserted
				Where CarrierID<998
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [log].[fdCarriers] On [log].[Carriers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [log].[CarrierZones] Where CarrierID In 
			(Select CarrierID From Deleted)
		Delete From [log].[DestinationsLis] Where CarrierID In 
			(Select CarrierID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdCarrierZones]'))
	Drop Trigger [log].[fdCarrierZones]
GO

Create Trigger [log].[fdCarrierZones] On [log].[CarrierZones] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [log].[CarrierZonesDetail] Where CarrierZoneID In 
			(Select CarrierZoneID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdDeliveryNotes]'))
	Drop Trigger [log].[fdDeliveryNotes]
GO

Create Trigger [log].[fdDeliveryNotes] On [log].[DeliveryNotes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [log].[DeliveryNotesDocs] Where DocID In 
			(Select DocID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fiPackagesDetail]'))
	Drop Trigger [log].[fiPackagesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdPackagesDetail]'))
	Drop Trigger [log].[fdPackagesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fuPackagesBoxes]'))
	Drop Trigger [log].[fuPackagesBoxes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fiPackages]'))
	Drop Trigger [log].[fiPackages]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdPackages]'))
	Drop Trigger [log].[fdPackages]
GO

Create Trigger [log].[fdPackages] On [log].[Packages] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [log].[PreShipments]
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

Create Trigger [log].[fiPackages] On [log].[Packages] For Insert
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

Create Trigger [log].[fiPackagesDetail] On [log].[PackagesDetail] For Insert As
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
		Update [pur].[Devolutions] Set PackID=z.PackID
			From [pur].[Devolutions] y,
			(Select a.SendID,a.PackID From Inserted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=3
		Update [sto].[Destructions] Set PackID=z.PackID
			From [sto].[Destructions] y,
			(Select a.SendID,a.PackID From Inserted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=4
		Update [sal].[DevRejected] Set PackID=z.PackID
			From [sal].[DevRejected] y,
			(Select a.SendID,a.PackID From Inserted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.DocID=z.SendID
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

Create Trigger [log].[fdPackagesDetail] On [log].[PackagesDetail] For Delete As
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
		Update [pur].[Devolutions] Set PackID=0
			From [pur].[Devolutions] y,
			(Select a.SendID From Deleted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=3
		Update [sto].[Destructions] Set PackID=0
			From [sto].[Destructions] y,
			(Select a.SendID From Deleted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.DocID=z.SendID
		Set @ShipTypeID=4
		Update [sal].[DevRejected] Set PackID=0
			From [sal].[DevRejected] y,
			(Select a.SendID From Deleted a
				Left Outer Join [log].[Packages] b On a.PackID=b.PackID
				Where b.ShipTypeID=@ShipTypeID) z
			Where y.DocID=z.SendID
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

Create Trigger [log].[fuPackagesBoxes] On [log].[PackagesBoxes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(ShipID)
			Update [log].[Packages]
				Set State=case when z.BoxDes=0 then ' ' when z.BoxDes=y.Boxes then 'X'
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fiPreDispatchsBoxes]'))
	Drop Trigger [log].[fiPreDispatchsBoxes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[log].[fdPreDispatchsBoxes]'))
	Drop Trigger [log].[fdPreDispatchsBoxes]
GO

Create Trigger [log].[fiPreDispatchsBoxes] On [log].[PreDispatchsBoxes] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [log].[PackagesBoxes]
			Set ShipID=z.ShipID
			From [log].[PackagesBoxes] y,
			(Select ShipID=PackID,SendID,BoxNum
				From Inserted) z
			Where y.PackID=z.SendID and y.BoxNum=z.BoxNum
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [log].[fdPreDispatchsBoxes] On [log].[PreDispatchsBoxes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [log].[PackagesBoxes]
			Set ShipID=0
			From [log].[PackagesBoxes] y,
			(Select SendID,BoxNum
				From Deleted) z
			Where y.PackID=z.SendID and y.BoxNum=z.BoxNum
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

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




