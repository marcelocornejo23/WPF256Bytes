IF EXISTS(SELECT 1 from sys.views where name='vDosDevolutions' and type='v')
	DROP VIEW [pur].[vDosDevolutions]
IF EXISTS(SELECT 1 from sys.views where name='vDopDevolutions' and type='v')
	DROP VIEW [pur].[vDopDevolutions]
IF EXISTS(SELECT 1 from sys.views where name='vDocDevolutions' and type='v')
	DROP VIEW [pur].[vDocDevolutions]
IF EXISTS(SELECT 1 from sys.views where name='vDevolutions' and type='v')
	DROP VIEW [pur].[vDevolutions]
GO

Create View [pur].[vDevolutions]
As
	Select a.docid,a.doctyp,a.stockid,a.WarehID,a.docdate,
		a.Supplierid,SupplierName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,''),
		a.eventtypeid,a.logagentid,
		a.doclet,a.docpto,a.docnum,a.cai,a.caiexp,
		a.shiptypeid,a.signdispatchnotes,a.deliverypayment,
		a.priority,a.notdispatch,a.coldtype,a.LargeVolumes,
		a.fixcarrier,a.carrierid,a.packid,a.shipid,a.shipdate,
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[Devolutions] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [pur].[vDocDevolutions]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vDevolutions] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [pur].[vDopDevolutions]
As
	Select a.DocID,b.PackID,b.ProductID
		From [pur].[Devolutions] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [pur].[vDosDevolutions]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [pur].[Devolutions] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
GO

