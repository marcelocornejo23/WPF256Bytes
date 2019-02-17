IF EXISTS(SELECT 1 from sys.views where name='vInvDesCheck' and type='v')
	DROP VIEW [sal].[vInvDesCheck]
GO

Create View [sal].[vInvDesCheck]
As
	Select a.DocID,a.Item,a.TBankID,a.AmountExp,a.IvaTasa,a.IvaTasaID,
		b.BankName,b.City,b.Currency,b.CheckNum,b.CheckDate,b.Amount
		From [sal].[InvDesCheck] a
		Left Outer Join [fin].[vCheckTBook] b On a.TBankID=b.TBankID
GO
