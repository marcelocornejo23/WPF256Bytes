Create Or Alter Procedure [sal].[uspGetDevOrdersDoc]
(
	@DocLet char(1),@DocPto int,@DocNum int,
	@DocFCE bit,@SerialID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetDevOrdersDoc] '',0,0,0,100332989,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @SerialID<>0
			Select Top 1 @DocFCE=case when a.Doc='FV' then 
				case when c.CbteTipo>199 then 1 else 0 end else 0 end,
				@DocLet=case when a.Doc='RV' then b.DocLet 
				when a.Doc='FV' then c.DocLet when a.Doc='AN' then 'X' end,
				@DocPto=case when a.Doc='RV' then b.DocPto 
				when a.Doc='FV' then c.DocPto when a.Doc='AN' then 0 end,
				@DocNum=case when a.Doc='RV' then b.DocNum 
				when a.Doc='FV' then c.DocNum when a.Doc='AN' then c.DocID end
				From [sto].[Transactions] a
				Left Outer Join [sal].[DispatchNotes] b On a.Doc='RV' and a.DocID=b.DocID
				Left Outer Join [sal].[Invoices] c On a.Doc='FV' and a.DocID=c.DocID
				Left Outer Join [sto].[AdjustmentsNeg] d On a.Doc='RV' and a.DocID=d.DocID
				Where a.SerialID=@SerialID
					and a.Doc In ('RV','FV','AN')
				Order By a.UpdDate Desc
		If @DocLet='R'
			Select a.DocID,a.DocLet,a.DocPto,a.DocNum,DocFCE=0,a.StockID,
				a.CustomerID,CustomerName=isnull(b.Name,''),Cuit=isnull(b.Cuit,''),
				a.AgentID,AgentName=isnull(c.Name,''),
				AgentAddress=isnull(c.AddressStreet,''),
				AgentAddressNote=isnull(c.AddressNote,''),
				AgentProvCode=isnull(c.ProvCode,''),
				AgentCityName=isnull(c.CityName,''),
				AgentPostalCode=isnull(c.PostalCode,''),
				AgentCuit=isnull(c.cuit,''),
				AgentGln=isnull(c.Gln,''),
				e.CarrierID,CarrierName=isnull(e.Name,''),
				f.ProductID,ProductName=isnull(g.Name,''),Detail=isnull(g.Detail,''),
				f.BatchID,h.Batch,h.VtoDate,
				f.SerialID,i.TraceCode,i.LabelCode,i.SerieLength,i.UnitItem,
				QtyDoc=f.Quantity,QtyDev=isnull(z.QtyOrd,0),f.SNTInf
				From [sal].[DispatchNotes] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [snt].[vAgents] c On a.AgentID=c.AgentID
				Left Outer Join [sal].[WorkOrders] d On a.WorkID=d.WorkID
				Left Outer Join [log].[Carriers] e On d.CarrierID=e.CarrierID
				Left Outer Join [sal].[DispatchNotesDetail] f On a.DocID=f.DocID
				Left Outer Join [pro].[Products] g On f.ProductID=g.ProductID
				Left Outer Join [pro].[Batchs] h On f.BatchID=h.BatchID
				Left Outer Join [pro].[ProdSerials] i On f.SerialID=i.SerialID
				Left Outer Join (Select a.DevID,b.ProductID,b.BatchID,
					b.SerialID,b.QtyOrd	From [sal].[DevOrders] a
					Left Outer Join [sal].[DevOrdersDetail] b On a.DocID=b.DocID
					Where a.StdID<>'A') z On a.DocID=z.DevID 
						and f.ProductID=z.ProductID 
						and f.BatchID=z.BatchID and f.SerialID=z.SerialID
				Where a.DocPto=@DocPto and a.DocNum=@DocNum
		If @DocLet='C' or @DocLet='A' or @DocLet='B' 
			Select a.DocID,a.DocLet,a.DocPto,a.DocNum,
				DocFCE=case when a.CbteTipo<200 then 0 else 1 end,a.StockID,
				a.CustomerID,CustomerName=isnull(b.Name,''),Cuit=isnull(b.Cuit,''),
				a.AgentID,AgentName=isnull(c.Name,''),
				AgentAddress=isnull(c.AddressStreet,''),
				AgentAddressNote=isnull(c.AddressNote,''),
				AgentProvCode=isnull(c.ProvCode,''),
				AgentCityName=isnull(c.CityName,''),
				AgentPostalCode=isnull(c.PostalCode,''),
				AgentCuit=isnull(c.cuit,''),
				AgentGln=isnull(c.Gln,''),
				e.CarrierID,CarrierName=isnull(e.Name,''),
				f.ProductID,ProductName=isnull(g.Name,''),Detail=isnull(g.Detail,''),
				f.BatchID,h.Batch,h.VtoDate,
				f.SerialID,i.TraceCode,i.LabelCode,i.SerieLength,i.UnitItem,
				QtyDoc=f.Quantity,QtyDev=isnull(z.QtyOrd,0),f.SNTInf
				From [sal].[Invoices] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [snt].[vAgents] c On a.AgentID=c.AgentID
				Left Outer Join [sal].[WorkOrders] d On a.WorkID=d.WorkID
				Left Outer Join [log].[Carriers] e On d.CarrierID=e.CarrierID
				Left Outer Join [sal].[InvoicesDetail] f On a.DocID=f.DocID
				Left Outer Join [pro].[Products] g On f.ProductID=g.ProductID
				Left Outer Join [pro].[Batchs] h On f.BatchID=h.BatchID
				Left Outer Join [pro].[ProdSerials] i On f.SerialID=i.SerialID
				Left Outer Join (Select a.DevID,b.ProductID,b.BatchID,
					b.SerialID,b.QtyOrd	From [sal].[DevOrders] a
					Left Outer Join [sal].[DevOrdersDetail] b On a.DocID=b.DocID
					Where a.StdID<>'A') z On a.DocID=z.DevID 
						and f.ProductID=z.ProductID 
						and f.BatchID=z.BatchID and f.SerialID=z.SerialID
				Where a.Doc='FC' and a.DocPto=@DocPto and a.DocNum=@DocNum
					and case when @DocFCE=0 and a.CbteTipo<200 then 1
						when @DocFCE=1 and a.CbteTipo>199 then 1 else 0 end=1
		If @DocLet='X'
			Select a.DocID,DocLet='X',DocPto=0,DocNum=a.DocID,DocFCE=0,a.StockID,
				CustomerID=0,CustomerName='',Cuit='',AgentID=0,AgentName='',
				AgentAddress='',AgentAddressNote='',AgentProvCode='',
				AgentCityName='',AgentPostalCode='',AgentCuit='',AgentGln='',
				CarrierID=0,CarrierName='',
				f.ProductID,ProductName=isnull(g.Name,''),Detail=isnull(g.Detail,''),
				f.BatchID,h.Batch,h.VtoDate,
				f.SerialID,i.TraceCode,i.LabelCode,i.SerieLength,i.UnitItem,
				QtyDoc=f.QtyNeg,QtyDev=isnull(z.QtyOrd,0),SNTInf=0
				From [sto].[AdjustmentsNeg] a
				Left Outer Join [sto].[AdjustmentsNegDetail] f On a.DocID=f.DocID
				Left Outer Join [pro].[Products] g On f.ProductID=g.ProductID
				Left Outer Join [pro].[Batchs] h On f.BatchID=h.BatchID
				Left Outer Join [pro].[ProdSerials] i On f.SerialID=i.SerialID
				Left Outer Join (Select a.DevID,b.ProductID,b.BatchID,
					b.SerialID,b.QtyOrd	From [sal].[DevOrders] a
					Left Outer Join [sal].[DevOrdersDetail] b On a.DocID=b.DocID
					Where a.StdID<>'A') z On a.DocID=z.DevID 
						and f.ProductID=z.ProductID 
						and f.BatchID=z.BatchID and f.SerialID=z.SerialID
				Where a.DocID=@DocNum
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
