Create Or Alter Trigger [pur].[fdReceivingsRev] On [pur].[ReceivingsRev] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[ReceivingsRevDetail] Where DocID In 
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

Create Or Alter Trigger [pur].[fiReceivingsRevDetail] On [pur].[ReceivingsRevDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[ReceivingsDetail] Set Incidence=1,Controlled=1,
			ConUser=z.ConUser,ConDate=z.ConDate
			From [pur].[ReceivingsDetail] y,
			(Select DocID=b.IngID,ProductID=a.ProductID,BatchID=a.BatchID,
				ConUser=b.CreUser,ConDate=b.CreDate
				From Inserted a
				Left Outer Join [pur].[ReceivingsRev] b On a.DocID=b.DocID
				Where a.QtyAnn>0 or a.Finalized=1
				Group By b.IngID,b.CreUser,b.CreDate,a.ProductID,a.BatchID) z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID
				and y.Controlled=0
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [pur].[fdReceivingsRevDetail] On [pur].[ReceivingsRevDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[ReceivingsDetail] Set Incidence=0,Controlled=0,
			ConUser='',ConDate=null
			From [pur].[ReceivingsDetail] y,
			(Select DocID=b.IngID,ProductID=a.ProductID,BatchID=a.BatchID
				From Deleted a
				Left Outer Join [pur].[ReceivingsRev] b On a.DocID=b.DocID
				Where a.QtyAnn>0 or a.Finalized=1
				Group By b.IngID,a.ProductID,a.BatchID) z
			Where y.DocID=z.DocID and y.ProductID=z.ProductID
				and y.BatchID=z.BatchID
				and y.Controlled=1
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [pur].[fuReceivingsRevDetail] On [pur].[ReceivingsRevDetail] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(QtyAnn) or Update(Finalized)
			Begin
				Update [pur].[ReceivingsDetail] Set Incidence=0,Controlled=0,
					ConUser='',ConDate=null
					From [pur].[ReceivingsDetail] y,
					(Select DocID=b.IngID,ProductID=a.ProductID,BatchID=a.BatchID
						From Deleted a
						Left Outer Join [pur].[ReceivingsRev] b On a.DocID=b.DocID
						Where a.QtyAnn>0 or a.Finalized=1
						Group By b.IngID,a.ProductID,a.BatchID) z
					Where y.DocID=z.DocID and y.ProductID=z.ProductID
						and y.BatchID=z.BatchID
						and y.Controlled=1
				Update [pur].[ReceivingsDetail] Set Incidence=1,Controlled=1,
					ConUser=z.ConUser,ConDate=z.ConDate
					From [pur].[ReceivingsDetail] y,
					(Select DocID=b.IngID,ProductID=a.ProductID,BatchID=a.BatchID,
						ConUser=b.CreUser,ConDate=b.CreDate
						From Inserted a
						Left Outer Join [pur].[ReceivingsRev] b On a.DocID=b.DocID
						Where a.QtyAnn>0 or a.Finalized=1
						Group By b.IngID,b.CreUser,b.CreDate,a.ProductID,a.BatchID) z
					Where y.DocID=z.DocID and y.ProductID=z.ProductID
						and y.BatchID=z.BatchID
						and y.Controlled=0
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
