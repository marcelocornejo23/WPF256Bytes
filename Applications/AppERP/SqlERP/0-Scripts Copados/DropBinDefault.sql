EXECUTE sp_unbindefault N'pur.Suppliers.AccDeuID'
EXECUTE sp_unbindefault N'pur.Suppliers.AccAcrID'
GO

Alter Table pur.Suppliers 
	Drop Column AccDeuID
Alter Table pur.Suppliers 
	Drop Column AccAcrID
GO


