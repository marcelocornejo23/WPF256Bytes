IF EXISTS(SELECT 1 from sys.views where name='vTransTBook' and type='v')
	DROP VIEW [fin].[vTransTBook]
IF EXISTS(SELECT 1 from sys.views where name='vTransPBook' and type='v')
	DROP VIEW [fin].[vTransPBook]
IF EXISTS(SELECT 1 from sys.views where name='vTransFBook' and type='v')
	DROP VIEW [fin].[vTransFBook]
IF EXISTS(SELECT 1 from sys.views where name='vCashBook' and type='v')
	DROP VIEW [fin].[vCashBook]
IF EXISTS(SELECT 1 from sys.views where name='vCheckFBook' and type='v')
	DROP VIEW [fin].[vCheckFBook]
IF EXISTS(SELECT 1 from sys.views where name='vBankBook' and type='v')
	DROP VIEW [fin].[vBankBook]
GO

Create View [fin].[vTransTBook]
As
	Select a.BankID,BankName=isnull(b.Name,''),b.CurrencyID,d.Currency,
		a.BankDate,a.Amount,a.TTypeID,TTypeName=isnull(c.Name,''),
		a.TBankID,a.DocDate,c.BExpID,c.Idc,a.DocI,a.DocIDI,a.DocO,a.DocIDO,
		AccountID=isnull(b.AccPTraID,''),AccountName=isnull(e.Name,''),
		a.Note,a.Received
		From [fin].[TransTBook] a
		Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
		Left Outer Join [fin].[TransfTypes] c On a.TTypeID=c.TTypeID
		Left Outer Join [fin].[Currencies] d On b.CurrencyID=d.CurrencyID
		Left Outer Join [acc].[Accounts] e On b.AccPTraID=e.AccountID
GO

Create View [fin].[vTransPBook]
As
	Select a.BankID,BankName=isnull(b.Name,''),b.CurrencyID,d.Currency,
		a.BankDate,a.Amount,a.TTypeID,TTypeName=isnull(c.Name,''),
		a.TBankID,a.DocDate,c.BExpID,c.Idc,a.Doc,a.DocID,
		AccountID=isnull(b.AccPDebID,''),AccountName=isnull(e.Name,'')
		From [fin].[TransPBook] a
		Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
		Left Outer Join [fin].[TransfTypes] c On a.TTypeID=c.TTypeID
		Left Outer Join [fin].[Currencies] d On b.CurrencyID=d.CurrencyID
		Left Outer Join [acc].[Accounts] e On b.AccPDebID=e.AccountID
GO

Create View [fin].[vTransFBook]
As
	Select a.BankID,BankName=isnull(b.Name,''),b.CurrencyID,d.Currency,
		a.BankDate,a.Amount,a.TTypeID,TTypeName=isnull(c.Name,''),
		a.TBankID,a.DocDate,c.BExpID,c.Idc,a.Doc,a.DocID,
		AccountID=isnull(b.AccPDebID,''),AccountName=isnull(e.Name,'')
		From [fin].[TransFBook] a
		Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
		Left Outer Join [fin].[TransfTypes] c On a.TTypeID=c.TTypeID
		Left Outer Join [fin].[Currencies] d On b.CurrencyID=d.CurrencyID
		Left Outer Join [acc].[Accounts] e On b.AccPDebID=e.AccountID
GO


Create View [fin].[vCashBook]
As
	Select a.CashID,CashName=isnull(b.Name,''),b.CurrencyID,c.Currency,
		a.BankDate,a.Amount,a.TBankID,a.DocDate,a.Doc,a.DocID
		From [fin].[CashBook] a
		Left Outer Join [fin].[Cash] b On a.CashID=b.CashID
		Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
GO

Create View [fin].[vCheckFBook]
As
	Select a.BankID,BankName=isnull(b.Name,''),
		b.CurrencyID,c.Currency,CheckType='F',a.CheckNum,a.CheckDate,a.DepoDate,
		a.BankDate,a.Amount,a.TBankID,b.CityID,
		CityName=isnull(d.Name,''),ProvinceID=isnull(d.ProvinceID,''),
		City=isnull(d.ProvinceID,'')+' '+isnull(d.Name,''),
		a.Doc,DocO=a.Doc,DocIDO=a.DocID,b.AccountID,AccountName=isnull(e.Name,'')
		From [fin].[CheckFBook] a
		Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
		Left Outer Join [fin].[Currencies] c On b.CurrencyID=c.CurrencyID
		Left Outer Join [gen].[Cities] d On b.CityID=d.CityID
		Left Outer Join [acc].[Accounts] e On b.AccountID=e.AccountID
GO

Create View [fin].[vBankBook]
As
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,
		BankName=isnull(c.Name,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.CheckNum+' '+b.BankName,
		AmountDeb=case when a.IsDebit=1 then a.Amount else 0 end,
		AmountCre=case when a.IsDebit=0 then a.Amount else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckTBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=1
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,
		BankName=isnull(b.BankName,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.CheckNum,
		AmountDeb=case when a.IsDebit=1 then a.Amount else 0 end,
		AmountCre=case when a.IsDebit=0 then a.Amount else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckPBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=2
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,
		BankName=isnull(b.BankName,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.TTypeName,
		AmountDeb=case when a.IsDebit=1 then a.Amount else 0 end,
		AmountCre=case when a.IsDebit=0 then a.Amount else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[vTransTBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=3
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,
		BankName=isnull(b.BankName,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.TTypeName,
		AmountDeb=case when a.IsDebit=1 then a.Amount else 0 end,
		AmountCre=case when a.IsDebit=0 then a.Amount else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[vTransPBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=4
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,
		BankName=isnull(c.Name,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.CashName,
		AmountDeb=case when a.IsDebit=1 then a.Amount else 0 end,
		AmountCre=case when a.IsDebit=0 then a.Amount else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCashBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=5
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,
		BankName=isnull(c.Name,''),b.AccountID,AccountName=isnull(d.Name,''),
		a.TypeID,TypeName=z.ShortName,Descrip=b.Name,
		AmountDeb=case when a.IsDebit=1 then a.Amount else 0 end,
		AmountCre=case when a.IsDebit=0 then a.Amount else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[BankExpenses] b On a.TBankID=b.BExpID
		Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
		Left Outer Join [acc].[Accounts] d On b.AccountID=d.AccountID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=6
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,
		BankName=isnull(c.Name,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.Name,
		AmountDeb=case when a.IsDebit=1 then a.Amount else 0 end,
		AmountCre=case when a.IsDebit=0 then a.Amount else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[BankExpenses] b On a.TBankID=b.BExpID
		Left Outer Join [fin].[BankAccounts] c On a.BankID=c.BankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=7
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,
		BankName=isnull(b.BankName,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.CheckNum+' '+b.BankName,
		AmountDeb=case when a.IsDebit=1 then a.Amount else 0 end,
		AmountCre=case when a.IsDebit=0 then a.Amount else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[vCheckFBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=8
	Union
	Select a.DocID,a.TBankID,a.BankDate,a.BankID,
		BankName=isnull(b.BankName,''),AccountID='',AccountName='',
		a.TypeID,TypeName=z.ShortName,Descrip=b.TTypeName,
		AmountDeb=case when a.IsDebit=1 then a.Amount else 0 end,
		AmountCre=case when a.IsDebit=0 then a.Amount else 0 end
		From [fin].[BankBook] a
		Left Outer Join [fin].[vTransFBook] b On a.TBankID=b.TBankID
		Left Outer Join [fin].[BankBookTypes] z On a.TypeID=z.TypeID
		Where a.TypeID=9
GO

