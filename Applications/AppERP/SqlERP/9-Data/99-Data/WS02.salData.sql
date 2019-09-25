Delete From [sal].[InvTypes]
Set Identity_Insert [sal].[InvTypes] On
GO
Insert Into [sal].[InvTypes]
	(InvTypeID,name,active) values (1,'PRIVADO',1)
Set Identity_Insert [sal].[InvTypes] Off
GO

Delete From [sal].[FacTypes]
Set Identity_Insert [sal].[FacTypes] On
Insert Into [sal].[FacTypes]
	(FacTypeID,InvTypeID,name,active,accacrid) values (1,1,'FACTURACION GENERAL',0,'4140000')
Insert Into [sal].[FacTypes]
	(FacTypeID,InvTypeID,name,active,accacrid) values (2,1,'FACTURACION SERVICIOS',1,'4120000')
Insert Into [sal].[FacTypes]
	(FacTypeID,InvTypeID,name,active,accacrid) values (3,1,'FACTURACION EQUIPOS',1,'4110000')
Insert Into [sal].[FacTypes]
	(FacTypeID,InvTypeID,name,active,accacrid) values (4,1,'FACTURACION SOFTWARE',1,'4130000')
Set Identity_Insert [sal].[FacTypes] Off
GO

Delete From [sal].[DocTypes]
Set Identity_Insert [sal].[DocTypes] On
GO
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (01,'PRODUCTOS Y SERVICIOS')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (02,'CHEQUES RECHAZADOS')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (03,'CHEQUES DEVUELTOS')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (04,'DESCUENTOS FINANCIEROS')
Set Identity_Insert [sal].[DocTypes] Off
GO

Delete From acc.PercepcionesIBCust
Delete From [sal].[Customers]
GO
Set Identity_Insert [sal].[Customers] On
Insert Into [sal].[Customers]
	(CustomerID,Name,Active,AdmDoc,CustTypeID,PayTypeID,DaysExp,
		TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
		IngBTypeID,IngBInsc,AccDeuID,AccAcrID,AddressStreet,
		AddressNumber,AddressFloor,AddressNote,CityID,
		PostalCode,Email,Phone,Fax,Contact,Schedule,Note,
		Discount1,Discount2,DiscFinc,
		VacationsDateIni,VacationsDateEnd,
		LimCredCtr,LimCredInv,LimCredVal,LimCredDay,
		CreUser,CreDate)
	Select CustomerID,Name,Active,AdmDoc=1,CustTypeID,PayTypeID,DaysExp,
		TaxName,Cuit=case when SUBSTRING(cuit,1,7)='NOPOSEE' then '' else Cuit end,
		IvaID,GciaTypeID=0,GciaInsc='',
		IngBTypeID=PIBType,IngBInsc='',
		AccDeuID='',AccAcrID='',AddressStreet=Address,
		AddressNumber='',AddressFloor='',AddressNote='',CityID,
		PostalCode,Email,Phone,Fax,Contact='',Schedule='',Note,
		Discount1=disc1,Discount2=disc2,DiscFinc=0,
		VacationsDateIni=null,VacationsDateEnd=null,
		LimCredCtr=0,LimCredInv=0,
		LimCredVal=0,LimCredDay=0,
		UpdUser,UpdDate
		From [WS02].[ERP256Bytes].[Sales].[Customers]
Set Identity_Insert [sal].[Customers] Off
GO

Delete From sal.FacTypeCust
Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,AccAcrID,OrdNum)
	Select a.CustomerID,1,1,'',0
		From sal.Customers a
		Where a.CustomerID not in (19,39)
Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,IsDefault,AccAcrID,OrdNum)
	Values (19,2,1,1,'',0)
Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,IsDefault,AccAcrID,OrdNum)
	Values (19,3,1,0,'',0)
Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,IsDefault,AccAcrID,OrdNum)
	Values (19,4,1,0,'',0)
Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,IsDefault,AccAcrID,OrdNum)
	Values (39,3,1,1,'',0)
Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,IsDefault,AccAcrID,OrdNum)
	Values (39,2,1,0,'',0)
Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,IsDefault,AccAcrID,OrdNum)
	Values (39,4,1,0,'',0)
GO	

Delete From sal.CustomerTypes
Set Identity_insert sal.CustomerTypes On
Insert Into sal.CustomerTypes 
(CustTypeID,Name) Values (1,'CABLEVISION')
Insert Into sal.CustomerTypes 
(CustTypeID,Name) Values (2,'INDUSTRIA')
Insert Into sal.CustomerTypes 
(CustTypeID,Name) Values (3,'DROGUERIAS')
Insert Into sal.CustomerTypes 
(CustTypeID,Name) Values (4,'AUTO REPUESTOS')
Insert Into sal.CustomerTypes 
(CustTypeID,Name) Values (5,'ELECTRODOMESTICOS')
Insert Into sal.CustomerTypes 
(CustTypeID,Name) Values (6,'VARIOS')
Set Identity_insert sal.CustomerTypes Off
Update sal.Customers
	Set CustTypeID=case 
		when CustomerID in (1,11) then 1
		when CustomerID in (2,20) then 2
		when CustomerID in (3,5,9,10,18,19,22,23,24,25,30,31,32,33,36,39) then 3
		when CustomerID in (7,12) then 4
		when CustomerID in (13) then 5
		else 6 end
From sal.Customers
GO
