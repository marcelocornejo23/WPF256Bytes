Create Or Alter Procedure [sal].[uspUpdFromErpDispatchInvoices]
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
			Insert Into [256DRO].[sal].[DispatchNotes]
				(DocDate,InvTypeID,FacTypeID,FacItemID,DocTypeID,DocPto,DocNum,Trans,
					CustomerID,CustInvID,CustPayID,PayTypeID,PayMethID,WorkID,StockID,
					EventTypeID,LogAgentID,Cai,CaiExp,
					Note,Copies,SignDispatchNotes,CreUser,CreDate,FromERP)
				Select Distinct --20
					b.DocDate,b.InvTypeID,FacTypeID=1,FacItemID=1,DocTypeID=b.DocType,
					DocPto=b.SucNo,DocNum=b.DocNo,b.Trans,b.CustomerID,
					b.CustomerID,b.CustPayID,b.PayTypeID,PayMethID=1,WorkID=b.JobID,b.StockID,
					EventTypeID=1,b.LogAgentID,b.Cai,b.CaiExp,
					Note='INFORMADO AL SNT',Copies=b.InvCop,
					SignDispatchNotes=0,CreUser=b.UpdUser,
					CreDate=case when w.UpdDate is null or w.UpdDate<b.DocDate 
						then b.DocDate else w.UpdDate end,FromERP=1
					From [MTSBosch].[Trace].[AnmatTransc] a
					Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
					Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
						and b.SucNo=c.DocPto and b.DocNo=c.DocPto
					Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
					Left Outer Join [256DBF].[dbf].[cliCtcBOS] e On e.COM='FC'
						and b.docno=e.nro and b.CustomerID=e.cod
					Left Outer Join [256DRO].[sal].[DispatchNotes] f On b.sucno=f.DocPto
						and b.DocNo=f.DocNum 
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate Desc) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='FV') as w 
							On a.DocID=w.DocID
					Where a.Doc='FV' and a.DocID=b.DocID and a.State<>'A' and a.ErrMsg=''
						and c.DocID is null and d.DocID is not null 
						and e.nro is null and f.DocID is null
						and (w.rn=1 or w.rn is null)
			Insert Into [256DRO].[sal].[DispatchNotesDetail]
				(DocID,OrdID,DesID,PackID,ProductID,BatchID,SerialID,WarehID,
					Quantity,UnitPrice,Disc1,Disc2,AverageCost,LastCost,SNTInf)
				Select y.DocID,a.OrdID,DesID=0,PackID=0,
					ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,SerialID=a.ItemID,WarehID=7,
					a.Quantity,a.UnitPrice,a.Disc1,a.Disc2,AverageCost=0,LastCost=0,
					SNTInf=isnull(case when c.Anmat is not null then c.Anmat
						else d.SNTInf end,0)
					From [ERPBosch].[Sales].[InvoiceDetails] a
					Left Outer Join [ERPBosch].[Products].[vStockItems] c On c.Doc='FV'
						and a.DocID=c.DocID and a.ItemID=c.ItemID
					Left Outer Join [256DRO].[pro].[Products] d On a.ProductID=d.ProductID
					Left Outer Join [ERPBosch].[Sales].[Invoices] x On a.DocID=x.DocID
					Left Outer Join [256DRO].[sal].[DispatchNotes] y On x.SucNo=y.DocPto
						and x.DocNo=y.DocNum
					Left Outer Join [256DRO].[sal].[DispatchNotesDetail] z On y.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID
						and a.ItemID=z.SerialID 
					Where z.DocID Is null and y.FromERP=1 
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
