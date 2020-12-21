Use [256DRO]
GO

Drop Trigger [snt].[fdTransacInf]
GO
Delete From [256DRO].snt.TransacInf
Delete From [256DRO].snt.TransacErr
Delete From [256DRO].snt.TransacAnn
Update [256DRO].sto.Transactions Set TransNum=0 Where TransNum>0
GO
Create Or Alter Trigger [snt].[fdTransacInf] On [snt].[TransacInf] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[Transactions]	
			Set TransNum=z.TransNum,
				WarehID=case when z.Doc='IC' or z.Doc='IN' then 4
					when z.Doc='ID' then 10 else y.WarehID end
			From [sto].[Transactions] y,
			(Select d.Doc,d.DocID,d.SerialID,d.TransNum
				From Deleted d
				Where d.TransNum>0 and d.ErrMsg='') z
			Where y.DocTyp=z.Doc and y.DocTypID=z.DocID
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


Exec [256SRV].[snt].[uspUpdFromSntTransactions] 'MC'
GO

Update pro.Products
	Set Active=1
	From pro.Products
	Where Active=0 and ProductID In 
	(Select a.ProductID
		from pro.products a
		left outer join sto.productstock b on a.productid=b.productid
		where b.QtyDisp>0)
GO
