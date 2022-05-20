Use [256SRV]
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
			--303 FACTURAS
			Declare @WStoManID tinyint=(Select WarehID From [256DRO].[sto].[Warehouses] Where ColName='WStoMan') -- DISTRIBUCION
			Insert Into [256DRO].[gen].[Documents]
				(YDocDate,EntityID,CbteTipo,Doc)
				Select Distinct
					YDocDate=substring(convert(char(4),datepart(year,b.DocDate)),3,2),
					EntityID=0,CbteTipo=11,
					Doc='FCC'+Right('00000'+Convert(varchar(5),b.SucNo),5)+
						Right('00000000'+Convert(varchar(8),b.DocNo),8)
					From [MTSBosch].[Trace].[AnmatTransc] a
					Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
					Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
						and b.SucNo=c.DocPto and b.DocNo=c.DocPto
					Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
					Left Outer Join [256DBF].[dbf].[cliCtcBOS] e On e.COM='FC'
						and b.docno=e.nro and b.CustomerID=e.cod
						and year(b.DocDate)=year(e.fec) 
					Left Outer Join [256DRO].[gen].[Documents] z On EntityID=0
						and z.YDocDate=substring(convert(char(4),datepart(year,b.DocDate)),3,2)
						and z.Doc='FCC'+Right('00000'+Convert(varchar(5),b.SucNo),5)+
						Right('00000000'+Convert(varchar(8),b.DocNo),8)
					Where a.Doc='FV' and a.DocID=b.DocID and a.State<>'A' and a.ErrMsg=''
						and b.DocID is not null
						and c.DocID is null and d.DocID is not null 
						and e.nro is not null and e.nro>0
						and z.DocID is null
			Insert Into [256DRO].[sal].[Invoices]
				(DocID,InvTypeID,FacTypeID,FacItemID,DocTypeID,
					WorkID,StockID,EventTypeID,AgentID,
					DocLet,Doc,DocPto,DocNum,CbteTipo,Trans,
					CustomerID,CustPayID,DocDate,DueDate,FinDate,
					DiscDue,DiscFin,PayTypeID,PayMethID,DaysVal,
					SPersonID,PerSale,PerPaid,Concepto,
					Amount,AmountGrav,AmountNGra,AmountIva,IvaTasas,
					AmountPIva,AmountPIBr,AmountPMun,AmountIInt,AmountOtri,
					AmountIFac,DiscountG,DiscFinc,Cai,CaiExp,
					Note,NoteHeader,NoteFooter,
					Copies,CreUser,CreDate,FromERP)
				Select Distinct --304
					z.DocID,b.InvTypeID,FacTypeID=1,FacItemID=1,DocTypeID=b.DocType,
					WorkID=b.JobID,b.StockID,EventTypeID=1,
					AgentID=isnull(y.LogAgentID,99999),
					DocLet='C',b.Doc,DocPto=b.SucNo,DocNum=b.DocNo,CbteTipo=11,b.Trans,
					b.CustomerID,b.CustPayID,b.DocDate,DueDate=b.DocDate,FinDate=b.DocDate,
					DiscDue=0,DiscFin=0,b.PayTypeID,PayMethID=1,DaysVal=0,
					SPersonID=b.SalesPersonID,PerSale=0,PerPaid=0,Concepto=1,
					b.Amount,b.AmountGrav,AmountNGra=0,b.AmountIva,IvaTasas=0,
					b.AmountPIva,AmountPIBr=0,b.AmountPMun,b.AmountIInt,AmountOtri=0,
					AmountIFac=0,DiscountG=0,DiscFinc=0,b.Cai,b.CaiExp,
					Note='INFORMADO AL SNT',NoteHeader='',NoteFooter='',
					Copies=b.InvCop,CreUser=b.UpdUser,
					CreDate=case when w.UpdDate is null or w.UpdDate<b.DocDate 
						then b.DocDate else w.UpdDate end,FromERP=1
					From [MTSBosch].[Trace].[AnmatTransc] a
					Left Outer Join [ERPBosch].[Sales].[Invoices] b On a.DocID=b.DocID
					Left Outer Join [256DRO].[sal].[Invoices] c On b.Doc=c.Doc
						and b.SucNo=c.DocPto and b.DocNo=c.DocNum
					Left Outer Join [ERPBosch].[Sales].[InvoiceDetails] d On b.DocID=d.DocID
					Left Outer Join [256DBF].[dbf].[cliCtcBOS] e On e.COM='FC'
						and b.docno=e.nro and b.CustomerID=e.cod
						and year(b.DocDate)=year(e.fec) 
					Left Outer Join [256DRO].[gen].[Documents] z On z.Doc=
						'FCC'+Right('00000'+Convert(varchar(5),b.SucNo),5)+
							Right('00000000'+Convert(varchar(8),b.DocNo),8)
						and substring(convert(char(4),datepart(year,b.DocDate)),3,2)=z.YDocDate
						and z.EntityID=0 and z.CbteTipo=11
					Left Outer Join (Select a.DocID,a.UpdDate,row_number()
						over (partition by DocID Order By a.DocID,a.UpdDate Desc) as rn
						From [ERPBosch].[Products].[StockItems] a Where a.Doc='FV') as w 
							On a.DocID=w.DocID
					Left Outer Join [256SRV].[sal].[vLogAgentFV] y On a.DocID=y.DocID
					Where a.Doc='FV' and a.DocID=b.DocID and a.State<>'A' and a.ErrMsg=''
						and b.DocID is not null
						and c.DocID is null and d.DocID is not null 
						and e.nro is not null and e.nro>0
						and (w.rn=1 or w.rn is null)
			Insert Into [256DRO].[sal].[InvoicesDetail]
				(DocID,OrdID,DisID,DesID,PackID,ProductID,BatchID,SerialID,WarehID,
					Quantity,UnitPrice,Disc1,Disc2,AverageCost,UnitPCost,SNTInf)
				Select y.DocID,a.OrdID,DisID=a.RemID,DesID=0,PackID=0,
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
					Left Outer Join [256DRO].[sal].[Invoices] y On x.SucNo=y.DocPto
						and x.DocNo=y.DocNum
					Left Outer Join [256DRO].[sal].[InvoicesDetail] z On y.DocID=z.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=z.ProductID 
						and a.BatchID=z.BatchID
						and a.ItemID=z.SerialID and a.UnitPrice=z.UnitPrice
						and a.Disc1=z.Disc1 and a.Disc2=z.Disc2
					Where z.DocID Is null and y.FromERP=1
			Update [256DRO].[sal].[Invoices]
				Set StdID=z.StdID,StdNote=z.StdNote,StdCauseID=z.StdCauseID,
					UpdDate=z.UpdDate,UpdUser=z.UpdUser
				From [256DRO].[sal].[Invoices] y,
				(Select b.DocID,StdID=a.State,
					StdCauseID=case when a.State='A' then [256SRV].[erp].[ufnGetCauseID](a.AnnCauseID) else 0 end,
					StdNote=case when a.State='A' then a.AnnNote else '' end,
					UpdDate=case when a.State='A' then a.AnnDate else a.UpdDate end,
					UpdUser=case when a.State='A' then a.AnnUser else a.UpdUser end
					From [ERPBosch].[Sales].[Invoices] a
					Left Outer Join [256DRO].[sal].[Invoices] b On a.SucNo=b.DocPto
						and a.DocNo=b.DocNum
					Where b.StdID<>a.State and a.State='A') z
				Where y.DocID=z.DocID and y.FromERP=1
			Update [256DRO].[sal].[Accounts]
				Set AmountPan=AmountDoc-AmountPay
				From [256DRO].[sal].[Accounts]
				Where DocID In (Select DocID From [256DRO].[sal].[Invoices]
					Where FromERP=1 and Note='INFORMADO AL SNT')

			--AGENTES----------------------------------------------------------------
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
			From [256DRO].[sal].[Invoices] a
			Left Outer Join [256DRO].[snt].[Agents] b On a.AgentID=b.AgentID
			Left Outer Join [ERPBosch].[sales].[Remits] c On a.DocPto=c.SucNo and a.DocNum=c.DocNo
			Left Outer Join [ERPBosch].[sales].[Customers] d On c.LogAgentID=d.CustomerID
			Left Outer Join [256DRO].[snt].[Agents] z On d.GLN=z.Gln
			Where a.AgentID>0 and b.AgentID is null and z.Gln is null
			Group By d.Name,d.Address,d.CityID,d.Gln,d.Cuit,d.AgentID,
				c.LogAgentID,d.Active,d.AdmDoc,d.PostalCode,d.EMail,d.Phone,
				d.Fax,d.Note,d.UpdUser,d.UpdDate

			Update [256DRO].[sal].[Invoices]
				Set AgentID=z.AgentIO
				From [256DRO].[sal].[Invoices] y,
				(Select DocID=a.DocID,AgentIO=b.AgentID
					From [256DRO].[sal].[Invoices] a
					Left Outer Join [ERPBosch].[sales].[Remits] c On a.DocPto=c.SucNo and a.DocNum=c.DocNo
					Left Outer Join [ERPBosch].[sales].[Customers] d On c.LogAgentID=d.CustomerID
					Left Outer Join [256DRO].[snt].[Agents] b On d.GLN=b.Gln
					Where a.AgentID=99999
				) z
				Where y.DocID=z.DocID

			Insert Into [256DRO].[sal].[AgentsCust]
				(CustomerID,AgentID,Active,OrdNum)
				Select a.CustomerID,a.AgentID,Active=1,OrdNum=99
				From [256DRO].[sal].[Invoices] a
				Left Outer Join [256DRO].[snt].[Agents] c On a.AgentID=c.AgentID
				Left Outer Join [256DRO].[sal].[AgentsCust] b On a.CustomerID=b.CustomerID
					and a.AgentID=b.AgentID
				Where b.AgentID is null and c.AgentID is not null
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
