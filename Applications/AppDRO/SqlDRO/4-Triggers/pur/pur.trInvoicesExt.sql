Create Or Alter Trigger [pur].[fdInvoicesExt] On [pur].[Invoices] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[InvoicesDetail] Where DocID In 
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

Create Or Alter Trigger [pur].[fuInvoicesExt] On [pur].[Invoices] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Begin
					Delete From [pur].[InvoicesDetail] Where DocID In 
						(Select i.docid From Inserted i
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

Create Or Alter Trigger [pur].[fiInvoicesDetail] On [pur].[InvoicesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[DispatchNotes] Set StdID='F'
			From [pur].[DispatchNotes] Where DocID In
			(Select DisID From Inserted a
				Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
				Where b.Doc='FC' Group By DisID)
		Update [pur].[Receivings] Set StdID='F'
			From [pur].[Receivings] Where DocID In
			(Select DisID From Inserted a
				Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
				Where b.Doc='FC' Group By DisID)
		-- ACTUALIZAR COSTOS DE PRODUCTOS
		-- CANCELAR DEVOLUCION CON NOTA DE CREDITO
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [pur].[fdInvoicesDetail] On [pur].[InvoicesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[DispatchNotes] Set StdID=' '
			From [pur].[DispatchNotes] Where DocID In
			(Select DisID From Deleted a
				Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
				Where b.Doc='FC' Group By DisID)
		Update [pur].[Receivings] Set StdID='X'
			From [pur].[Receivings] Where DocID In
			(Select DisID From Deleted a
				Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
				Where b.Doc='FC' Group By DisID)
		-- ACTUALIZAR COSTOS DE PRODUCTOS
		-- CANCELAR DEVOLUCION CON NOTA DE CREDITO
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO