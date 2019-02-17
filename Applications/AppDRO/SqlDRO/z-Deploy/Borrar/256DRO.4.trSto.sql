IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiAdjustmentsNegCancel]'))
	Drop Trigger [sto].[fiAdjustmentsNegCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsNegCancel]'))
	Drop Trigger [sto].[fdAdjustmentsNegCancel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsNeg]'))
	Drop Trigger [sto].[fdAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuAdjustmentsNeg]'))
	Drop Trigger [sto].[fuAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiAdjustmentsNegDetail]'))
	Drop Trigger [sto].[fiAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsNegDetail]'))
	Drop Trigger [sto].[fdAdjustmentsNegDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuAdjustmentsNegDetail]'))
	Drop Trigger [sto].[fuAdjustmentsNegDetail]
GO

Create Trigger [sto].[fdAdjustmentsNeg] On [sto].[AdjustmentsNeg] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[AdjustmentsNegCancel] 
			Where DocID In (Select DocID From Deleted)
		Delete From [sto].[AdjustmentsNegDetail] 
			Where DocID In (Select DocID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuAdjustmentsNeg] On [sto].[AdjustmentsNeg] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='AN' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fiAdjustmentsNegDetail] On [sto].[AdjustmentsNegDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.QtyNeg*-1
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,a.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,DateAdd(s,1,a.CreDate),i.QtyNeg
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,a.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNeg] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdAdjustmentsNegDetail] On [sto].[AdjustmentsNegDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	a.DocID,a.ProductID,a.BatchID,a.WareHID,a.SerialID
				From Deleted a) z
			Where y.Doc='AN' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.WareHID=z.WareHID
				and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuAdjustmentsNegDetail] On [sto].[AdjustmentsNegDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyPos)
			Begin
				Update [sto].[AdjustmentsNeg] 
					Set StdID=z.StdID
					From [sto].[AdjustmentsNeg] y,
					(Select DocID,StdID=case when sum(QtyNeg)>sum(QtyPos) then ' ' else 'X' end
						From [sto].[AdjustmentsNegDetail] 
						Where DocID In (Select DocID From Inserted Group By DocID)
						Group By DocID) z
					Where y.DocID=z.DocID and y.StdID<>'A'
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fiAdjustmentsNegCancel] On [sto].[AdjustmentsNegCancel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[AdjustmentsNegDetail]
			Set QtyPos=y.QtyPos+z.Quantity
			From [sto].[AdjustmentsNegDetail] y,Inserted z
			Where y.DocID=z.OrdID and y.PackID=z.PackID 
				and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdAdjustmentsNegCancel] On [sto].[AdjustmentsNegCancel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[AdjustmentsNegDetail]
			Set QtyPos=y.QtyPos-z.Quantity
			From [sto].[AdjustmentsNegDetail] y,Deleted z
			Where y.DocID=z.OrdID and y.PackID=z.PackID
				and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID and y.SerialID=z.SerialID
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
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsPos]'))
	Drop Trigger [sto].[fdAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuAdjustmentsPos]'))
	Drop Trigger [sto].[fuAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiAdjustmentsPosDetail]'))
	Drop Trigger [sto].[fiAdjustmentsPosDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdAdjustmentsPosDetail]'))
	Drop Trigger [sto].[fdAdjustmentsPosDetail]
GO

Create Trigger [sto].[fdAdjustmentsPos] On [sto].[AdjustmentsPos] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[AdjustmentsPosDetail] 
			Where DocID In (Select DocID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuAdjustmentsPos] On [sto].[AdjustmentsPos] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='AP' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fiAdjustmentsPosDetail] On [sto].[AdjustmentsPosDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.Quantity*-1
				From Inserted i
				Left Outer Join [sto].[AdjustmentsPos] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1
				From Inserted i
				Left Outer Join [sto].[AdjustmentsPos] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,a.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,DateAdd(s,1,a.CreDate),i.Quantity
				From Inserted i
				Left Outer Join [sto].[AdjustmentsPos] a On i.DocID=a.DocID
				Left Outer Join [sto].[AdjustmentsNegDetail] b On
					i.ProductID=b.ProductID 
					and i.BatchID=b.BatchID
					and i.SerialID=b.SerialID
					and i.Quantity<=b.QtyNeg-b.QtyPos
		Insert Into [sto].[AdjustmentsNegCancel] 
			(OrdID,Doc,DocID,PackID,ProductID,BatchID,SerialID,Quantity)
			Select a.DocID,'AP',i.DocID,i.PackID,i.ProductID,i.BatchID,i.SerialID,i.Quantity
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNegDetail] a On i.PackID=a.PackID
					and i.ProductID=a.ProductID 
					and i.PackID=a.PackID
					and i.BatchID=a.BatchID
					and i.SerialID=a.SerialID
					and i.Quantity<=a.QtyNeg-a.QtyPos
				Where a.DocID Is Not Null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdAdjustmentsPosDetail] On [sto].[AdjustmentsPosDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.WareHID,d.SerialID
				From Deleted d) z
			Where y.Doc='AP' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.WareHID=z.WareHID
				and y.SerialID=z.SerialID
		Delete From [sto].[AdjustmentsNegCancel] 
			From [sto].[AdjustmentsNegCancel] y,
			(Select	d.DocID,d.PackID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d
				Group By d.DocID,d.PackID,d.ProductID,d.BatchID,d.SerialID) z
			Where y.Doc='AP' and y.DocID=z.DocID 
				and y.PackID=z.PackID
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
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
	WHERE object_id = OBJECT_ID(N'[sto].[fdDesOrders]'))
	Drop Trigger [sto].[fdDesOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuDesOrders]'))
	Drop Trigger [sto].[fuDesOrders]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiDesOrdersDetail]'))
	Drop Trigger [sto].[fiDesOrdersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdDesOrdersDetail]'))
	Drop Trigger [sto].[fdDesOrdersDetail]
GO

Create Trigger [sto].[fdDesOrders] On [sto].[DesOrders] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[DesOrdersDetail] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuDesOrders] On [sto].[DesOrders] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='OT' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fiDesOrdersDetail] On [sto].[DesOrdersDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.QtyRet*-1
				From Inserted i
				Left Outer Join [sto].[DesOrders] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1
				From Inserted i
				Left Outer Join [sto].[DesOrders] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,a.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,DateAdd(s,1,a.CreDate),i.QtyRet
				From Inserted i
				Left Outer Join [sto].[DesOrders] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,a.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem
				From Inserted i
				Left Outer Join [sto].[DesOrders] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [pur].[DevOrdersCancel] 
			(OrdID,Doc,DocID,ProductID,BatchID,SerialID,Quantity)
			Select i.OrdID,'OT',i.DocID,i.ProductID,i.BatchID,i.SerialID,i.QtyRet
				From Inserted i
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdDesOrdersDetail] On [sto].[DesOrdersDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	a.DocID,a.ProductID,a.BatchID,a.WareHID,a.SerialID
				From Deleted a) z
			Where y.Doc='OT' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.WareHID=z.WareHID
				and y.SerialID=z.SerialID
		Delete From [pur].[DevOrdersCancel] 
			From [pur].[DevOrdersCancel] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d
				Group By d.DocID,d.ProductID,d.BatchID,d.SerialID) z
			Where y.Doc='OT' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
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
	WHERE object_id = OBJECT_ID(N'[sto].[fdDestructions]'))
	Drop Trigger [sto].[fdDestructions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuDestructions]'))
	Drop Trigger [sto].[fuDestructions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiDestructionsDetail]'))
	Drop Trigger [sto].[fiDestructionsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdDestructionsDetail]'))
	Drop Trigger [sto].[fdDestructionsDetail]
GO

Create Trigger [sto].[fdDestructions] On [sto].[Destructions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[DestructionsDetail] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuDestructions] On [sto].[Destructions] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='DE' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fiDestructionsDetail] On [sto].[DestructionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity,SNTInf)
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.Quantity*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Destructions] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Destructions] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Update [sto].[DesOrdersDetail]
			Set QtyDes=y.QtyDes+z.Quantity
			From [sto].[DesOrdersDetail] y,
			(Select OrdID,ProductID,BatchID,WareHID,SerialID,Quantity
				From Inserted) z
			Where y.DocID=z.OrdID
				and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID
				and y.WareHID=z.WareHID
				and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdDestructionsDetail] On [sto].[DestructionsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.WareHID,d.SerialID
				From Deleted d) z
			Where y.Doc='DE' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.WareHID=z.WareHID
				and y.SerialID=z.SerialID
		Update [sto].[DesOrdersDetail]
			Set QtyDes=y.QtyDes-z.Quantity
			From [sto].[DesOrdersDetail] y,
			(Select OrdID,ProductID,BatchID,WareHID,SerialID,Quantity
				From Deleted) z
			Where y.DocID=z.OrdID
				and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID
				and y.WareHID=z.WareHID
				and y.SerialID=z.SerialID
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
	WHERE object_id = OBJECT_ID(N'[sto].[fdInventories]'))
	Drop Trigger [sto].[fdInventories]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuInventories]'))
	Drop Trigger [sto].[fuInventories]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiInventoriesDetail]'))
	Drop Trigger [sto].[fiInventoriesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdInventoriesDetail]'))
	Drop Trigger [sto].[fdInventoriesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuInventoriesDetail]'))
	Drop Trigger [sto].[fuInventoriesDetail]
GO


Create Trigger [sto].[fdInventories] On [sto].[Inventories] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[InventoriesDetail] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuInventories] On [sto].[Inventories] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='IN' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fiInventoriesDetail] On [sto].[InventoriesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WareHID tinyint=1 -- CONTROL DE INGRESO
		Insert Into [sto].[Movements]
			(StockID,WareHID,ProductID,BatchID,SerialID,Doc,DocID,Quantity,UpdDate,SNTInf)
			Select a.StockID,@WareHID,
				i.ProductID,i.BatchID,0,a.DocTyp,i.DocID,i.QtyInv,a.CreDate,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Inventories] a On i.DocID=a.DocID
				Where a.StdID<>'R'
		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case when sum(a.QtyInv)>sum(case 
					when b.Serialized=1 then a.QtySer else a.QtyInv end)
				then ' ' else 'X' end
				From [sto].[InventoriesDetail] a
				Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
				Where a.DocID In (Select DocID From Inserted)
				Group By a.DocID) z
			Where y.DocID=z.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdInventoriesDetail] On [sto].[InventoriesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	DocID,ProductID,BatchID	From Deleted) z
			Where y.Doc='IN' and y.DocID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	DocID,ProductID,BatchID	From Deleted) z
			Where y.Ing='IN' and y.IngID=z.DocID and 
				y.ProductID=z.ProductID	and y.BatchID=z.BatchID

		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case when sum(a.QtyInv)>sum(case 
				when b.Serialized=1 then a.QtySer else a.QtyInv end)
				then ' ' else 'X' end
				From [sto].[InventoriesDetail] a
				Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
				Where a.DocID In (Select DocID From Deleted)
				Group By a.DocID) z
			Where y.DocID=z.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuInventoriesDetail] On [sto].[InventoriesDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyInv)
			Begin
				Update [sto].[Movements]
					Set Quantity=z.QtyInv
					From [sto].[Movements] y,
					(Select	Doc='IN',DocID,ProductID,BatchID,QtyInv
						From Inserted Where QtyInv>QtySer) z
					Where y.Doc=z.Doc and y.DocID=z.DocID
						and y.ProductID=z.ProductID
						and y.BatchID=z.BatchID
			End

		If UpDate(Controlled)
			Begin
				Delete From [sto].[Movements] 
					From [sto].[Movements] y,
					(Select	DocID,ProductID,BatchID
						From Inserted 
						Where Controlled=0
						Group By DocID,ProductID,BatchID) z
					Where y.Doc='CI' and y.DocID=z.DocID and 
						y.ProductID=z.ProductID	and y.BatchID=z.BatchID
				Declare @WStoCon tinyint=01 -- CONTROL DE INGRESO
				Declare @WStoRet tinyint=14 -- INGRESO RETENIDO
				Declare @WStoEti tinyint=02	-- ETIQUETADO
				Declare @WStoSer tinyint=03 -- SERIALIZADO
				Declare @WStoMan tinyint=07 -- DISTRIBUCION
				Insert Into [sto].[Movements]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf,Ing,IngID,WareHID)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyInv*-1,i.ConDate,i.SNTInf,'IN',i.DocID,@WStoCon
						From Inserted i 
						Left Outer Join [sto].[Inventories] a On i.DocID=a.DocID
						Where i.Controlled=1
				Insert Into [sto].[Movements]
					(StockID,ProductID,BatchID,Doc,DocID,Quantity,UpdDate,SNTInf,Ing,IngID,WareHID)
					Select a.StockID,i.ProductID,i.BatchID,'CI',
						i.DocID,i.QtyInv,DateAdd(s,1,i.ConDate),i.SNTInf,'IN',i.DocID,
						case when i.Retained=1 then @WStoRet
							when i.Labelled=1 then @WStoEti
							when i.Serialized=1 then @WStoSer else @WStoMan end
						From Inserted i 
						Left Outer Join [sto].[Inventories] a On i.DocID=a.DocID
						Where i.Controlled=1
			End

		Update [sto].[Inventories]
			Set StdID=z.StdID
			From [sto].[Inventories] y,
			(Select a.DocID,StdID=case when sum(a.QtyInv)>sum(case 
 					when b.Serialized=1 then a.QtySer else a.QtyInv end)
				then ' ' else 'X' end
				From [sto].[InventoriesDetail] a
				Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
				Where a.DocID In (Select DocID From Inserted)
				Group By a.DocID) z
			Where y.DocID=z.DocID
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
	WHERE object_id = OBJECT_ID(N'[sto].[fdLosses]'))
	Drop Trigger [sto].[fdLosses]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuLosses]'))
	Drop Trigger [sto].[fuLosses]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiLossesDetail]'))
	Drop Trigger [sto].[fiLossesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdLossesDetail]'))
	Drop Trigger [sto].[fdLossesDetail]
GO

Create Trigger [sto].[fdLosses] On [sto].[Losses] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[LossesDetail] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuLosses] On [sto].[Losses] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='PE' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fiLossesDetail] On [sto].[LossesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity,SNTInf)
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.Quantity*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Losses] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1,i.SNTInf
				From Inserted i
				Left Outer Join [sto].[Losses] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[AdjustmentsNegCancel] 
			(OrdID,Doc,DocID,PackID,ProductID,BatchID,SerialID,Quantity)
			Select a.DocID,'PE',i.DocID,i.PackID,i.ProductID,i.BatchID,i.SerialID,i.Quantity
				From Inserted i
				Left Outer Join [sto].[AdjustmentsNegDetail] a On i.PackID=a.PackID
					and i.ProductID=a.ProductID 
					and i.BatchID=a.BatchID
					and i.SerialID=a.SerialID
					and i.Quantity<=a.QtyNeg-a.QtyPos
				Where a.DocID Is Not Null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdLossesDetail] On [sto].[LossesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.WareHID,d.SerialID
				From Deleted d) z
			Where y.Doc='PE' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.WareHID=z.WareHID
				and y.SerialID=z.SerialID
		Delete From [sto].[AdjustmentsNegCancel] 
			From [sto].[AdjustmentsNegCancel] y,
			(Select	d.DocID,d.PackID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d
				Group By d.DocID,d.PackID,d.ProductID,d.BatchID,d.SerialID) z
			Where y.Doc='PE' and y.DocID=z.DocID 
				and y.PackID=z.PackID
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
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
	WHERE object_id = OBJECT_ID(N'[sto].[fiMovements]'))
	Drop Trigger [sto].[fiMovements]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdMovements]'))
	Drop Trigger [sto].[fdMovements]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuMovements]'))
	Drop Trigger [sto].[fuMovements]
GO

Create Trigger [sto].[fiMovements] On [sto].[Movements] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductBatchs]
			Set Units=y.Units+z.Units,WStoCon=y.WStoCon+z.WStoCon,
				WStoEti=y.WStoEti+z.WStoEti,WStoSer=y.WStoSer+z.WStoSer,
				WStoSnt=y.WStoSnt+z.WStoSnt,WStoRep=y.WStoRep+z.WStoRep,
				WStoRev=y.WStoRev+z.WStoRev,WStoAut=y.WStoAut+z.WStoAut,
				WRetDev=y.WRetDev+z.WRetDev,WRetSnv=y.WRetSnv+z.WRetSnv,
				WRetDec=y.WRetDec+z.WRetDec,WRetDes=y.WRetDes+z.WRetDes,
				WRetFal=y.WRetFal+z.WRetFal,WRetIng=y.WRetIng+z.WRetIng,
				WRetRdv=y.WRetRdv+z.WRetRdv,WRetSnt=y.WRetSnt+z.WRetSnt
			From [sto].[ProductBatchs] y,
			(Select StockID,ProductID,BatchID,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From (Select i.StockID,i.ProductID,i.BatchID,Units=sum(i.Quantity),
					WStoCon=case when i.WareHID=01 then sum(i.Quantity) else 0 end,
					WStoEti=case when i.WareHID=02 then sum(i.Quantity) else 0 end,
					WStoSer=case when i.WareHID=03 then sum(i.Quantity) else 0 end,
					WStoSnt=case when i.WareHID=04 then sum(i.Quantity) else 0 end,
					WStoRep=case when i.WareHID=05 then sum(i.Quantity) else 0 end,
					WStoRev=case when i.WareHID=06 then sum(i.Quantity) else 0 end,
					WStoAut=case when i.WareHID=08 then sum(i.Quantity) else 0 end,
					WRetDev=case when i.WareHID=09 then sum(i.Quantity) else 0 end,
					WRetSnv=case when i.WareHID=10 then sum(i.Quantity) else 0 end,
					WRetDec=case when i.WareHID=11 then sum(i.Quantity) else 0 end,
					WRetDes=case when i.WareHID=12 then sum(i.Quantity) else 0 end,
					WRetFal=case when i.WareHID=13 then sum(i.Quantity) else 0 end,
					WRetIng=case when i.WareHID=14 then sum(i.Quantity) else 0 end,
					WRetRdv=case when i.WareHID=15 then sum(i.Quantity) else 0 end,
					WRetSnt=case when i.WareHID=16 then sum(i.Quantity) else 0 end
					From Inserted i
					Group By i.StockID,i.WareHID,i.ProductID,i.BatchID) x
				Group By StockID,ProductID,BatchID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID		
				and y.BatchID=z.BatchID
		Insert Into [sto].[ProductBatchs] 
			(stockid,productid,batchid,batch,expdate,
				units,wstocon,wstoeti,wstoser,
				wstosnt,wstorep,wstorev,wstoaut,
				wretdev,wretsnv,wretdec,wretdes,
				wretfal,wreting,wretrdv,wretsnt)
			Select StockID,ProductID,BatchID,Batch,ExpDate,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From (Select i.stockid,i.productid,i.batchid,b.batch,
						ExpDate=Convert(varchar(4),b.VtoDate,12),Units=sum(i.Quantity),
						WStoCon=case when i.WareHID=01 then sum(i.Quantity) else 0 end,
						WStoEti=case when i.WareHID=02 then sum(i.Quantity) else 0 end,
						WStoSer=case when i.WareHID=03 then sum(i.Quantity) else 0 end,
						WStoSnt=case when i.WareHID=04 then sum(i.Quantity) else 0 end,
						WStoRep=case when i.WareHID=05 then sum(i.Quantity) else 0 end,
						WStoRev=case when i.WareHID=06 then sum(i.Quantity) else 0 end,
						WStoAut=case when i.WareHID=08 then sum(i.Quantity) else 0 end,
						WRetDev=case when i.WareHID=09 then sum(i.Quantity) else 0 end,
						WRetSnv=case when i.WareHID=10 then sum(i.Quantity) else 0 end,
						WRetDec=case when i.WareHID=11 then sum(i.Quantity) else 0 end,
						WRetDes=case when i.WareHID=12 then sum(i.Quantity) else 0 end,
						WRetFal=case when i.WareHID=13 then sum(i.Quantity) else 0 end,
						WRetIng=case when i.WareHID=14 then sum(i.Quantity) else 0 end,
						WRetRdv=case when i.WareHID=15 then sum(i.Quantity) else 0 end,
						WRetSnt=case when i.WareHID=16 then sum(i.Quantity) else 0 end
						From Inserted i
						Left Outer Join [pro].[Batchs] b On i.batchid=b.batchid
						Left Outer Join [sto].[ProductBatchs] p On i.stockid=p.stockid and 
							i.productid=p.productid and i.batchid=p.batchid
						Where p.stockid is null
						Group By i.stockid,i.warehid,i.productid,i.batchid,
							b.batch,Convert(varchar(4),b.VtoDate,12)) x
				Group By StockID,ProductID,BatchID,Batch,ExpDate
		Update [pro].[ProdSerials]
			Set WareHID=z.WareHID,Active=z.Active
			From [pro].[ProdSerials] y,
			(Select SerialID,WareHID,
				Active=case when Quantity>0 then 1 else 0 end
				From [sto].[Movements] 
					Where SerialID in (Select SerialID From Inserted) 
						and Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121) In 	
						(Select Max(Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121)) 
						From [sto].[Movements] 
						Where SerialID in (Select SerialID From Inserted)
						Group By SerialID)) z
			Where y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdMovements] On [sto].[Movements] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductBatchs]
			Set Units=y.Units-z.Units,WStoCon=y.WStoCon-z.WStoCon,
				WStoEti=y.WStoEti-z.WStoEti,WStoSer=y.WStoSer-z.WStoSer,
				WStoSnt=y.WStoSnt-z.WStoSnt,WStoRep=y.WStoRep-z.WStoRep,
				WStoRev=y.WStoRev-z.WStoRev,WStoAut=y.WStoAut-z.WStoAut,
				WRetDev=y.WRetDev-z.WRetDev,WRetSnv=y.WRetSnv-z.WRetSnv,
				WRetDec=y.WRetDec-z.WRetDec,WRetDes=y.WRetDes-z.WRetDes,
				WRetFal=y.WRetFal-z.WRetFal,WRetIng=y.WRetIng-z.WRetIng,
				WRetRdv=y.WRetRdv-z.WRetRdv,WRetSnt=y.WRetSnt-z.WRetSnt
			From [sto].[ProductBatchs] y,
			(Select StockID,ProductID,BatchID,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From (Select d.StockID,d.ProductID,d.BatchID,Units=sum(d.Quantity),
					WStoCon=case when d.WareHID=01 then sum(d.Quantity) else 0 end,
					WStoEti=case when d.WareHID=02 then sum(d.Quantity) else 0 end,
					WStoSer=case when d.WareHID=03 then sum(d.Quantity) else 0 end,
					WStoSnt=case when d.WareHID=04 then sum(d.Quantity) else 0 end,
					WStoRep=case when d.WareHID=05 then sum(d.Quantity) else 0 end,
					WStoRev=case when d.WareHID=06 then sum(d.Quantity) else 0 end,
					WStoAut=case when d.WareHID=08 then sum(d.Quantity) else 0 end,
					WRetDev=case when d.WareHID=09 then sum(d.Quantity) else 0 end,
					WRetSnv=case when d.WareHID=10 then sum(d.Quantity) else 0 end,
					WRetDec=case when d.WareHID=11 then sum(d.Quantity) else 0 end,
					WRetDes=case when d.WareHID=12 then sum(d.Quantity) else 0 end,
					WRetFal=case when d.WareHID=13 then sum(d.Quantity) else 0 end,
					WRetIng=case when d.WareHID=14 then sum(d.Quantity) else 0 end,
					WRetRdv=case when d.WareHID=15 then sum(d.Quantity) else 0 end,
					WRetSnt=case when d.WareHID=16 then sum(d.Quantity) else 0 end
					From Deleted d
					Group By d.StockID,d.WareHID,d.ProductID,d.BatchID) x
				Group By StockID,ProductID,BatchID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID		
				and y.BatchID=z.BatchID
		Update [pro].[ProdSerials]
			Set WareHID=z.WareHID,Active=z.Active
			From [pro].[ProdSerials] y,
			(Select SerialID,WareHID,
				Active=case when Quantity>0 then 1 else 0 end
				From [sto].[Movements] 
					Where SerialID in (Select SerialID From Deleted) 
						and Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121) In 	
						(Select Max(Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121)) 
						From [sto].[Movements] 
						Where SerialID in (Select SerialID From Deleted)
						Group By SerialID)) z
			Where y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuMovements] On [sto].[Movements] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductBatchs]
			Set Units=y.Units+z.Units,WStoCon=y.WStoCon+z.WStoCon,
				WStoEti=y.WStoEti+z.WStoEti,WStoSer=y.WStoSer+z.WStoSer,
				WStoSnt=y.WStoSnt+z.WStoSnt,WStoRep=y.WStoRep+z.WStoRep,
				WStoRev=y.WStoRev+z.WStoRev,WStoAut=y.WStoAut+z.WStoAut,
				WRetDev=y.WRetDev+z.WRetDev,WRetSnv=y.WRetSnv+z.WRetSnv,
				WRetDec=y.WRetDec+z.WRetDec,WRetDes=y.WRetDes+z.WRetDes,
				WRetFal=y.WRetFal+z.WRetFal,WRetIng=y.WRetIng+z.WRetIng,
				WRetRdv=y.WRetRdv+z.WRetRdv,WRetSnt=y.WRetSnt+z.WRetSnt
			From [sto].[ProductBatchs] y,
			(Select StockID,ProductID,BatchID,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From (Select i.StockID,i.ProductID,i.BatchID,Units=sum(i.Quantity-d.Quantity),
					WStoCon=case when i.WareHID=01 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoEti=case when i.WareHID=02 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoSer=case when i.WareHID=03 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoSnt=case when i.WareHID=04 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoRep=case when i.WareHID=05 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoRev=case when i.WareHID=06 then sum(i.Quantity-d.Quantity) else 0 end,
					WStoAut=case when i.WareHID=08 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetDev=case when i.WareHID=09 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetSnv=case when i.WareHID=10 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetDec=case when i.WareHID=11 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetDes=case when i.WareHID=12 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetFal=case when i.WareHID=13 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetIng=case when i.WareHID=14 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetRdv=case when i.WareHID=15 then sum(i.Quantity-d.Quantity) else 0 end,
					WRetSnt=case when i.WareHID=16 then sum(i.Quantity-d.Quantity) else 0 end
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.WareHID=d.WareHID
						and i.ProductID=d.ProductID
						and i.BatchID=d.BatchID
					Group By i.StockID,i.WareHID,i.ProductID,i.BatchID) x
				Group By StockID,ProductID,BatchID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID		
				and y.BatchID=z.BatchID			
		Update [pro].[ProdSerials]
			Set WareHID=z.WareHID,Active=z.Active
			From [pro].[ProdSerials] y,
			(Select SerialID,WareHID,
				Active=case when Quantity>0 then 1 else 0 end
				From [sto].[Movements] 
					Where SerialID in (Select SerialID From Inserted) 
						and Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121) In 	
						(Select Max(Convert(varchar(20),SerialID)+Convert(varchar,UpdDate,121)) 
						From [sto].[Movements] 
						Where SerialID in (Select SerialID From Inserted)
						Group By SerialID)) z
			Where y.SerialID=z.SerialID							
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
	WHERE object_id = OBJECT_ID(N'[sto].[fiProdExpBatchs]'))
	Drop Trigger [sto].[fiProdExpBatchs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdProdExpBatchs]'))
	Drop Trigger [sto].[fdProdExpBatchs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuProdExpBatchs]'))
	Drop Trigger [sto].[fuProdExpBatchs]
GO

Create Trigger [sto].[fiProdExpBatchs] On [sto].[ProdExpBatchs] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock]
			Set Units=y.Units+z.Units,WStoAut=y.WStoAut+z.WStoAut,
				WStoCon=y.WStoCon+z.WStoCon,WStoEti=y.WStoEti+z.WStoEti,
				WStoSer=y.WStoSer+z.WStoSer,WStoSnt=y.WStoSnt+z.WStoSnt,
				WStoRep=y.WStoRep+z.WStoRep,WStoRev=y.WStoRev+z.WStoRev,
				WRetDev=y.WRetDev+z.WRetDev,WRetSnv=y.WRetSnv+z.WRetSnv,
				WRetDec=y.WRetDec+z.WRetDec,WRetDes=y.WRetDes+z.WRetDes,
				WRetFal=y.WRetFal+z.WRetFal,WRetIng=y.WRetIng+z.WRetIng,
				WRetRdv=y.WRetRdv+z.WRetRdv,WRetSnt=y.WRetSnt+z.WRetSnt,
				QtySAdj=y.QtySAdj+z.QtySAdj,
				QtySRes=y.QtySRes+z.QtySRes,QtySSeg=y.QtySSeg+z.QtySSeg,
				QtyPMan=y.QtyPMan+z.QtyPMan,QtyPAut=y.QtyPAut+z.QtyPAut
			From [sto].[ProductStock] y,
			(Select i.StockID,i.ProductID,
				Units=sum(i.Units),WStoAut=sum(i.WStoAut),
				WStoCon=sum(i.WStoCon),WStoEti=sum(i.WStoEti),
				WStoSer=sum(i.WStoSer),WStoSnt=sum(i.WStoSnt),
				WStoRep=sum(i.WStoRep),WStoRev=sum(i.WStoRev),
				WRetDev=sum(i.WRetDev),WRetSnv=sum(i.WRetSnv),
				WRetDec=sum(i.WRetDec),WRetDes=sum(i.WRetDes),
				WRetFal=sum(i.WRetFal),WRetIng=sum(i.WRetIng),
				WRetRdv=sum(i.WRetRdv),WRetSnt=sum(i.WRetSnt),
				QtySAdj=sum(i.QtySAdj),
				QtySRes=sum(i.QtySRes),QtySSeg=sum(i.QtySSeg),
				QtyPMan=sum(i.QtyPMan),QtyPAut=sum(i.QtyPAut)
				From Inserted i
				Group By i.StockID,i.ProductID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
		Insert Into [sto].[ProductStock] 
			(stockid,productid,
				units,wstocon,wstoeti,wstoser,
				wstosnt,wstorep,wstorev,wstoaut,
				wretdev,wretsnv,wretdec,wretdes,
				wretfal,wreting,wretrdv,wretsnt)
			Select i.StockID,i.ProductID,
				Units=sum(i.Units),WStoCon=sum(i.WStoCon),
				WStoEti=sum(i.WStoEti),WStoSer=sum(i.WStoSer),
				WStoSnt=sum(i.WStoSnt),WStoRep=sum(i.WStoRep),
				WStoRev=sum(i.WStoRev),WStoAut=sum(i.WStoAut),
				WRetDev=sum(i.WRetDev),WRetSnv=sum(i.WRetSnv),
				WRetDec=sum(i.WRetDec),WRetDes=sum(i.WRetDes),
				WRetFal=sum(i.WRetFal),WRetIng=sum(i.WRetIng),
				WRetRdv=sum(i.WRetRdv),WRetSnt=sum(i.WRetSnt)
				From Inserted i
				Left Outer Join [sto].[ProductStock] p On
					i.StockID=p.StockID and i.ProductID=p.ProductID
				Where p.StockID is null
				Group By i.StockID,i.ProductID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdProdExpBatchs] On [sto].[ProdExpBatchs] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProductStock]
			Set Units=y.Units-z.Units,WStoAut=y.WStoAut-z.WStoAut,
				WStoCon=y.WStoCon-z.WStoCon,WStoEti=y.WStoEti-z.WStoEti,
				WStoSer=y.WStoSer-z.WStoSer,WStoSnt=y.WStoSnt-z.WStoSnt,
				WStoRep=y.WStoRep-z.WStoRep,WStoRev=y.WStoRev-z.WStoRev,
				WRetDev=y.WRetDev-z.WRetDev,WRetSnv=y.WRetSnv-z.WRetSnv,
				WRetDec=y.WRetDec-z.WRetDec,WRetDes=y.WRetDes-z.WRetDes,
				WRetFal=y.WRetFal-z.WRetFal,WRetIng=y.WRetIng-z.WRetIng,
				WRetRdv=y.WRetRdv-z.WRetRdv,WRetSnt=y.WRetSnt-z.WRetSnt,
				QtySAdj=y.QtySAdj-z.QtySAdj,
				QtySRes=y.QtySRes-z.QtySRes,QtySSeg=y.QtySSeg-z.QtySSeg,
				QtyPMan=y.QtyPMan+z.QtyPMan,QtyPAut=y.QtyPAut-z.QtyPAut
			From [sto].[ProductStock] y,
			(Select d.StockID,d.ProductID,
				Units=sum(d.Units),WStoAut=sum(d.WStoAut),
				WStoCon=sum(d.WStoCon),WStoEti=sum(d.WStoEti),
				WStoSer=sum(d.WStoSer),WStoSnt=sum(d.WStoSnt),
				WStoRep=sum(d.WStoRep),WStoRev=sum(d.WStoRev),
				WRetDev=sum(d.WRetDev),WRetSnv=sum(d.WRetSnv),
				WRetDec=sum(d.WRetDec),WRetDes=sum(d.WRetDes),
				WRetFal=sum(d.WRetFal),WRetIng=sum(d.WRetIng),
				WRetRdv=sum(d.WRetRdv),WRetSnt=sum(d.WRetSnt),
				QtySAdj=sum(d.QtySAdj),
				QtySRes=sum(d.QtySRes),QtySSeg=sum(d.QtySSeg),
				QtyPMan=sum(d.QtyPMan),QtyPAut=sum(d.QtyPAut)
				From Deleted d
				Group By d.StockID,d.ProductID) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuProdExpBatchs] On [sto].[ProdExpBatchs] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Units)
			Update [sto].[ProductStock]
				Set Units=y.Units+z.Units
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,Units=sum(i.Units-d.Units)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoAut)
			Update [sto].[ProductStock]
				Set WStoAut=y.WStoAut+z.WStoAut
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoAut=sum(i.WStoAut-d.WStoAut)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoCon)
			Update [sto].[ProductStock]
				Set WStoCon=y.WStoCon+z.WStoCon
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoCon=sum(i.WStoCon-d.WStoCon)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoEti)
			Update [sto].[ProductStock]
				Set WStoEti=y.WStoEti+z.WStoEti
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoEti=sum(i.WStoEti-d.WStoEti)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoSer)
			Update [sto].[ProductStock]
				Set WStoSer=y.WStoSer+z.WStoSer
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoSer=sum(i.WStoSer-d.WStoSer)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoSnt)
			Update [sto].[ProductStock]
				Set WStoSnt=y.WStoSnt+z.WStoSnt
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoSnt=sum(i.WStoSnt-d.WStoSnt)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoRep)
			Update [sto].[ProductStock]
				Set WStoRep=y.WStoRep+z.WStoRep
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoRep=sum(i.WStoRep-d.WStoRep)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WStoRev)
			Update [sto].[ProductStock]
				Set WStoRev=y.WStoRev+z.WStoRev
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WStoRev=sum(i.WStoRev-d.WStoRev)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetDev)
			Update [sto].[ProductStock]
				Set WRetDev=y.WRetDev+z.WRetDev
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetDev=sum(i.WRetDev-d.WRetDev)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetSnv)
			Update [sto].[ProductStock]
				Set WRetSnv=y.WRetSnv+z.WRetSnv
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetSnv=sum(i.WRetSnv-d.WRetSnv)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetDec)
			Update [sto].[ProductStock]
				Set WRetDec=y.WRetDec+z.WRetDec
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetDec=sum(i.WRetDec-d.WRetDec)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetDes)
			Update [sto].[ProductStock]
				Set WRetDes=y.WRetDes+z.WRetDes
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetDes=sum(i.WRetDes-d.WRetDes)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetFal)
			Update [sto].[ProductStock]
				Set WRetFal=y.WRetFal+z.WRetFal
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetFal=sum(i.WRetFal-d.WRetFal)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetIng)
			Update [sto].[ProductStock]
				Set WRetIng=y.WRetIng+z.WRetIng
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetIng=sum(i.WRetIng-d.WRetIng)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetRdv)
			Update [sto].[ProductStock]
				Set WRetRdv=y.WRetRdv+z.WRetRdv
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetRdv=sum(i.WRetRdv-d.WRetRdv)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(WRetSnt)
			Update [sto].[ProductStock]
				Set WRetSnt=y.WRetSnt+z.WRetSnt
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,WRetSnt=sum(i.WRetSnt-d.WRetSnt)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(QtySAdj)
			Update [sto].[ProductStock]
				Set QtySAdj=y.QtySAdj+z.QtySAdj
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,QtySAdj=sum(i.QtySAdj-d.QtySAdj)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(QtySRes)
			Update [sto].[ProductStock]
				Set QtySRes=y.QtySRes+z.QtySRes
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,QtySRes=sum(i.QtySRes-d.QtySRes)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(QtySSeg)
			Update [sto].[ProductStock]
				Set QtySSeg=y.QtySSeg+z.QtySSeg
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,QtySSeg=sum(i.QtySSeg-d.QtySSeg)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(QtyPMan)
			Update [sto].[ProductStock]
				Set QtyPMan=y.QtyPMan+z.QtyPMan
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,QtyPMan=sum(i.QtyPMan-d.QtyPMan)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
		If Update(QtyPAut)
			Update [sto].[ProductStock]
				Set QtyPAut=y.QtyPAut+z.QtyPAut
				From [sto].[ProductStock] y,
				(Select i.StockID,i.ProductID,QtyPAut=sum(i.QtyPAut-d.QtyPAut)
					From Inserted i
					Left Outer Join Deleted d On i.StockID=d.StockID
						and i.ProductID=d.ProductID and i.ExpDate=d.ExpDate
					Group By i.StockID,i.ProductID) z
				Where y.StockID=z.StockID and y.ProductID=z.ProductID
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
	WHERE object_id = OBJECT_ID(N'[sto].[fiProductBatchs]'))
	Drop Trigger [sto].[fiProductBatchs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdProductBatchs]'))
	Drop Trigger [sto].[fdProductBatchs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuProductBatchs]'))
	Drop Trigger [sto].[fuProductBatchs]
GO

Create Trigger [sto].[fiProductBatchs] On [sto].[ProductBatchs] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProdExpBatchs] 
			Set Units=y.Units+z.Units,WStoCon=y.WStoCon+z.WStoCon,
				WStoEti=y.WStoEti+z.WStoEti,WStoSer=y.WStoSer+z.WStoSer,
				WStoSnt=y.WStoSnt+z.WStoSnt,WStoRep=y.WStoRep+z.WStoRep,
				WStoRev=y.WStoRev+z.WStoRev,WStoAut=y.WStoAut+z.WStoAut,
				WRetDev=y.WRetDev+z.WRetDev,WRetSnv=y.WRetSnv+z.WRetSnv,
				WRetDec=y.WRetDec+z.WRetDec,WRetFal=y.WRetFal+z.WRetFal,
				WRetRdv=y.WRetRdv+z.WRetRdv,WRetSnt=y.WRetSnt+z.WRetSnt
			From [sto].[ProdExpBatchs] y,
			(Select StockID,ProductID,ExpDate,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From Inserted 
				Group By StockID,ProductID,ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
				and y.ExpDate=z.ExpDate
		Insert Into [sto].[ProdExpBatchs] 
			(stockid,productid,expdate,
				units,wstocon,wstoeti,wstoser,
				wstosnt,wstorep,wstorev,wstoaut,
				wretdev,wretsnv,wretdec,wretdes,
				wretfal,wreting,wretrdv,wretsnt)
			Select i.StockID,i.ProductID,i.ExpDate,
				Units=sum(i.Units),WStoCon=sum(i.WStoCon),
				WStoEti=sum(i.WStoEti),WStoSer=sum(i.WStoSer),
				WStoSnt=sum(i.WStoSnt),WStoRep=sum(i.WStoRep),
				WStoRev=sum(i.WStoRev),WStoAut=sum(i.WStoAut),
				WRetDev=sum(i.WRetDev),WRetSnv=sum(i.WRetSnv),
				WRetDec=sum(i.WRetDec),WRetDes=sum(i.WRetDes),
				WRetFal=sum(i.WRetFal),WRetIng=sum(i.WRetIng),
				WRetRdv=sum(i.WRetRdv),WRetSnt=sum(i.WRetSnt)
				From Inserted i
				Left Outer Join [sto].[ProdExpBatchs] p On
					i.StockID=p.StockID and i.ProductID=p.ProductID
					and i.ExpDate=p.ExpDate
				Where p.StockID is null
				Group By i.StockID,i.ProductID,i.ExpDate
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdProductBatchs] On [sto].[ProductBatchs] For Delete
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[ProdExpBatchs] 
			Set Units=y.Units-z.Units,WStoCon=y.WStoCon-z.WStoCon,
				WStoEti=y.WStoEti-z.WStoEti,WStoSer=y.WStoSer-z.WStoSer,
				WStoSnt=y.WStoSnt-z.WStoSnt,WStoRep=y.WStoRep-z.WStoRep,
				WStoRev=y.WStoRev-z.WStoRev,WStoAut=y.WStoAut-z.WStoAut,
				WRetDev=y.WRetDev-z.WRetDev,WRetSnv=y.WRetSnv-z.WRetSnv,
				WRetDec=y.WRetDec-z.WRetDec,WRetFal=y.WRetFal-z.WRetFal,
				WRetRdv=y.WRetRdv-z.WRetRdv,WRetSnt=y.WRetSnt-z.WRetSnt
			From [sto].[ProdExpBatchs] y,
			(Select StockID,ProductID,ExpDate,
				Units=sum(Units),WStoCon=sum(WStoCon),
				WStoEti=sum(WStoEti),WStoSer=sum(WStoSer),
				WStoSnt=sum(WStoSnt),WStoRep=sum(WStoRep),
				WStoRev=sum(WStoRev),WStoAut=sum(WStoAut),
				WRetDev=sum(WRetDev),WRetSnv=sum(WRetSnv),
				WRetDec=sum(WRetDec),WRetDes=sum(WRetDes),
				WRetFal=sum(WRetFal),WRetIng=sum(WRetIng),
				WRetRdv=sum(WRetRdv),WRetSnt=sum(WRetSnt)
				From Deleted 
				Group By StockID,ProductID,ExpDate) z
			Where y.StockID=z.StockID and y.ProductID=z.ProductID
				and y.ExpDate=z.ExpDate
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuProductBatchs] On [sto].[ProductBatchs] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(expdate)
			Begin
				Update [sto].[ProdExpBatchs] Set Expdate=i.expdate
					From Inserted i
					Left Outer Join Deleted d
						On i.productid=d.productid and i.batchid=d.batchid
					Left Outer Join [sto].[ProdExpBatchs] x
						On i.productid=x.productid and d.expdate=x.expdate
							and i.units=x.units
					Where i.productid=x.productid and d.expdate=x.expdate
							and i.units=x.units
			End
		If Update(Units)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set Units=y.Units+z.Units
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							Units=sum(i.Units-d.Units)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoCon)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoCon=y.WStoCon+z.WStoCon
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoCon=sum(i.WStoCon-d.WStoCon)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoEti)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoEti=y.WStoEti+z.WStoEti
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoEti=sum(i.WStoEti-d.WStoEti)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoSer)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoSer=y.WStoSer+z.WStoSer
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoSer=sum(i.WStoSer-d.WStoSer)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoSnt)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoSnt=y.WStoSnt+z.WStoSnt
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoSnt=sum(i.WStoSnt-d.WStoSnt)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoRep)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoRep=y.WStoRep+z.WStoRep
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoRep=sum(i.WStoRep-d.WStoRep)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoRev)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoRev=y.WStoRev+z.WStoRev
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoRev=sum(i.WStoRev-d.WStoRev)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WStoAut)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WStoAut=y.WStoAut+z.WStoAut
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WStoAut=sum(i.WStoAut-d.WStoAut)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetDev)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetDev=y.WRetDev+z.WRetDev
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetDev=sum(i.WRetDev-d.WRetDev)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetSnv)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetSnv=y.WRetSnv+z.WRetSnv
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetSnv=sum(i.WRetSnv-d.WRetSnv)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetDec)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetDec=y.WRetDec+z.WRetDec
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetDec=sum(i.WRetDec-d.WRetDec)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetFal)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetFal=y.WRetFal+z.WRetFal
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetFal=sum(i.WRetFal-d.WRetFal)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetRdv)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetRdv=y.WRetRdv+z.WRetRdv
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetRdv=sum(i.WRetRdv-d.WRetRdv)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
		If Update(WRetSnt)
			Begin
				Update [sto].[ProdExpBatchs] 
					Set WRetSnt=y.WRetSnt+z.WRetSnt
					From [sto].[ProdExpBatchs] y,
						(Select i.StockID,i.ProductID,i.ExpDate,
							WRetSnt=sum(i.WRetSnt-d.WRetSnt)
							From Inserted i 
							Left Outer Join Deleted d On i.StockID=d.StockID and 
								i.ProductID=d.ProductID and i.BatchID=d.BatchID
							Group By i.StockID,i.ProductID,i.ExpDate) z
					Where y.StockID=z.StockID and y.ProductID=z.ProductID 
						and y.ExpDate=z.ExpDate
			End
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
	WHERE object_id = OBJECT_ID(N'[sto].[fdTransfers]'))
	Drop Trigger [sto].[fdTransfers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fuTransfers]'))
	Drop Trigger [sto].[fuTransfers]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fiTransfersDetail]'))
	Drop Trigger [sto].[fiTransfersDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sto].[fdTransfersDetail]'))
	Drop Trigger [sto].[fdTransfersDetail]
GO

Create Trigger [sto].[fdTransfers] On [sto].[Transfers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[TransfersDetail] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fuTransfers] On [sto].[Transfers] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Movements] Where Doc='TR' and DocID In
					(Select i.DocID From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.StdID='A' and d.StdID<>'A')
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fiTransfersDetail] On [sto].[TransfersDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,i.StockID,i.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,a.CreDate,i.Quantity*-1
				From Inserted i
				Left Outer Join [sto].[Transfers] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,i.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1
				From Inserted i
				Left Outer Join [sto].[Transfers] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
		Insert Into [sto].[Movements]
			(Doc,DocID,StockID,WareHID,ProductID,BatchID,SerialID,PackID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,a.WareHID,i.ProductID,i.BatchID,
				i.SerialID,i.PackID,DateAdd(s,1,a.CreDate),i.Quantity
				From Inserted i
				Left Outer Join [sto].[Transfers] a On i.DocID=a.DocID
				Where i.PackID=0
			Union
			Select a.DocTyp,i.DocID,a.StockID,a.WareHID,i.ProductID,i.BatchID,
				b.SerialID,i.PackID,a.CreDate,c.UnitItem*-1
				From Inserted i
				Left Outer Join [sto].[Transfers] a On i.DocID=a.DocID
				Left Outer Join [pro].[ProdPackSerials] b On i.PackID=b.PackID
				Left Outer Join [pro].[ProdSerials] c On b.SerialID=c.SerialID
				Where i.PackID<>0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sto].[fdTransfersDetail] On [sto].[TransfersDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Movements] 
			From [sto].[Movements] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.WareHID,d.SerialID
				From Deleted d) z
			Where y.Doc='TR' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.WareHID=z.WareHID
				and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO



