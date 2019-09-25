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

Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (11,'SIN REMITO, FACTURA X PEDIDO')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (12,'SIN REMITO, FACTURA GLOBAL')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (13,'RTO X PED, FAC GLOBAL DIF')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (14,'RTO X PED, FAC GLOBAL DIR')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (15,'RTO X PED, FACT X RTO DIF')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (16,'RTO X PED, FACT X RTO DIR')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (17,'RTO GLOBAL, FAC X RTO DIF')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (18,'RTO GLOBAL, FAC X RTO DIR')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (19,'RTO X PED, FAC SERVICIO DIF')


Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (91,'FACTURACION SIN REMITO')
Insert Into [sal].[DocTypes]
	(DocTypeID,name) values (92,'FACTURACION DE REMITOS')
Set Identity_Insert [sal].[DocTypes] Off
GO

Delete From acc.PercepcionesIBCust
Delete From sal.FacTypeCust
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
		ATypeID,Gln,GlnActive,CreUser,CreDate)
	Select CustomerID,Name,Active,AdmDoc,CustTypeID,PayTypeID,DaysExp,
		TaxName,Cuit=case when SUBSTRING(cuit,1,7)='NOPOSEE' then '' else Cuit end,
		IvaID,GciaTypeID=0,GciaInsc='',
		IngBTypeID=PIBType,IngBInsc=IngBrutos,
		AccDeuID='',AccAcrID='',AddressStreet=Address,
		AddressNumber='',AddressFloor='',AddressNote='',CityID,
		PostalCode,Email,Phone,Fax,Contact='',Schedule='',Note,
		Discount1=disc1,Discount2=disc2,DiscFinc=0,
		VacationsDateIni=null,VacationsDateEnd=null,
		LimCredCtr=CtrLimCred,LimCredInv=LimCreSal,
		LimCredVal=limcreval,LimCredDay=limcreday,
		ATypeID=AgentID,Gln=case when substring(gln,1,4)='1111' then '' else gln end,
		GlnActie=case when Active=0 or gln='' or substring(gln,1,4)='1111' then 0 else 1 end,
		UpdUser,UpdDate
		From [WS02].[ERPBosch].[Sales].[Customers]
Set Identity_Insert [sal].[Customers] Off
GO

Delete From [sal].[LogAgentCust]
Insert Into [sal].[LogAgentCust]
	(CustomerID,LogAgentID,Active,OrdNum)
	Select a.CustomerID,b.LogAgentID,b.Active,1
		From [WS02].[ERPBosch].[Sales].[Customers] a
		Left Outer Join  [sal].[vLogAgents] b On a.LogAgentID=b.LogAgentID
		Where a.LogAgentID<>0 
			--and a.LogAgentID<>a.CustomerID
			and b.LogAgentID is not null
GO

Delete From sal.FacTypeCust
Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,AccAcrID,OrdNum)
	Values (111,1,1,'',1)
Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,AccAcrID,OrdNum)
	Values (111,2,1,'',2)	
Insert Into sal.FacTypeCust
	(CustomerID,FacTypeID,Active,AccAcrID,OrdNum)
	Values (11,2,1,'',1)
GO		
Delete From acc.PercepcionesIBCust
Insert Into acc.PercepcionesIBCust
	(CustomerID,TaxID,Tasa)
	Values (111,3,5)
Insert Into acc.PercepcionesIBCust
	(CustomerID,TaxID,Tasa)
	Values (111,4,10)
Insert Into acc.PercepcionesIBCust
	(CustomerID,TaxID,Tasa)
	Values (111,5,15)
Insert Into acc.PercepcionesIBCust
	(CustomerID,TaxID,Tasa)
	Values (11,4,10)
Insert Into acc.PercepcionesIBCust
	(CustomerID,TaxID,Tasa)
	Values (11,5,15)	
GO		


update dbo.Parameters set AccDeuID='1121000'
update sal.Customers set AccDeuID=''
GO		
