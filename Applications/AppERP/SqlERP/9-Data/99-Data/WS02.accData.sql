Delete From acc.Accounts
GO
Insert Into acc.Accounts
	(accountid,name,active,entries)
	Select accountid,name,1,entries	
		From [WS02].[ERP256Bytes].[Accounting].[Accounts]
Update acc.Accounts 
	Set accountid='4140000',Name='VENTAS GENERAL'
	From acc.Accounts Where AccountID='4110011'
GO

Delete From pur.AdmDocTypes 
insert into pur.AdmDocTypes (AdmDocID,SuppTypeID,IsRequired) values (1,1,1)
insert into pur.AdmDocTypes (AdmDocID,SuppTypeID,IsRequired) values (2,1,1)
insert into pur.AdmDocTypes (AdmDocID,SuppTypeID,IsRequired) values (3,1,1)
insert into pur.AdmDocTypes (AdmDocID,SuppTypeID,IsRequired) values (1,2,1)
insert into pur.AdmDocTypes (AdmDocID,SuppTypeID,IsRequired) values (2,2,1)
GO

Delete From sal.AdmDocTypes
insert into sal.AdmDocTypes (AdmDocID,CustTypeID,IsRequired) values (1,1,1)
insert into sal.AdmDocTypes (AdmDocID,CustTypeID,IsRequired) values (2,1,1)
insert into sal.AdmDocTypes (AdmDocID,CustTypeID,IsRequired) values (3,1,1)
insert into sal.AdmDocTypes (AdmDocID,CustTypeID,IsRequired) values (1,2,1)
insert into sal.AdmDocTypes (AdmDocID,CustTypeID,IsRequired) values (2,2,1)
GO

Delete From acc.Taxes
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[acc].[Taxes]', RESEED, 0)
GO
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IVA DEBITO FISCAL','IVA',1,1,1,1,'2301700')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCION IVA DEBITO','Percepcion IVA',0,1,1,2,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCIONES MUNICIPALES','Per. Municipal',0,0,1,4,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IMPUESTOS INTERNOS','Imp. Internos',0,0,1,5,'')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('OTROS TRIBUTOS','Otros Tributos',0,0,1,6,'')		
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('ADELANTOS','Adelantos',0,0,1,7,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IVA CREDITO FISCAL','IVA',1,1,2,1,'1307000')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCION IVA CREDITO','Percepcion IVA',1,1,2,2,'1309000')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCIONES MUNICIPALES','Per. Municipal',0,0,2,4,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IMPUESTOS INTERNOS','Imp. Internos',1,0,2,5,'')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IMPUESTO COMBUSTIBLE/DIOX','Imp.Comb/Diox',1,0,2,6,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('LEY 5110','Ley 5110',1,0,2,6,'')		
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('ADELANTOS','Adelantos',0,0,2,7,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IVA FACTURADO','Iva Facturado',0,0,2,8,'')		
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RETENCION DE GANANCIAS','Ret. Ganancias',1,0,3,9,'2301500')	
GO
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RET/PER ING.BRUTOS SANTA FE','Ret.IB Sta.Fe',1,0,3,10,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RETENCION DE IVA','Retencion IVA',1,0,3,11,'1313000')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RETENCION DE GANANCIAS','Ret. Ganancias',1,1,4,9,'2303000')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RETENCION ING.BRUTOS SANTA FE','Ret.IB. Sta.Fe',1,1,4,10,'2307021')	

Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IVA CREDITO FISCAL BANC.','IVA Banco',1,1,5,6,'1322000')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IMPUESTO DEBITOS/CREDITOS','Imp. Deb/Cre',1,1,5,12,'5460000')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('COMISION RESUMEN','Comision',1,1,5,12,'5460000')		
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('CHEQUE DEVUELTO RECIBIDO','Chq.Dev.Rec',1,1,5,12,'5460000')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('CHEQUE DEVUELTO EMITIDO','Chq.Dev.Emi',1,1,5,12,'5460000')			

Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCION ING.BRUTOS SANTA FE','Per.IB. Sta.Fe',1,1,2,3,'2306000')
GO


--Select a.TaxGroupID,TaxGroupName=c.Name,a.TaxTypeID,TaxTypeName=b.Name,a.Active,
--	a.TaxID,a.Name,a.ShortName,a.General,a.AccountID,AccountName=isnull(d.Name,'')
--	From acc.Taxes a
--	Left Outer Join acc.TaxTypes b On a.TaxTypeID=b.TaxTypeID
--	Left Outer Join acc.TaxGroups c On a.TaxGroupID=c.TaxGroupID
--	Left Outer Join acc.Accounts d On a.AccountID=d.AccountID
--	Order By a.TaxGroupID,a.TaxTypeID,a.Name
--GO


Delete From acc.ParIngBrutos
Insert Into acc.ParIngBrutos
	(ProvinceID,TaxPerID,TaxRetID,AccVtaID)
	Select a.ProvinceID,0,0,'4140000'
		From gen.Provinces a
GO

Insert Into acc.Accounts
	(AccountID,Name,Active,Entries,Enabled)
	Values ('1306000','IMPUESTOS INTERNOS',1,1,1)
Update acc.Taxes Set AccountID='1306000'
	From acc.Taxes Where TaxID=10
Insert Into acc.Accounts
	(AccountID,Name,Active,Entries,Enabled)
	Values ('1308000','IMPUESTOS COMB/DIOX',1,1,1)
Update acc.Taxes Set AccountID='1308000'
	From acc.Taxes Where TaxID=11
GO
