IF EXISTS(SELECT 1 from sys.views where name='vInvDesCheck' and type='v')
	DROP VIEW [sal].[vInvDesCheck]
GO

Create View [sal].[vInvDesCheck]
As
	Select a.DocID,a.Item,a.TBankID,a.AmountExp,a.IvaTasa,a.IvaTasaID,
		b.BankID,b.BankName,b.CityID,b.CityName,b.ProvinceID,
		b.CurrencyID,b.Currency,b.CheckNum,b.CheckDate,b.Amount,
		b.DocIDI,b.City
		From [sal].[InvDesCheck] a
		Left Outer Join [fin].[vCheckTBook] b On a.TBankID=b.TBankID
GO
