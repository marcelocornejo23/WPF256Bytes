IF EXISTS(SELECT 1 from sys.views where name='vDosDestructions' and type='v')
	DROP VIEW [sto].[vDosDestructions]
IF EXISTS(SELECT 1 from sys.views where name='vDopDestructions' and type='v')
	DROP VIEW [sto].[vDopDestructions]
IF EXISTS(SELECT 1 from sys.views where name='vDocDestructions' and type='v')
	DROP VIEW [sto].[vDocDestructions]
IF EXISTS(SELECT 1 from sys.views where name='vDestructions' and type='v')
	DROP VIEW [sto].[vDestructions]
GO

Create View [sto].[vDestructions]
As
	Select a.*,SupplierName=isnull(b.Name,''),
		ProvCode=isnull(c.ProvCode,''),
		CityName=isnull(c.name,'')
		From [sto].[Destructions] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [sto].[vDocDestructions]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vDestructions] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopDestructions]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[Destructions] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosDestructions]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[Destructions] a
		Left Outer Join [sto].[Transactions] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WarehID=b.WarehID
GO

