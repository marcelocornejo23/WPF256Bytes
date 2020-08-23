IF EXISTS(SELECT 1 from sys.views where name='vDosSerOrders' and type='v')
	DROP VIEW [sto].[vDosSerOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDopSerOrders' and type='v')
	DROP VIEW [sto].[vDopSerOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDocSerOrders' and type='v')
	DROP VIEW [sto].[vDocSerOrders]
IF EXISTS(SELECT 1 from sys.views where name='vSerOrders' and type='v')
	DROP VIEW [sto].[vSerOrders]
GO

Create View [sto].[vSerOrders]
As
	Select a.docid,a.doctyp,a.docdate,a.ing,a.ingid,a.stockid,a.WarehID,a.ProductID,
		ProductName=isnull(b.name,''),Detail=isnull(b.detail,''),
		a.BatchID,BatchName=isnull(c.Batch,''),c.VtoDate,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[SerOrders] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
GO

Create View [sto].[vDocSerOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vSerOrders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopSerOrders]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[SerOrders] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and b.SerialID=0
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosSerOrders]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[SerOrders] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and b.SerialID<>0
GO