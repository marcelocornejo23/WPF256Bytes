Alter Table [256DRO].[sal].[Invoices]
	Add FromERP bit not null default(0)
GO

Create Or Alter Procedure [sal].[uspUpdFromErpInvoices]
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
			Insert Into [256DRO].[sal].[Invoices]
				(DocDate,InvTypeID,FacTypeID,FacItemID,DocTypeID,Doc,DocPto,DocNum,Trans,
					CustomerID,CustPayID,PayTypeID,PayMethID,WorkID,StockID,
					EventTypeID,LogAgentID,Cai,CaiExp,
					Note,Copies,SignInvoices,CreUser,CreDate,FromERP)
				Select Distinct
					a.DocDate,a.InvTypeID,FacTypeID=1,FacItemID=1,DocTypeID=a.DocType,
					a.Doc,DocPto=a.SucNo,DocNum=a.DocNo,a.Trans,a.CustomerID,
					a.CustPayID,a.PayTypeID,PayMethID=1,WorkID=a.JobID,a.StockID,
					EventTypeID=1,a.LogAgentID,a.Cai,a.CaiExp,a.Note,Copies=a.InvCop,
					SignInvoices=0,CreUser=a.UpdUser,
					CreDate=case when a.DocDate<a.UpdDate then a.DocDate else a.UpdDate end,
					FromERP=1
					From [ERPBosch].[Sales].[Invoices] a
					Left Outer Join [256DRO].[sal].[Invoices] z On  a.Doc=z.Doc
						and a.SucNo=z.DocPto and a.DocNo=z.DocNum
					Left Outer Join [MTSBosch].[Trace].[AnmatTransc] y On y.Doc='FV'
						and a.DocID=y.DocID
					Where z.DocID is null and y.DocID is not null
			Insert Into [256DRO].[sal].[InvoicesDetail]
				(DocID,OrdID,DisID,DesID,PackID,ProductID,BatchID,SerialID,WarehID,
					Quantity,UnitPrice,Disc1,Disc2,AverageCost,LastCost,SNTInf)
				Select y.DocID,a.OrdID,DisID=0,DesID=0,PackID=0,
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
					Left Outer Join [256DRO].[sal].[Invoices] y On x.SucNo=y.DocPto
						and x.DocNo=y.DocNum
					Left Outer Join [256DRO].[sal].[InvoicesDetail] z On y.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID
						and a.ItemID=z.SerialID and a.UnitPrice=z.UnitPrice
						and a.Disc1=z.Disc1 and a.Disc2=z.Disc2
					Where z.DocID Is null and y.FromERP=1
			Update [256DRO].[sal].[Invoices]
				Set StdID=z.StdID,StdNote=z.StdNote,UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sal].[Invoices] y,
				(Select b.DocID,StdID=a.State,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Sales].[Invoices] a
					Left Outer Join [256DRO].[sal].[Invoices] b On a.SucNo=b.DocPto
						and a.DocNo=b.DocNum
					Where b.StdID<>a.State and a.State='A') z
				Where y.DocID=z.DocID and y.FromERP=1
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

