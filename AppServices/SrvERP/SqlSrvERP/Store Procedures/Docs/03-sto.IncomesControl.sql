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
			Declare @WStoManID tinyint=(Select WarehID From [256DRO].[sto].[Warehouses] Where ColName='WStoMan') -- DISTRIBUCION
			Insert Into [256DRO].[sto].[IncomesControl]
				(StockID,WarehID,Note,DocDate,ProductID,BatchID,Ing,IngID,
					QtyRet,CreUser,Serialized,Incidence,QtyIng)
				Select a.StockID,@WStoManID,a.Note,a.DocDate,b.ProductID,b.BatchID,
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
					ConUser=case when QtyRem=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then z.ConUser else '' end,
					ConDate=case when QtyRem=y.QtyIng+z.QtyIng and y.QtyRet+z.QtyRet=0 then z.ConDate else null end
				From [256DRO].[pur].[ReceivingsDetail] y,
				(Select DocID=a.IngID,ProductID=a.ProductID,BatchID=a.BatchID,
					QtyIng=a.QtyIng,QtyRet=a.QtyRet,
					ConUser=case when c.ConUser is null then b.UpdUser else c.ConUser end,
					ConDate=case when c.ConDate is null then b.UpdDate else c.ConDate end
					From [256DRO].[sto].[IncomesControl] a
					Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.IngID=b.DocNo
					Left Outer Join [ERPBosch].[Purchasing].[ReceivingDetails] c On b.DocID=c.DocID
						and a.ProductID=[256SRV].[erp].[ufnGetProductID](c.ProductID)
						and a.BatchID=c.BatchID
						Where a.QtyIng>0) z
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
