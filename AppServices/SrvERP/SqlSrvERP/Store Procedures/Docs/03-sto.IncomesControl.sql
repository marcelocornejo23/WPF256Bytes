Create or ALTER Procedure [pur].[uspUpdFromErpIncomesControl]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Insert Into [256DRO].[sto].[IncomesControl]
				(StockID,WarehID,Note,DocDate,ProductID,BatchID,Ing,IngID,
					QtyRet,CreUser,Serialized,Incidence,QtyIng)
				Select a.StockID,WarehID=5,a.Note,a.DocDate,b.ProductID,b.BatchID,
					Ing='IC',IngID=a.DocID,QtyRet=0,a.CreUser,Serialized=0,Incidence=0,
					QtyIng=case when d.QtyDev>0 and d.QtyRem=d.QtyIng+d.QtyDev
						then d.QtyIng+d.QtyDev else d.QtyIng end
					From [256DRO].[pur].[Receivings] a
					Left Outer Join [256DRO].[pur].[ReceivingsDetail] b On a.DocID=b.DocID
					Left Outer Join [ERPBosch].[Purchasing].[Receivings] c On a.DocID=c.DocNo
					Left Outer Join [ERPBosch].[Purchasing].[ReceivingDetails] d On c.DocID=d.DocID
						and b.ProductID=[256SRV].[erp].[ufnGetProductID](d.ProductID)
						and b.BatchID=d.BatchID
					Where b.Serialized=0 and c.State<>'A'
						and case when d.QtyDev>0 and d.QtyRem=d.QtyIng+d.QtyDev
								then d.QtyIng+d.QtyDev else d.QtyIng end>0

			Update [256DRO].[pur].[ReceivingsDetail]
				Set QtyIng=y.QtyIng+z.QtyIng,QtyRet=y.QtyRet+z.QtyRet,
					Controlled=case when QtyRem=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then 1 else 0 end,
					ConUser=case when QtyRem=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then @UserLog else '' end,
					ConDate=case when QtyRem=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then getdate() else null end
				From [256DRO].[pur].[ReceivingsDetail] y,
				(Select DocID=x.IngID,ProductID=x.ProductID,BatchID=x.BatchID,
					QtyIng=x.QtyIng,QtyRet=x.QtyRet
					From [256DRO].[sto].[IncomesControl] x
						Where x.QtyIng>0 or x.QtyRet>0) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
