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
		VacationsDateIni,VacationsDateEnd,
		ATypeID,Gln,GlnActive,CreUser,CreDate)
	Select SupplierID,Name,Active,AdmDoc,SuppTypeID,TaxName,Cuit,IvaID,
		PayTypeID=1,DaysExp,DaysFin=0,GciaTypeID=GciaType,GciaInsc='',
		IngBTypeID=RetIBType,IngBInsc=InscIngBrutos,
		AccDeuID=AccountDeuID,AccAcrID=AccountAcrID,
		Cai,CaiExp,BankID=0,BankAccount='',CBU='',AddressStreet=Address,
		AddressNumber='',AddressFloor='',AddressNote='',CityID,
		PostalCode,Email,Phone,Fax,Contact='',Schedule='',
		Note,Discount1=disc1,Discount2=disc2,DiscFinc=0,
		VacationsDateIni=null,VacationsDateEnd=null,
		ATypeID=AgentID,Gln=case when substring(gln,1,4)='1111' then '' else gln end,
		GlnActie=case when Active=0 or gln='' or substring(gln,1,4)='1111' then 0 else 1 end,
		UpdUser,UpdDate
		From [WS02].[ERPBosch].[Purchasing].[Suppliers]
Set Identity_Insert [pur].[Suppliers] Off
GO

Update [pur].[Suppliers] set atypeid=case when supplierid in (47,55,312,383) then 1 else 5 end
	From [pur].[Suppliers]
	Where gln<>'' and atypeid=0

Insert Into pur.FacTypeSupp
	(SupplierID,FacTypeID,Active,AccAcrID,OrdNum)
	Values (443,1,1,'',0)	
GO		

Delete From pur.LogAgentSupp
Insert Into pur.LogAgentSupp
	(SupplierID,LogAgentID,Active)
	Select a.SupplierID,a.LogAgentID,isnull(b.Active,0)
		From [WS02].[ERPBosch].[Purchasing].[Receivings] a
		Left Outer Join [WS02].[ERPBosch].[Purchasing].[Suppliers] b On a.LogAgentID=b.SupplierID
		Group By a.SupplierID,a.LogAgentID,b.Active
GO
Delete From pur.LaboratoriesSupp
Insert Into pur.LaboratoriesSupp
	(SupplierID,LaboratoryID,SuppPayID,Active)
	Select a.SupplierID,f.LaboratoryID,a.SuppInvID,isnull(b.Active,0)
		From [WS02].[ERPBosch].[Purchasing].[Receivings] a
		Left Outer Join [WS02].[ERPBosch].[Purchasing].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [WS02].[ERPBosch].[Purchasing].[ReceivingDetails] e On a.DocID=e.DocID 
		Left Outer Join [WS02].[ERPBosch].[Products].[Products] f On e.ProductID=f.ProductID
		Group By a.SupplierID,f.LaboratoryID,a.SuppInvID,b.Active
GO	
