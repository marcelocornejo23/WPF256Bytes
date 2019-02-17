IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiDispatchNotesDetail]'))
	Drop Trigger [pur].[fiDispatchNotesDetail]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdDispatchNotesDetail]'))
	Drop Trigger [pur].[fdDispatchNotesDetail]
GO

Create Trigger [pur].[fiDispatchNotesDetail] On [pur].[DispatchNotesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Receivings]
			Set StdID='R',RemPto=z.DocPto,RemNum=z.DocNum
			From [pur].[Receivings]	y,
			(Select i.IngID,a.DocPto,a.DocNum
				From Inserted i
				Left Outer Join [pur].[DispatchNotes] a On i.DocID=a.DocID
				Where i.IngID>0
				Group By i.IngID,a.DocPto,a.DocNum) z
			Where y.DocID=z.IngID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdDispatchNotesDetail] On [pur].[DispatchNotesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Receivings]
			Set StdID='X'
			From [pur].[Receivings]		
			Where DocID In (Select IngID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
