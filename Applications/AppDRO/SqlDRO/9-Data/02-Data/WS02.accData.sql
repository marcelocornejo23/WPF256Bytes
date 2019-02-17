Delete From acc.Accounts
GO
Insert Into acc.Accounts
	(accountid,name,active,entries)
	Select accountid,
		name=case when SUBSTRING(name,1,1)='_' then SUBSTRING(name,2,29) 
			when SUBSTRING(name,1,3)='[X.' then substring(Name,4,LEN(rtrim(name))-4)
			else Name end,
		active=case when SUBSTRING(name,1,2)='[X' then 0 else 1 end,
		entries	
		From [WS02].[ERPBosch].[Accounting].[Accounts]
GO
Delete From pur.AdmDocTypes 
insert into pur.AdmDocTypes 
	(AdmDocID,SuppTypeID,IsRequired)
	Select b.AdmDocID,a.SuppTypeID,1
	From pur.SupplierTypes a
	Cross Apply gen.AdmDocs b 
GO

Delete From sal.AdmDocTypes
insert into sal.AdmDocTypes 
	(AdmDocID,CustTypeID,IsRequired)
	Select b.AdmDocID,a.CustTypeID,1
	From sal.CustomerTypes a
	Cross Apply gen.AdmDocs b 
GO



Delete From [acc].[Accounts] Where AccountID 
	In ('1132600','1132700','2113070','2113410','2113420','20113430')
Insert Into [acc].[Accounts]
	(AccountID,Name,Active,Entries) values ('1132600','PERCEPCION IB BSAS',1,1)
Insert Into [acc].[Accounts]
	(AccountID,Name,Active,Entries) values ('1132700','PERCEPCION IB CATAMARCA',1,1)
Insert Into [acc].[Accounts]
	(AccountID,Name,Active,Entries) values ('2113070','PERCEPCION DE IVA',1,1)
Insert Into [acc].[Accounts]
	(AccountID,Name,Active,Entries) values ('2113410','PERCEPCION IB STA.FE',1,1)
Insert Into [acc].[Accounts]
	(AccountID,Name,Active,Entries) values ('2113420','PERCEPCION IB CAP.FED',1,1)
Insert Into [acc].[Accounts]
	(AccountID,Name,Active,Entries) values ('2113430','PERCEPCION IB E.RIOS',1,1)
GO						

Delete From acc.Taxes
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[acc].[Taxes]', RESEED, 0)
GO
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IVA DEBITO FISCAL','IVA',1,1,1,1,'2113010')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCION IVA DEBITO','Percepcion IVA',0,1,1,2,'2113070')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCION ING.BRUTOS SANTA FE','Per.IB. Sta.Fe',1,1,1,3,'2113410')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCION ING.BRUTOS CAPITAL FEDERAL','Per.IB. Cap.Fed',1,1,1,3,'2113420')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCION ING.BRUTOS ENTRE RIOS','Per.IB. E.Rios',1,1,1,3,'2113430')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCIONES MUNICIPALES','Per. Municipal',0,0,1,4,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IMPUESTOS INTERNOS','Imp. Internos',0,0,1,5,'')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('OTROS TRIBUTOS','Otros Tributos',0,0,1,6,'')		
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('ADELANTOS','Adelantos',0,0,1,7,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IVA CREDITO FISCAL','IVA',1,1,2,1,'1131100')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCION IVA CREDITO','Percepcion IVA',0,1,2,2,'1131200')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RET/PER ING.BRUTOS BUENOS AIRES','Per.IB BsAs',1,0,2,3,'1132600')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RET/PER ING.BRUTOS CATAMARCA','Per.IB Catamarca',1,0,2,3,'1132700')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RET/PER ING.BRUTOS SANTA FE','Per.IB. Sta.Fe',1,0,2,3,'1132400')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('PERCEPCIONES MUNICIPALES','Per. Municipal',0,0,2,4,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IMPUESTOS INTERNOS','Imp. Intenrnos',1,0,2,5,'')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IMPUESTO COMBUSTIBLE/DIOX','Imp.Comb/Diox',1,0,2,6,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('LEY 5110','Ley 5110',1,0,2,6,'')		
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('ADELANTOS','Adelantos',0,0,2,7,'')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('IVA FACTURADO','Iva Facturado',0,0,2,8,'')		
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RETENCION DE GANANCIAS','Ret. Ganancias',1,0,3,9,'1132200')	
GO

Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RET/PER ING.BRUTOS SAN JUAN','Ret.IB S.Juan',1,0,3,10,'1316018')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RET/PER ING.BRUTOS SAN LUIS','Ret.IB S.Luis',1,0,3,10,'1316019')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RET/PER ING.BRUTOS LA RIOJA','Ret.IB LaRioja',1,0,3,10,'1316012')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RET/PER ING.BRUTOS MENDOZA','Ret.IB Mendoza',1,0,3,10,'1316013')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RETENCION DE IVA','Retencion IVA',1,0,3,11,'1313000')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RETENCION DE GANANCIAS','Ret. Ganancias',1,1,4,9,'2303000')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RETENCION ING.BRUTOS SANTA FE','Ret.IB. Sta.Fe',1,1,4,10,'2307021')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RETENCION ING.BRUTOS CAPITAL FEDERAL','Ret.IB. Cap.Fed',1,1,4,10,'2307002')
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RET/PER ING.BRUTOS SANTA FE','Ret.IB. Sta.Fe',1,0,5,10,'1316021')	
Insert Into [acc].[Taxes] (Name,ShortName,Active,General,TaxGroupID,TaxTypeID,AccountID)
	Values ('RET/PER ING.BRUTOS CORDOBA','Ret.IB. Cordoba',1,0,5,10,'1316006')	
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
GO
Insert Into acc.ParIngBrutos
	(ProvinceID,TaxPerID,TaxRetID)
	Select ProvinceID,0,0 From gen.Provinces
GO
update acc.ParIngBrutos set AccVtaID='4210090' from acc.ParIngBrutos where ProvinceID='BA'
update acc.ParIngBrutos set AccVtaID='4210010' from acc.ParIngBrutos where ProvinceID='CF'
update acc.ParIngBrutos set AccVtaID='4210120' from acc.ParIngBrutos where ProvinceID='CA'
update acc.ParIngBrutos set AccVtaID='4210040' from acc.ParIngBrutos where ProvinceID='CH'
update acc.ParIngBrutos set AccVtaID='4210130' from acc.ParIngBrutos where ProvinceID='CB'
update acc.ParIngBrutos set AccVtaID='4210020' from acc.ParIngBrutos where ProvinceID='CO'
update acc.ParIngBrutos set AccVtaID='4210100' from acc.ParIngBrutos where ProvinceID='CR'
update acc.ParIngBrutos set AccVtaID='4210080' from acc.ParIngBrutos where ProvinceID='ER'
update acc.ParIngBrutos set AccVtaID='4210060' from acc.ParIngBrutos where ProvinceID='FO'
update acc.ParIngBrutos set AccVtaID='4210140' from acc.ParIngBrutos where ProvinceID='JU'
update acc.ParIngBrutos set AccVtaID='4210150' from acc.ParIngBrutos where ProvinceID='LP'
update acc.ParIngBrutos set AccVtaID='4210160' from acc.ParIngBrutos where ProvinceID='LR'
update acc.ParIngBrutos set AccVtaID='4210170' from acc.ParIngBrutos where ProvinceID='ME'
update acc.ParIngBrutos set AccVtaID='4210050' from acc.ParIngBrutos where ProvinceID='MI'
update acc.ParIngBrutos set AccVtaID='4210180' from acc.ParIngBrutos where ProvinceID='NE'
update acc.ParIngBrutos set AccVtaID='4210070' from acc.ParIngBrutos where ProvinceID='RN'
update acc.ParIngBrutos set AccVtaID='4210190' from acc.ParIngBrutos where ProvinceID='SA'
update acc.ParIngBrutos set AccVtaID='4210200' from acc.ParIngBrutos where ProvinceID='SJ'
update acc.ParIngBrutos set AccVtaID='4210210' from acc.ParIngBrutos where ProvinceID='SL'
update acc.ParIngBrutos set AccVtaID='4210220' from acc.ParIngBrutos where ProvinceID='SC'	
update acc.ParIngBrutos set AccVtaID='4210030' from acc.ParIngBrutos where ProvinceID='SF'
update acc.ParIngBrutos set AccVtaID='4210240' from acc.ParIngBrutos where ProvinceID='SE'
update acc.ParIngBrutos set AccVtaID='4210230' from acc.ParIngBrutos where ProvinceID='TR'
update acc.ParIngBrutos set AccVtaID='4210110' from acc.ParIngBrutos where ProvinceID='TU'	
GO

Update acc.ParIngBrutos set AgentPer=1,TaxPerID=3,AgentRet=1,TaxRetID=28,
	Tasa1Per=0.5,IMin1Per=1000,Tasa2Per=2.5,IMin2Per=500,
	Tasa1Ret=3,IMin1Ret=2000,Tasa2Ret=10,IMin2Ret=3000 
	From acc.ParIngBrutos Where ProvinceID='SF'
Update acc.ParIngBrutos set AgentPer=1,TaxPerID=4,AgentRet=1,TaxRetID=29,
	Tasa1Per=2,IMin1Per=0,Tasa2Per=2.5,IMin2Per=0,
	Tasa1Ret=5,IMin1Ret=0,Tasa2Ret=7,IMin2Ret=0 
	From acc.ParIngBrutos Where ProvinceID='CF'	
Update acc.ParIngBrutos set AgentPer=1,TaxPerID=5,AgentRet=0,TaxRetID=0,
	Tasa1Per=10,IMin1Per=0,Tasa2Per=14,IMin2Per=0
	From acc.ParIngBrutos Where ProvinceID='ER'	
GO		
