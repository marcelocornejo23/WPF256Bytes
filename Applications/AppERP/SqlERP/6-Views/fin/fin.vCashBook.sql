IF EXISTS(SELECT 1 from sys.views where name='vCashBook' and type='v')
	DROP VIEW [fin].[vCashBook]
GO

Create View [fin].[vCashBook]
As
	Select a.CashID,CashName=isnull(b.Name,''),b.CurrencyID,c.Currency,
		a.BankDate,a.DocIDB,a.Amount,a.TBankID,a.DocDate,
		a.DocID,Doc=isnull(z.Doc,'')
		From [fin].[CashBook] a
		Left Outer Join [fin].[Cash] b On a.CashID=b.CashID
		Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
		Left Outer Join [gen].[Documents] z On a.DocID=z.DocID
GO
