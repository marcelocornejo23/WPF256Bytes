Delete From [pur].[InvTypes]
Set Identity_Insert [pur].[InvTypes] On
GO
Insert Into [pur].[InvTypes]
	(InvTypeID,name,active) values (1,'COMPRAS',1)
Insert Into [pur].[InvTypes]
	(InvTypeID,name,active) values (2,'GASTOS',1)
Set Identity_Insert [pur].[InvTypes] Off
GO

Delete From [pur].[FacTypes]
Set Identity_Insert [pur].[FacTypes] On
GO
Insert Into [pur].[FacTypes]
	(FacTypeID,name,active,InvTypeID) values (1,'COMPRAS',1,1)
Insert Into [pur].[FacTypes]
	(FacTypeID,name,active,InvTypeID) values (2,'EQUIPAMIENTO',1,1)
Insert Into [pur].[FacTypes]
	(FacTypeID,name,active,InvTypeID) values (3,'SERVICIOS',1,2)
Insert Into [pur].[FacTypes]
	(FacTypeID,name,active,InvTypeID) values (4,'GASTOS',1,2)
Insert Into [pur].[FacTypes]
	(FacTypeID,name,active,InvTypeID) values (5,'INSTALACIONES',1,2)
Set Identity_Insert [pur].[FacTypes] Off
GO

Delete From pur.FacTypeSupp
Delete From [pur].[Suppliers]
Set Identity_Insert [pur].[Suppliers] On
Insert Into [pur].[Suppliers]
	(SupplierID,Name,Active,AdmDoc,SuppTypeID,TaxName,Cuit,IvaID,
		PayTypeID,DaysExp,DaysFin,GciaTypeID,GciaInsc,IngBTypeID,
		IngBInsc,AccDeuID,AccAcrID,
		Cai,CaiExp,BankID,BankAccount,CBU,AddressStreet,
		AddressNumber,AddressFloor,AddressNote,CityID,
		PostalCode,Email,Phone,Fax,Contact,Schedule,
		Note,Discount1,Discount2,DiscFinc,
		VacationsDateIni,VacationsDateEnd,CreUser,CreDate)
	Select SupplierID,Name,Active,AdmDoc=0,SuppTypeID,TaxName,Cuit,IvaID,
		PayTypeID=1,DaysExp,DaysFin=0,GciaTypeID=GciaType,GciaInsc='',
		IngBTypeID=RetIBType,IngBInsc='',
		AccDeuID=AccountDeuID,AccAcrID=AccountAcrID,
		Cai,CaiExp,BankID=0,BankAccount='',CBU='',AddressStreet=Address,
		AddressNumber='',AddressFloor='',AddressNote='',CityID,
		PostalCode,Email,Phone,Fax,Contact='',Schedule='',
		Note,Discount1=disc1,Discount2=disc2,DiscFinc=0,
		VacationsDateIni=null,VacationsDateEnd=null,
		UpdUser,UpdDate
		From [WS02].[ERP256Bytes].[Purchasing].[Suppliers]
Set Identity_Insert [pur].[Suppliers] Off
GO

Delete From pur.FacTypeSupp
Insert Into pur.FacTypeSupp
	(SupplierID,Active,IsDefault,AccAcrID,FacTypeID)
	Select a.SupplierID,1,1,'',FacTypeID=1
		From pur.Suppliers a
		Where a.AccDeuID='2110000'
Insert Into pur.FacTypeSupp
	(SupplierID,Active,IsDefault,AccAcrID,FacTypeID)
	Select a.SupplierID,1,0,'',FacTypeID=2
		From pur.Suppliers a
		Where a.AccDeuID='2110000'
Insert Into pur.FacTypeSupp
	(SupplierID,Active,IsDefault,AccAcrID,FacTypeID)
	Select a.SupplierID,1,1,'',
		FacTypeID=case 
			when a.AccAcrID in ('1530000','5210000') then 5
			when a.AccAcrID in ('1530000','5250000','5270000','5302700','5340000','5350000','5390000') then 4
			else 3 end
		From pur.Suppliers a
		Left Outer Join acc.Accounts b on a.AccAcrID=b.AccountID	
		Where a.AccDeuID<>'2110000'
GO
	
Delete From pur.SupplierTypes
Set Identity_insert pur.SupplierTypes On
Insert Into pur.SupplierTypes
(SuppTypeID,Name) Values (1,'HARDWARE')
Insert Into pur.SupplierTypes
(SuppTypeID,Name) Values (2,'VARIOS')
Set Identity_insert pur.SupplierTypes Off
Update pur.Suppliers 
	Set CityID=case when cityid=0 then 11468 else CityID end,
		SuppTypeID=case when AccDeuID='2110000' then 1 else 2 end
From pur.Suppliers
GO

Delete From acc.TaxesSupp
-- IMPUESTO INTERNO
Insert Into acc.TaxesSupp
	(SupplierID,TaxID,Active)
	Select SupplierID,11,1
		From pur.Suppliers 
		Where AccAcrID in ('5302700','5230000')
GO
