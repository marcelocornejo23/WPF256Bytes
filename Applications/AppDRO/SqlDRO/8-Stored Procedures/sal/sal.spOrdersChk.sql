Create or Alter Procedure [sal].[uspOrdersEvalChk]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		--Ordenes de Trabajo Pendientes SIN Pedidos
		Delete [sal].[WorkOrders] 
		Where WorkID In (Select a.WorkID From [sal].[WorkOrders] a
		Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID
		Where b.DocID is null) and UpdUser=''
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
