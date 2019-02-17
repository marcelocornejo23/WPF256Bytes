IF EXISTS(SELECT 1 from sys.views where name='vTaxBook' and type='v')
	DROP VIEW [acc].[vTaxBook]
GO

Create View [acc].[vTaxBook]
As
	Select b.TaxGroupID,TaxGroupName=f.Name,
		b.TaxTypeID,TaxTypeName=e.Name,
		a.TaxID,TaxName=isnull(b.Name,''),
		TaxDate=d.EntDate,Description=isnull(d.EntDesc,''),
		a.AmountGrav,a.AmountTax,a.Tasa,a.Coeficiente,
		b.AccountID,AccountName=isnull(c.Name,''),a.DocID
		From [acc].[TaxBook] a
		Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Left Outer Join [acc].[Entries] d On a.DocID=d.DocID
		Left Outer Join [acc].[TaxTypes] e On b.TaxTypeID=e.TaxTypeID
		Left Outer Join [acc].[TaxGroups] f On b.TaxGroupID=f.TaxGroupID
GO