IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevolutions]'))
	Drop Trigger [sal].[fdDevolutions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuDevolutions]'))
	Drop Trigger [sal].[fuDevolutions]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiDevolutionsDetail]'))
	Drop Trigger [sal].[fiDevolutionsDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdDevolutionsDetail]'))
	Drop Trigger [sal].[fdDevolutionsDetail]
GO

Create Trigger [sal].[fdDevolutions] On [sal].[Devolutions] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[DevolutionsDetail] Where DocID In 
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

Create Trigger [sal].[fuDevolutions] On [sal].[Devolutions] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			Begin
				Delete From [sto].[Transactions] Where Doc='DV' and DocID In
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

Create Trigger [sal].[fiDevolutionsDetail] On [sal].[DevolutionsDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WRetDevID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetDev')
		Declare @WStoManID int=(Select WarehID From [sto].[Warehouses] Where ColName='WStoMan')
		Declare @WStoRevID int=(Select WarehID From [sto].[Warehouses] Where ColName='WStoRev')
		Declare @WRetRdvID int=(Select WarehID From [sto].[Warehouses] Where ColName='WRetRdv')
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WRetDevID,i.ProductID,i.BatchID,i.SerialID,
				a.CreDate,i.QtyDev*-1 From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyApp>0
		Insert Into [sto].[Transactions]
			(Doc,DocID,StockID,WarehID,ProductID,BatchID,SerialID,UpdDate,Quantity)
			Select a.DocTyp,i.DocID,a.StockID,@WStoManID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyApp From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyApp>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WStoRevID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyRev	From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyRev>0
			Union
			Select a.DocTyp,i.DocID,a.StockID,@WRetRdvID,i.ProductID,i.BatchID,i.SerialID,
				DateAdd(s,1,a.CreDate),i.QtyRdv	From Inserted i 
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
				Where i.QtyRdv>0
		Insert Into [sal].[DevOrdersCancel] 
			(OrdID,Doc,DocID,ProductID,BatchID,SerialID,QtyRdv,QtyApp,QtyDev)
			Select a.OrdID,a.DocTyp,i.DocID,i.ProductID,i.BatchID,i.SerialPD,
				i.QtyRdv,i.QtyApp+i.QtyRev,(i.QtyRdv+i.QtyApp+i.QtyRev)*-1
				From Inserted i
				Left Outer Join [sal].[Devolutions] a On i.DocID=a.DocID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [sal].[fdDevolutionsDetail] On [sal].[DevolutionsDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sto].[Transactions] 
			From [sto].[Transactions] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialID
				From Deleted d) z
			Where y.Doc='DV' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialID
		Delete From [sal].[DevOrdersCancel] 
			From [sal].[DevOrdersCancel] y,
			(Select	d.DocID,d.ProductID,d.BatchID,d.SerialPD
				From Deleted d
				Group By d.DocID,d.ProductID,d.BatchID,d.SerialPD) z
			Where y.Doc='DV' and y.DocID=z.DocID 
				and y.ProductID=z.ProductID	
				and y.BatchID=z.BatchID 
				and y.SerialID=z.SerialPD
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

