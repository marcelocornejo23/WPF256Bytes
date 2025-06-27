Create Or Alter Trigger [pur].[fdIncomes] On [pur].[Incomes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[IncomesDetail] Where DocID In 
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

Create Or Alter Trigger [pur].[fiIncomesDetail] On [pur].[IncomesDetail] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Incomes]
			Set StdID=z.StdID,
				AgentID=case when z.AgentID=0 then y.AgentID else z.AgentID end
			From [pur].[Incomes] y,
			(Select DocID,AgentID,StdID From (Select a.DocID,
				AgentID=isnull(c.AgentID,0),
				StdID=case when b.IngStd=0 then 'X' else '' end,row_number()
				over (partition by b.DocID Order By b.DocID,b.CreDate Desc,b.IngID) as rn
				From [pur].[Incomes] a
				Left Outer Join [pur].[IncomesDetail] b On a.DocID=b.DocID
				Left Outer Join [pur].[Receivings] c On b.IngID=c.DocID
				Where a.DocID In (Select DocID From Inserted Group By DocID)) w
				Where w.rn=1
			) z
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

Create Or Alter Trigger [pur].[fdIncomesDetails] On [pur].[IncomesDetail] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Incomes]
			Set StdID=z.StdID,
				AgentID=case when z.AgentID=0 then y.AgentID else z.AgentID end
			From [pur].[Incomes] y,
			(Select DocID,AgentID,StdID From (Select a.DocID,
				AgentID=isnull(c.AgentID,0),
				StdID=case when b.IngStd=0 then 'X' else '' end,row_number()
				over (partition by b.DocID Order By b.DocID,b.CreDate Desc,b.IngID) as rn
				From [pur].[Incomes] a
				Left Outer Join [pur].[IncomesDetail] b On a.DocID=b.DocID
				Left Outer Join [pur].[Receivings] c On b.IngID=c.DocID
				Where a.DocID In (Select DocID From Deleted Group By DocID)) w
				Where w.rn=1
			) z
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
