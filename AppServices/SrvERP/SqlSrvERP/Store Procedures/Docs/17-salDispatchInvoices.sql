Use [256SRV]
GO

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
			Declare @WStoManID tinyint=(Select WarehID From [256DRO].[sto].[Warehouses] Where ColName='WStoMan') -- DISTRIBUCION
			Insert Into [256DRO].[sal].[DispatchNotes]
				(DocDate,InvTypeID,FacTypeID,FacItemID,DocTypeID,DocPto,DocNum,Trans,
					CustomerID,CustInvID,CustPayID,PayTypeID,PayMethID,WorkID,StockID,
					EventTypeID,AgentID,Cai,CaiExp,
					Note,Copies,SignDispatchNotes,CreUser,CreDate,FromERP)
				Select Distinct --32
					b.DocDate,b.InvTypeID,FacTypeID=1,FacItemID=1,DocTypeID=b.DocType,
					a.DocPto,a.DocNum,b.Trans,b.CustomerID,
					b.CustomerID,b.CustPayID,b.PayTypeID,PayMethID=1,WorkID=b.JobID,b.StockID,
					EventTypeID=1,AgentID=isnull(y.LogAgentID,99999),
					b.Cai,b.CaiExp,
					Note='INFORMADO AL SNT FC '+Right('00'+Convert(varchar(2),b.SucNo),2)+
						'-'+Right('00000000'+Convert(varchar(8),b.DocNo),8),
					Copies=b.InvCop,SignDispatchNotes=0,CreUser=b.UpdUser,
					CreDate=case when w.UpdDate is null or w.UpdDate<b.DocDate 
						then b.DocDate else w.UpdDate end,FromERP=1
					From [256SRV].[erp].[Facturas] a
					Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate Desc) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='FV') as w 
							On b.DocID=w.DocID
					Left Outer Join [256SRV].[sal].[vLogAgentFV] y On b.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[DispatchNotes] z On a.DocPto=z.DocPto
						and a.DocNum=z.DocNum 
					Where z.DocID is null
			Insert Into [256DRO].[sal].[DispatchNotesDetail]
				(DocID,OrdID,DesID,PackID,ProductID,BatchID,SerialID,WarehID,
					Quantity,UnitPrice,Disc1,Disc2,AverageCost,UnitPCost,SNTInf)
				--119 series mas invoices docid 141 y 311
				Select y.DocID,a.OrdID,DesID=0,PackID=0,
					ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,SerialID=a.ItemID,@WStoManID,
					a.Quantity,a.UnitPrice,a.Disc1,a.Disc2,AverageCost=0,UnitPCost=0,
					SNTInf=isnull(case when c.Anmat is not null then c.Anmat
						else d.SNTInf end,0)
					From [ERPBosch].[Sales].[InvoiceDetails] a
					Left Outer Join [ERPBosch].[Products].[vStockItems] c On c.Doc='FV'
						and a.DocID=c.DocID and a.ItemID=c.ItemID
					Left Outer Join [256DRO].[pro].[Products] d On a.ProductID=d.ProductID
					Left Outer Join [ERPBosch].[Sales].[Invoices] x On a.DocID=x.DocID
					Left Outer Join [256SRV].[erp].[Facturas] h On x.sucno=h.sucno
						and x.docno=h.docno and x.docdate=h.docdate
					Left Outer Join [256DRO].[sal].[DispatchNotes] y On h.DocPto=y.DocPto
						and h.DocNum=y.DocNum
					Left Outer Join [256DRO].[sal].[DispatchNotesDetail] z On y.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID
						and a.ItemID=z.SerialID 
					Where z.DocID Is null and y.FromERP=1 
						and substring(y.Note,1,19)='INFORMADO AL SNT FC'

			Update [256DRO].sal.DispatchNotes 
				Set WorkID=z.JobID
				From [256DRO].sal.DispatchNotes y
				Left Outer Join ERPBosch.Sales.Remits z On y.DocPto=z.SucNo and y.DocNum=z.DocNo
				Where y.WorkID<>z.JobID

			--AGENTES--------------------------------------------------------------------------------
			Insert Into [256DRO].[snt].[Agents]
				(Name,Active,AdmDoc,ATypeID,Gln,TaxName,Cuit,IvaID,
					AddressStreet,AddressNumber,AddressFloor,AddressNote,
					CityID,PostalCode,Email,Phone,Fax,Contact,Schedule,
					Note,CreUser,CreDate)
			Select d.Name,d.Active,d.AdmDoc,
				ATypeID=case when d.AgentID=1 then 4 when d.AgentID=2 then 2 
					when d.AgentID=3 then 6 when d.AgentID=4 then 5 
					when d.AgentID=5 then 1 when d.AgentID=6 then 7 
					when d.AgentID=7 then 3 when d.AgentID=8 then 8 else 0 end,
				d.Gln,d.Name,d.Cuit,IvaID=1,AddressStreet=d.Address,
				AddressNumber='',AddressFloor='',AddressNote='',
				d.CityID,d.PostalCode,d.Email,d.Phone,d.Fax,
				Contact='',Schedule='',d.Note,d.UpdUser,d.UpdDate
				From [256DRO].[sal].[DispatchNotes] a
				Left Outer Join [256DRO].[snt].[Agents] b On a.AgentID=b.AgentID
				Left Outer Join [ERPBosch].[sales].[Remits] c On a.DocPto=c.SucNo and a.DocNum=c.DocNo
				Left Outer Join [ERPBosch].[sales].[Customers] d On c.LogAgentID=d.CustomerID
				Left Outer Join [256DRO].[snt].[Agents] z On d.GLN=z.Gln
				Where a.AgentID>0 and b.AgentID is null and z.Gln is null
				Group By d.Name,d.Address,d.CityID,d.Gln,d.Cuit,d.AgentID,
					c.LogAgentID,d.Active,d.AdmDoc,d.PostalCode,d.EMail,d.Phone,
					d.Fax,d.Note,d.UpdUser,d.UpdDate

			Update [256DRO].[sal].[DispatchNotes]
				Set AgentID=z.AgentIO
				From [256DRO].[sal].[DispatchNotes] y,
				(Select DocID=a.DocID,AgentIO=b.AgentID
					From [256DRO].[sal].[DispatchNotes] a
					Left Outer Join [ERPBosch].[sales].[Remits] c On a.DocPto=c.SucNo and a.DocNum=c.DocNo
					Left Outer Join [ERPBosch].[sales].[Customers] d On c.LogAgentID=d.CustomerID
					Left Outer Join [256DRO].[snt].[Agents] b On d.GLN=b.Gln
					Where a.AgentID=99999
				) z
				Where y.DocID=z.DocID

			Insert Into [256DRO].[sal].[AgentsCust]
				(CustomerID,AgentID,Active,OrdNum)
				Select a.CustomerID,a.AgentID,Active=1,OrdNum=99
				From [256DRO].[sal].[DispatchNotes] a
				Left Outer Join [256DRO].[sal].[AgentsCust] b On a.CustomerID=b.CustomerID
					and a.AgentID=b.AgentID
				Left Outer Join [256DRO].[snt].[Agents] c On a.AgentID=c.AgentID
				Where a.AgentID>0 and b.AgentID is null and c.AgentID is not null
				Group By a.CustomerID,a.AgentID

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
