IF EXISTS(SELECT 1 from sys.views where name='vProductDrugs' and type='v')
	DROP VIEW [alf].[vProductDrugs]
GO

Create View [alf].[vProductDrugs]
As
	Select a.PDrugID,a.DrugID,a.Power,a.MUnitID,a.DosageID,a.AMethID,
		DrugName=ISNULL(b.Name,''),DosageName=ISNULL(c.Name,''),
		MUnitName=ISNULL(d.Name,''),AMethName=ISNULL(e.Name,'')
		From [alf].[ProductDrugs] a
		Left Outer Join [alf].[Drugs] b On a.DrugID=b.DrugID
		Left Outer Join [alf].[DosageForms] c On a.DosageID=c.DosageID
		Left Outer Join [alf].[UnitsOfMeasurement] d On a.MUnitID=d.MUnitID
		Left Outer Join [alf].[AdministrationMethods] e On a.AMethID=e.AMethID
GO

IF EXISTS(SELECT 1 from sys.views where name='vBatchs' and type='v')
	DROP VIEW [pro].[vBatchs]
GO

Create View [pro].[vBatchs]
As
	Select a.BatchID,a.Batch,a.Active,a.Enabled,a.VtoDate,a.ProductID,
		ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
		a.Gtin,a.BarCode,a.Troquel,a.ExpDate,
		BatchLength=len(rtrim(a.Batch)),
		a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
		From [pro].[Batchs] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
GO

IF EXISTS(SELECT 1 from sys.views where name='vProdPacks' and type='v')
	DROP VIEW [pro].[vProdPacks]
GO

Create View [pro].[vProdPacks]
As
	Select a.PackID,a.Active,a.Enabled,a.ProductID,
		ProductName=b.Name,b.Detail,a.Cancel,
		a.LabelCode,a.BatchID,
		BatchName=isnull(c.Batch,''),BarCode=isnull(c.BarCode,''),
		c.VtoDate,a.UnitPack,
		a.StockID,StockName=d.Name,
		a.WareHID,WareHName=e.Name
		From [pro].[ProdPacks] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
GO

IF EXISTS(SELECT 1 from sys.views where name='vProdSerials' and type='v')
	DROP VIEW [pro].[vProdSerials]
GO

Create View [pro].[vProdSerials]
As
Select a.SerialID,a.Active,a.Enabled,a.PackID,a.ProductID,
	ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
	a.BatchID,BatchName=isnull(c.Batch,''),c.VtoDate,
	a.SerieLength,BatchLength=len(Rtrim(c.Batch)),
	a.StockID,StockName=d.Name,a.WareHID,WareHName=e.Name,
	a.TraceCode,a.LabelCode,a.SNTInf,a.Labelled,a.Doc,a.IngID,
	c.Gtin,c.Troquel,c.BarCode,a.UnitItem,
	a.CreUser,a.CreDate,a.UpdUser,a.UpdDate,
	LaboratoryName=ISNULL(f.Name,''),DrugName=ISNULL(g.Name,'')
	From [pro].[ProdSerials] a
	Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
	Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
	Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
	Left Outer Join [sto].[WareHouses] e On a.WareHID=e.WareHID
	Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
	Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
GO

IF EXISTS(SELECT 1 from sys.views where name='vProdSeries' and type='v')
	DROP VIEW [pro].[vProdSeries]
GO

Create View [pro].[vProdSeries]
As
Select a.SerialID,a.SerieLength,a.UnitItem,a.ProductID,
	ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
	a.BatchID,BatchName=isnull(c.Batch,''),c.VtoDate,
	BatchLength=len(Rtrim(c.Batch)),c.Gtin,c.BarCode,
	a.TraceCode,a.LabelCode,a.SNTInf,a.Labelled,
	a.Active,a.Enabled
	From [pro].[ProdSerials] a
	Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
	Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
GO

IF EXISTS(SELECT 1 from sys.views where name='vProducts' and type='v')
	DROP VIEW [pro].[vProducts]
GO

Create View [pro].[vProducts]
As
	Select a.*,
		LaboratoryName=isnull(b.name,''),
		DrugName=isnull(c.name,''),
		DosageName=isnull(d.name,''),
		DosageUnit=case when isnull(d.singular,'')='' then isnull(d.name,'') else d.singular end,
		MUnitName=isnull(e.name,'')
		From [pro].[Products] a
		Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
		Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
		Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
		Left Outer Join [alf].[UnitsOfMeasurement] e On a.MUnitID=e.MUnitID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDosDevolutions' and type='v')
	DROP VIEW [pur].[vDosDevolutions]
IF EXISTS(SELECT 1 from sys.views where name='vDopDevolutions' and type='v')
	DROP VIEW [pur].[vDopDevolutions]
IF EXISTS(SELECT 1 from sys.views where name='vDocDevolutions' and type='v')
	DROP VIEW [pur].[vDocDevolutions]
IF EXISTS(SELECT 1 from sys.views where name='vDevolutions' and type='v')
	DROP VIEW [pur].[vDevolutions]
GO

Create View [pur].[vDevolutions]
As
	Select a.docid,a.doctyp,a.stockid,a.warehid,a.docdate,
		a.Supplierid,SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.eventtypeid,a.logagentid,
		a.doclet,a.docpto,a.docnum,a.cai,a.caiexp,
		a.shiptypeid,a.signdispatchnotes,a.deliverypayment,
		a.priority,a.notdispatch,a.coldtype,a.largevolume,
		a.fixcarrier,a.carrierid,a.packid,a.shipid,a.shipdate,
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[Devolutions] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [pur].[vDocDevolutions]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vDevolutions] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [pur].[vDopDevolutions]
As
	Select a.DocID,b.PackID,b.ProductID
		From [pur].[Devolutions] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [pur].[vDosDevolutions]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [pur].[Devolutions] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDosDevOrders' and type='v')
	DROP VIEW [pur].[vDosDevOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDopDevOrders' and type='v')
	DROP VIEW [pur].[vDopDevOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDocDevOrders' and type='v')
	DROP VIEW [pur].[vDocDevOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDevOrders' and type='v')
	DROP VIEW [pur].[vDevOrders]
GO

Create View [pur].[vDevOrders]
As
	Select a.docid,a.doctyp,a.stockid,a.DocCauseID,a.DOrdTypeID,
		a.docdate,a.Priority,a.ingdoc,a.ingid,a.warehid,
		a.Supplierid,SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[DevOrders] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [pur].[vDocDevOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vDevOrders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [pur].[vDopDevOrders]
As
	Select a.DocID,b.PackID,b.ProductID
		From [pur].[DevOrders] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [pur].[vDosDevOrders]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [pur].[DevOrders] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
GO

IF EXISTS(SELECT 1 from sys.views where name='vLogAgents' and type='v')
	DROP VIEW [pur].[vLogAgents]
GO
Create View [pur].[vLogAgents]
As
	Select LogAgentID=a.Supplierid,LogAgentName=a.name,a.active,a.enabled,
		Address=rtrim(a.AddressStreet)+
			case when a.AddressNumber='' then '' else ' Nº '+a.AddressNumber end+
			case when a.AddressFloor=0 then '' else ' Piso '+
			Right('00'+Convert(varchar(2),a.AddressFloor),2) end,
		a.AddressNote,a.CityID,a.PostalCode,
		ProvinceID=isnull(b.ProvinceID,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		Vacations=case when VacationsDateIni is not null and VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),VacationsDateEnd,112)
			then 1 else 0 end,a.Cuit,
			a.ATypeID,a.Gln,a.GlnActive,ATypeName=isnull(c.Name,'')
		From [pur].[Suppliers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [snt].[AgentTypes] c On a.ATypeID=c.ATypeID
		Where a.ATypeID<>0
GO

IF EXISTS(SELECT 1 from sys.views where name='vDopOrders' and type='v')
	DROP VIEW [pur].[vDopOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDocOrders' and type='v')
	DROP VIEW [pur].[vDocOrders]
IF EXISTS(SELECT 1 from sys.views where name='vOrders' and type='v')
	DROP VIEW [pur].[vOrders]
GO

Create View [pur].[vOrders]
As
	Select a.docid,a.doctyp,a.stockid,a.invtypeid,a.factypeid,a.docdate,
		a.Supplierid,a.SuppPayid,a.LaboratoryID,a.Priority,
		a.paytypeid,a.DaysExp,a.DaysFin,a.DecPrice,
		SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		LaboratoryName=isnull(d.name,''),
		a.discount1,a.discount2,a.discfinc,
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[Orders] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [alf].[Laboratories] d On a.LaboratoryID=d.LaboratoryID
GO

Create View [pur].[vDocOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vOrders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [pur].[vDopOrders]
As
	Select a.DocID,b.ProductID
		From [pur].[Orders] a
		Left Outer Join [pur].[OrdersDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO


IF EXISTS(SELECT 1 from sys.views where name='vDopQuoteRequests' and type='v')
	DROP VIEW [pur].[vDopQuoteRequests]
IF EXISTS(SELECT 1 from sys.views where name='vDocQuoteRequests' and type='v')
	DROP VIEW [pur].[vDocQuoteRequests]
IF EXISTS(SELECT 1 from sys.views where name='vQuoteRequests' and type='v')
	DROP VIEW [pur].[vQuoteRequests]
GO

Create View [pur].[vQuoteRequests]
As
	Select a.docid,a.doctyp,a.stockid,a.invtypeid,a.factypeid,a.docdate,
		a.Supplierid,a.LaboratoryID,a.Priority,
		a.paytypeid,a.DaysExp,a.DaysFin,a.discfinc,a.DecPrice,
		SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		LaboratoryName=isnull(d.name,''),
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[QuoteRequests] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [alf].[Laboratories] d On a.LaboratoryID=d.LaboratoryID
GO

Create View [pur].[vDocQuoteRequests]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vQuoteRequests] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [pur].[vDopQuoteRequests]
As
	Select a.DocID,b.ProductID
		From [pur].[QuoteRequests] a
		Left Outer Join [pur].[QuoteRequestsDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDopReceivings' and type='v')
	DROP VIEW [pur].[vDopReceivings]
IF EXISTS(SELECT 1 from sys.views where name='vDocReceivings' and type='v')
	DROP VIEW [pur].[vDocReceivings]
IF EXISTS(SELECT 1 from sys.views where name='vReceivings' and type='v')
	DROP VIEW [pur].[vReceivings]
GO

Create View [pur].[vReceivings]
As
	Select a.DocID,a.DocTyp,a.StockID,a.InvTypeID,a.FacTypeID,a.DocDate,
		a.RemLet,a.RemPto,a.RemNum,a.InvLet,a.InvPto,a.InvNum,
		a.Supplierid,a.SuppPayID,a.LaboratoryID,a.LogAgentID,
		a.CarrierID,a.EventTypeID,a.Priority,
		SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		LaboratoryName=isnull(d.name,''),
		a.Note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [pur].[Receivings] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [alf].[Laboratories] d On a.LaboratoryID=d.LaboratoryID
GO

Create View [pur].[vDocReceivings]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vReceivings] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [pur].[vDopReceivings]
As
	Select a.DocID,b.ProductID
		From [pur].[Receivings] a
		Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO

IF EXISTS(SELECT 1 from sys.views where name='vSuppliers' and type='v')
	DROP VIEW [pur].[vSuppliers]
GO

Create View [pur].[vSuppliers]
As
	Select a.supplierid,a.name,a.active,a.enabled,a.supptypeid,a.paytypeid,
		a.admdoc,a.taxname,a.cuit,a.ivaid,IvaName=isnull(e.Name,''),a.gciatypeid,a.gciainsc,
		a.ingbtypeid,a.ingbinsc,a.accdeuid,a.accacrid,
		cai,caiexp,bankid,bankaccount,cbu,
		a.addressstreet,a.addressnumber,a.addressfloor,
		a.addressnote,a.cityid,a.postalcode,
		ProvinceID=isnull(b.ProvinceID,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.email,a.phone,a.fax,a.contact,a.schedule,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,
		AccDeuName=isnull(c.Name,''),AccAcrName=isnull(d.Name,''),
		DaysExp,DaysFin,Discount1,Discount2,DiscFinc,
		Vacations=case when VacationsDateIni is not null and VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),VacationsDateEnd,112)
			then 1 else 0 end,VacationsDateIni,VacationsDateEnd,
		a.InvTypeID,a.InvProd,a.NoteDoc,
		a.NoteInv,a.ATypeID,a.Gln,a.GlnActive,a.PanelGroupID
		From [pur].[Suppliers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [acc].[Accounts] c On a.AccDeuID=c.AccountID
		Left Outer Join [acc].[Accounts] d On a.AccAcrID=d.AccountID
		Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
GO

IF EXISTS(SELECT 1 from sys.views where name='vLogAgents' and type='v')
	DROP VIEW [sal].[vLogAgents]
GO

Create View [sal].[vLogAgents]
As
	Select LogAgentID=a.Customerid,LogAgentName=a.Name,a.Active,a.Enabled,
		Address=rtrim(a.AddressStreet)+
			case when a.AddressNumber='' then '' else ' Nº '+a.AddressNumber end+
			case when a.AddressFloor=0 then '' else ' Piso '+
			Right('00'+Convert(varchar(2),a.AddressFloor),2) end,
		a.AddressNote,a.Cityid,a.PostalCode,
		ProvinceID=isnull(b.ProvinceID,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		Vacations=case when VacationsDateIni is not null and VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),VacationsDateEnd,112)
			then 1 else 0 end,a.Cuit,
		NoteDel,a.ATypeID,a.Gln,a.GlnActive,ATypeName=isnull(c.Name,'')
		From [sal].[Customers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [snt].[AgentTypes] c On a.ATypeID=c.ATypeID
		Where a.ATypeID<>0
GO

IF EXISTS(SELECT 1 from sys.views where name='vAccountsManagers' and type='v')
	DROP VIEW [sal].[vAccountsManagers]
GO
Create View [sal].[vAccountsManagers]
As
	Select AManagerID=a.UserID,Name=isnull(b.UserName,''),a.Active
		From [sal].[AccountsManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
GO

IF EXISTS(SELECT 1 from sys.views where name='vBusinessAgents' and type='v')
	DROP VIEW [sal].[vBusinessAgents]
GO

Create View [sal].[vBusinessAgents]
As
	Select a.BAgentID,a.name,a.active,
		a.BAgentTypeID,BAgentTypeName=isnull(c.Name,''),
		a.note,a.upduser,a.upddate,a.creuser,a.credate
		From [sal].[BusinessAgents] a
		Left Outer Join [sal].[BusinessAgentTypes] c On a.BAgentTypeID=c.BAgentTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vCustomers' and type='v')
	DROP VIEW [sal].[vCustomers]
GO

Create View [sal].[vCustomers]
As
	Select a.Customerid,a.name,a.active,a.enabled,a.CustTypeID,
		a.paytypeid,a.daysexp,a.daysfin,a.taxname,
		a.admdoc,a.cuit,a.ivaid,IvaName=isnull(e.Name,''),a.gciatypeid,a.gciainsc,
		a.ingbtypeid,a.ingbinsc,
		accdeuid=case when a.AccDeuID='' then (Select AccDeuID From [dbo].[Parameters]) else a.AccDeuID end,
		accacrid=case when a.AccAcrID='' then (Select Top 1 AccVtaID From [acc].[ParIngBrutos] Where ProvinceID=b.ProvinceID) else a.AccAcrID end,
		a.addressstreet,a.addressnumber,a.addressfloor,
		a.addressnote,a.cityid,a.postalcode,
		ProvinceID=isnull(b.ProvinceID,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.email,a.phone,a.fax,a.contact,a.schedule,a.note,
		a.discount1,a.discount2,a.discfinc,
		a.upduser,a.upddate,a.creuser,a.credate,
		AccDeuName=isnull(c.Name,''),AccAcrName=isnull(d.Name,''),
		Vacations=case when VacationsDateIni is not null and VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),VacationsDateEnd,112)
			then 1 else 0 end,VacationsDateIni,VacationsDateEnd,
		a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,
		a.NoteInv,a.NoteDoc,a.NoteDel,a.ATypeID,a.Gln,a.GlnActive,
		a.InvTypeID,a.SPersonID,a.SManagerID,a.AManagerID,a.PListID,
		a.FinPrice,a.DocTypeID,a.RemCopies,a.InvCopies,a.InvProd,a.PanelGroupID
		From [sal].[Customers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [acc].[Accounts] c On case when a.AccDeuID='' then (Select AccDeuID From [dbo].[Parameters]) else a.AccDeuID end=c.AccountID
		Left Outer Join [acc].[Accounts] d On case when a.AccAcrID='' then (Select Top 1 AccVtaID From [acc].[ParIngBrutos] Where ProvinceID=b.ProvinceID) else a.AccAcrID end=d.AccountID
		Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDocDevOrders' and type='v')
	DROP VIEW [sal].[vDocDevOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDevOrders' and type='v')
	DROP VIEW [sal].[vDevOrders]
GO

Create View [sal].[vDevOrders]
As
	Select a.DocID,a.DocTyp,a.DevLet,a.DevID,a.StockID,a.DocDate,
		a.CustomerID,a.DOrdTypeID,a.EventTypeID,a.DocCauseID,
		a.DocSerial,a.FileName,a.Note,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate,
		CustomerName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),	DocLet=a.DevLet,
		DocPto=case when a.DevLet='R' then d.DocPto else e.DocPto end,
		DocNum=case when a.DevLet='R' then d.DocPto else e.DocNum end,
		LogAgentID=case when a.DevLet='R' then d.LogAgentID else e.LogAgentID end
		From [sal].[DevOrders] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [sal].[DispatchNotes] d On a.DevID=d.DocID and a.DevLet='R'
		Left Outer Join [sal].[Invoices] e On a.DevID=e.DocID and a.DevLet<>'R'
GO

Create View [sal].[vDocDevOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vDevOrders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

IF EXISTS(SELECT 1 from sys.views where name='vSalesManagers' and type='v')
	DROP VIEW [sal].[vSalesManagers]
GO
Create View [sal].[vSalesManagers]
As
	Select SManagerID=a.UserID,Name=isnull(b.UserName,''),a.Active,a.Enabled
		From [sal].[SalesManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
GO

IF EXISTS(SELECT 1 from sys.views where name='vSalesPersons' and type='v')
	DROP VIEW [sal].[vSalesPersons]
GO
Create View [sal].[vSalesPersons]
As
	Select SPersonID=a.UserID,Name=isnull(b.UserName,''),a.Active,a.Enabled
		From [sal].[SalesPersons] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDosAdjustmentsNeg' and type='v')
	DROP VIEW [sto].[vDosAdjustmentsNeg]
IF EXISTS(SELECT 1 from sys.views where name='vDopAdjustmentsNeg' and type='v')
	DROP VIEW [sto].[vDopAdjustmentsNeg]
IF EXISTS(SELECT 1 from sys.views where name='vDocAdjustmentsNeg' and type='v')
	DROP VIEW [sto].[vDocAdjustmentsNeg]
IF EXISTS(SELECT 1 from sys.views where name='vAdjustmentsNeg' and type='v')
	DROP VIEW [sto].[vAdjustmentsNeg]
GO

Create View [sto].[vAdjustmentsNeg]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.warehid,a.note,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		StockName=isnull(b.name,''),a.DocCauseID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[AdjustmentsNeg] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
GO

Create View [sto].[vDocAdjustmentsNeg]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vAdjustmentsNeg] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopAdjustmentsNeg]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[AdjustmentsNeg] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosAdjustmentsNeg]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[AdjustmentsNeg] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDosAdjustmentsPos' and type='v')
	DROP VIEW [sto].[vDosAdjustmentsPos]
IF EXISTS(SELECT 1 from sys.views where name='vDopAdjustmentsPos' and type='v')
	DROP VIEW [sto].[vDopAdjustmentsPos]
IF EXISTS(SELECT 1 from sys.views where name='vDocAdjustmentsPos' and type='v')
	DROP VIEW [sto].[vDocAdjustmentsPos]
IF EXISTS(SELECT 1 from sys.views where name='vAdjustmentsPos' and type='v')
	DROP VIEW [sto].[vAdjustmentsPos]
GO

Create View [sto].[vAdjustmentsPos]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.warehid,a.note,
		StockName=isnull(b.name,''),a.DocCauseID,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[AdjustmentsPos] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
GO

Create View [sto].[vDocAdjustmentsPos]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vAdjustmentsPos] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopAdjustmentsPos]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[AdjustmentsPos] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosAdjustmentsPos]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[AdjustmentsPos] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDosDesOrders' and type='v')
	DROP VIEW [sto].[vDosDesOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDopDesOrders' and type='v')
	DROP VIEW [sto].[vDopDesOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDocDesOrders' and type='v')
	DROP VIEW [sto].[vDocDesOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDesOrders' and type='v')
	DROP VIEW [sto].[vDesOrders]
GO

Create View [sto].[vDesOrders]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.warehid,a.eventtypeid,a.note,
		StockName=isnull(b.name,''),a.DocCauseID,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[DesOrders] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
GO

Create View [sto].[vDocDesOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vDesOrders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopDesOrders]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[DesOrders] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosDesOrders]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[DesOrders] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDosDestructions' and type='v')
	DROP VIEW [sto].[vDosDestructions]
IF EXISTS(SELECT 1 from sys.views where name='vDopDestructions' and type='v')
	DROP VIEW [sto].[vDopDestructions]
IF EXISTS(SELECT 1 from sys.views where name='vDocDestructions' and type='v')
	DROP VIEW [sto].[vDocDestructions]
IF EXISTS(SELECT 1 from sys.views where name='vDestructions' and type='v')
	DROP VIEW [sto].[vDestructions]
GO

Create View [sto].[vDestructions]
As
	Select a.*,SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,'')
		From [sto].[Destructions] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [sto].[vDocDestructions]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vDestructions] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopDestructions]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[Destructions] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosDestructions]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[Destructions] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDopInventories' and type='v')
	DROP VIEW [sto].[vDopInventories]
IF EXISTS(SELECT 1 from sys.views where name='vDocInventories' and type='v')
	DROP VIEW [sto].[vDocInventories]
IF EXISTS(SELECT 1 from sys.views where name='vInventories' and type='v')
	DROP VIEW [sto].[vInventories]
GO

Create View [sto].[vInventories]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.LaboratoryID,
		StockName=isnull(b.name,''),LaboratoryName=isnull(c.name,''),
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[Inventories] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
		Left Outer Join [alf].[Laboratories] c On a.LaboratoryID=c.LaboratoryID
GO

Create View [sto].[vDocInventories]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vInventories] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopInventories]
As
	Select a.DocID,b.ProductID
		From [sto].[Inventories] a
		Left Outer Join [sto].[InventoriesDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
GO


IF EXISTS(SELECT 1 from sys.views where name='vDosLosses' and type='v')
	DROP VIEW [sto].[vDosLosses]
IF EXISTS(SELECT 1 from sys.views where name='vDopLosses' and type='v')
	DROP VIEW [sto].[vDopLosses]
IF EXISTS(SELECT 1 from sys.views where name='vDocLosses' and type='v')
	DROP VIEW [sto].[vDocLosses]
IF EXISTS(SELECT 1 from sys.views where name='vLosses' and type='v')
	DROP VIEW [sto].[vLosses]
GO

Create View [sto].[vLosses]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.eventtypeid,a.note,
		StockName=isnull(b.name,''),a.DocCauseID,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[Losses] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
GO

Create View [sto].[vDocLosses]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vLosses] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopLosses]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[Losses] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosLosses]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[Losses] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDosSerOrders' and type='v')
	DROP VIEW [sto].[vDosSerOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDopSerOrders' and type='v')
	DROP VIEW [sto].[vDopSerOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDocSerOrders' and type='v')
	DROP VIEW [sto].[vDocSerOrders]
IF EXISTS(SELECT 1 from sys.views where name='vSerOrders' and type='v')
	DROP VIEW [sto].[vSerOrders]
GO

Create View [sto].[vSerOrders]
As
	Select a.docid,a.doctyp,a.docdate,a.ing,a.ingid,a.stockid,a.warehid,a.ProductID,
		ProductName=isnull(b.name,''),Detail=isnull(b.detail,''),
		a.BatchID,BatchName=isnull(c.Batch,''),c.VtoDate,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[SerOrders] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
GO

Create View [sto].[vDocSerOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vSerOrders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopSerOrders]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[SerOrders] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and b.SerialID=0
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosSerOrders]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[SerOrders] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and b.SerialID<>0
GO

IF EXISTS(SELECT 1 from sys.views where name='vDosTransfers' and type='v')
	DROP VIEW [sto].[vDosTransfers]
IF EXISTS(SELECT 1 from sys.views where name='vDopTransfers' and type='v')
	DROP VIEW [sto].[vDopTransfers]
IF EXISTS(SELECT 1 from sys.views where name='vDocTransfers' and type='v')
	DROP VIEW [sto].[vDocTransfers]
IF EXISTS(SELECT 1 from sys.views where name='vTransfers' and type='v')
	DROP VIEW [sto].[vTransfers]
GO

Create View [sto].[vTransfers]
As
	Select a.docid,a.doctyp,a.docdate,a.stockid,a.warehid,a.note,
		StockName=isnull(b.name,''),a.doccauseid,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[Transfers] a
		Left Outer Join [sto].[Stocks] b On a.StockID=b.StockID
GO

Create View [sto].[vDocTransfers]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vTransfers] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopTransfers]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[Transfers] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosTransfers]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[Transfers] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and a.WareHID=b.WareHID
GO



IF EXISTS(SELECT 1 from sys.views where name='vDosSerOrders' and type='v')
	DROP VIEW [sto].[vDosSerOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDopSerOrders' and type='v')
	DROP VIEW [sto].[vDopSerOrders]
IF EXISTS(SELECT 1 from sys.views where name='vDocSerOrders' and type='v')
	DROP VIEW [sto].[vDocSerOrders]
IF EXISTS(SELECT 1 from sys.views where name='vSerOrders' and type='v')
	DROP VIEW [sto].[vSerOrders]
GO

Create View [sto].[vSerOrders]
As
	Select a.docid,a.doctyp,a.docdate,a.ing,a.ingid,a.stockid,a.warehid,a.ProductID,
		ProductName=isnull(b.name,''),Detail=isnull(b.detail,''),
		a.BatchID,BatchName=isnull(c.Batch,''),c.VtoDate,
		a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sto].[SerOrders] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
GO

Create View [sto].[vDocSerOrders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sto].[vSerOrders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create View [sto].[vDopSerOrders]
As
	Select a.DocID,b.PackID,b.ProductID
		From [sto].[SerOrders] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and b.SerialID=0
		Group By a.DocID,b.PackID,b.ProductID
GO

Create View [sto].[vDosSerOrders]
As
	Select a.DocID,b.PackID,b.ProductID,b.SerialID
		From [sto].[SerOrders] a
		Left Outer Join [sto].[Movements] b 
			On a.DocTyp=b.Doc and a.DocID=b.DocID and b.SerialID<>0
GO

IF EXISTS(SELECT 1 from sys.views where name='vCarrierZonesDetail' and type='v')
	DROP VIEW [log].[vCarrierZonesDetail]
IF EXISTS(SELECT 1 from sys.views where name='vCarriersDest' and type='v')
	DROP VIEW [log].[vCarriersDest]
IF EXISTS(SELECT 1 from sys.views where name='vCarriers' and type='v')
	DROP VIEW [log].[vCarriers]
GO

Create View [log].[vCarriers]
As
	Select a.CarrierID,a.Name,a.ShortName,a.Active,a.Enabled,
		a.OwnCarrier,a.DirDispatch,a.DCarrierID,
		a.AddressStreet,a.AddressNumber,a.AddressFloor,
		a.CityID,a.PostalCode,a.SupplierID,
		ProvinceID=isnull(b.ProvinceID,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.Email,a.Phone,a.Fax,a.Contact,a.Note,
		a.Schedule,a.PickupTime,a.PickupRequest,
		a.DeliveryHour,a.DeliveryPayment,a.PanelGroupID,
		a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,
		a.CFri,a.CSat,a.CDay,CBox,
		a.SignDispatchNotes,a.LargeVolumes,
		a.ShipFileEmail,a.ShipFileEsp,
		a.ShipFileTxt,a.ShipFileXls,a.ShipFilePdf,
		a.ShipFileZip,a.ShipTxtHeader,a.ShipTxtSchema,
		a.ShipTxtFixed,a.ShipTxtSeparator,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [log].[Carriers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
GO

Create View [log].[vCarriersDest]
As
	Select a.CarrierID,a.Name,a.Active,a.Enabled,a.SignDispatchNotes,
		a.OwnCarrier,a.DeliveryPayment,a.DCarrierID,
		DCarrierName=case when b.Name is null then '' else b.Name end,
		DMon=case when a.DCarrierID=0 then a.DMon else b.DMon end,
		DTue=case when a.DCarrierID=0 then a.DTue else b.DTue end,
		DWed=case when a.DCarrierID=0 then a.DWed else b.DWed end,
		DThu=case when a.DCarrierID=0 then a.DThu else b.DThu end,
		DFri=case when a.DCarrierID=0 then a.DFri else b.DFri end,
		DSat=case when a.DCarrierID=0 then a.DSat else b.DSat end,
		CBox=case when a.DCarrierID=0 then a.CBox else b.CBox end,
		DirDispatch=case when a.DCarrierID=0 then a.DirDispatch else b.DirDispatch end,
		PickupTime=case when a.DCarrierID=0 then a.PickupTime else b.PickupTime end,
		PickupRequest=case when a.DCarrierID=0 then a.PickupRequest else b.PickupRequest end,
		LargeVolumes=case when (a.DCarrierID<>0 and b.LargeVolumes=1 and a.LargeVolumes=1)
			or (a.DCarrierID=0 and a.LargeVolumes=1) then 1 else 0 end
		From [log].[Carriers] a
		Left Outer Join [log].[Carriers] b On a.DCarrierID=b.CarrierID
GO

Create View [log].[vCarrierZonesDetail]
As
	Select a.CarrierID,a.CarrierZoneID,CarrierZoneName=a.Name,
		a.Active,a.Enabled,a.ZonDefault,a.PickupTime,
		ProvinceID=isnull(b.ProvinceID,''),
		CityID=isnull(b.CityID,0),
		LogType=isnull(b.LogType,''),
		LogAgentID=isnull(b.LogAgentID,0),
		RouteOrd=isnull(b.RouteOrd,0)
		From [log].[CarrierZones] a
		Left Outer Join [log].[CarrierZonesDetail] b On a.CarrierZoneID=b.CarrierZoneID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDestinationsSel' and type='v')
	DROP VIEW [log].[vDestinationsSel]
IF EXISTS(SELECT 1 from sys.views where name='vDestinationsReg' and type='v')
	DROP VIEW [log].[vDestinationsReg]
IF EXISTS(SELECT 1 from sys.views where name='vDestinationsNot' and type='v')
	DROP VIEW [log].[vDestinationsNot]
IF EXISTS(SELECT 1 from sys.views where name='vDestinationsExc' and type='v')
	DROP VIEW [log].[vDestinationsExc]
IF EXISTS(SELECT 1 from sys.views where name='vDestinationsLis' and type='v')
	DROP VIEW [log].[vDestinationsLis]
GO

Create View [log].[vDestinationsLis]
As
	Select c.ProvinceID,c.ProvinceName,a.CityID,CityName=c.name,c.PostalCode,
		LogType='',InvTypeID=0,LogAgentID=0,a.OrdNum,
		a.DestinationID,a.CarrierID,CarrierName=b.Name,
		CarrierZoneID=case 
			when d.CarrierZoneID is not null then d.CarrierZoneID
			when e.CarrierZoneID is not null then e.CarrierZoneID 
			else f.CarrierZoneID end,
		CarrierZoneName=case 
			when d.CarrierZoneName is not null then d.CarrierZoneName
			when e.CarrierZoneName is not null then e.CarrierZoneName 
			else f.CarrierZoneName end,
		b.DCarrierID,DCarrierName,
		b.DMon,b.DTue,b.DWed,b.DThu,b.DFri,a.DSat,b.CBox,
		a.CDay,a.CFri,a.CSat,a.DeliveryHour,
		b.OwnCarrier,b.DeliveryPayment,b.DirDispatch,
		PickupTime=case when d.PickupTime is null then b.PickupTime else d.PickupTime end
		From [log].[DestinationsLis] a
		Left Outer Join [log].[vCarriersDest] b On a.CarrierID=b.CarrierID
		Left Outer Join [gen].[vCities] c On a.CityID=c.CityID
		Left Outer Join [log].[vCarrierZonesDetail] d On a.CarrierID=d.CarrierID
			and c.ProvinceID=d.ProvinceID and a.CityID=d.CityID 
		Left Outer Join [log].[vCarrierZonesDetail] e On a.CarrierID=e.CarrierID
			and c.ProvinceID=e.ProvinceID 
		Left Outer Join [log].[vCarrierZonesDetail] f On a.CarrierID=f.CarrierID
			and f.ZonDefault=1				
		Where c.Active=1 and c.Enabled=1
GO

Create View [log].[vDestinationsExc]
As
Select a.CarrierID,a.Active,
	ProvinceID=case 
		when a.ProvinceID<>'' then a.ProvinceID 
		when b.CarrierID is not null then b.ProvinceID 
		when c.CarrierID is not null then c.ProvinceID 
		when d.CarrierID is not null then d.ProvinceID 
		else '' end,
	CityID=case 
		when a.CityID<>0 then a.CityID 
		when b.CarrierID is not null then b.CityID 
		when c.CarrierID is not null then c.CityID 
		when d.CarrierID is not null then d.CityID 
		else 0 end
	From [log].[DestinationsExc] a
	Left Outer Join [log].[vDestinationsLis] b On a.CarrierID=b.CarrierID
		and a.ProvinceID=b.ProvinceID and a.CityID=b.CityID
	Left Outer Join [log].[vDestinationsLis] c On a.CarrierID=c.CarrierID
		and a.ProvinceID=b.ProvinceID 	
	Left Outer Join [log].[vDestinationsLis] d On a.CarrierID=d.CarrierID
	Where a.InvTypeID=0 and a.LogType='' and a.LogAgentID=0
GO

Create View [log].[vDestinationsReg]
As
	Select c.ProvinceID,c.ProvinceName,a.CityID,CityName=c.name,c.PostalCode,
		OrdExc=case when g.CarrierID is not null then 2
			When h.CarrierID is not null then 1 else 0 end,a.OrdNum,
		a.DestinationID,a.CarrierID,CarrierName=b.Name,
		CarrierZoneID=case 
			when d.CarrierZoneID is not null then d.CarrierZoneID
			when e.CarrierZoneID is not null then e.CarrierZoneID 
			else f.CarrierZoneID end,
		CarrierZoneName=case 
			when d.CarrierZoneName is not null then d.CarrierZoneName
			when e.CarrierZoneName is not null then e.CarrierZoneName 
			else f.CarrierZoneName end,
		b.DCarrierID,b.DCarrierName,
		b.DMon,b.DTue,b.DWed,b.DThu,b.DFri,a.DSat,b.CBox,
		a.CDay,a.CFri,a.CSat,a.DeliveryHour,
		b.OwnCarrier,b.DeliveryPayment,b.DirDispatch,
		PickupTime=case when d.PickupTime is null then b.PickupTime else d.PickupTime end,
		b.PickupRequest,b.SignDispatchNotes,b.LargeVolumes
		From [log].[DestinationsLis] a
		Left Outer Join [log].[vCarriersDest] b On a.CarrierID=b.CarrierID
		Left Outer Join [gen].[vCities] c On a.CityID=c.CityID
		Left Outer Join [log].[vCarrierZonesDetail] d On a.CarrierID=d.CarrierID
			and c.ProvinceID=d.ProvinceID and a.CityID=d.CityID 
		Left Outer Join [log].[vCarrierZonesDetail] e On a.CarrierID=e.CarrierID
			and c.ProvinceID=e.ProvinceID 
		Left Outer Join [log].[vCarrierZonesDetail] f On a.CarrierID=f.CarrierID
			and f.ZonDefault=1	
		Left Outer Join [log].[vDestinationsExc] g On a.CarrierID=g.CarrierID
			and c.ProvinceID=g.ProvinceID and a.CityID=g.CityID
			and g.Active=1
		Left Outer Join [log].[DestinationsExc] h On a.CarrierID=h.CarrierID
			and c.ProvinceID=h.ProvinceID and h.CityID=0 and h.CarrierID=0
			and h.Active=1
		Where c.Active=1
GO

Create View [log].[vDestinationsNot]
As
	Select b.ProvinceID,b.ProvinceName,b.CityID,b.CityName,
		b.PostalCode,OrdExc=0,OrdNum=0,
		DestinationID=0,CarrierID=0,CarrierName='',
		DCarrierID=0,DCarrierName='',CarrierZoneID=0,CarrierZoneName='',
		DMon=0,DTue=0,DWed=0,DThu=0,DFri=0,DSat=0,CBox=0,
		CDay=0,CFri=0,CSat=0,DeliveryHour=0,
		OwnCarrier=0,DeliveryPayment=0,DirDispatch=0,PickupTime=0,
		PickupRequest=0,SignDispatchNotes=0,LargeVolumes=0
		From [sal].[Orders] a
		Left Outer Join [sal].[vLogAgents] b On a.LogAgentID=b.LogAgentID
		Left Outer Join [log].[DestinationsLis] c On b.CityID=c.CityID
		Where a.StdID=' ' and c.CityID Is Null
		Group By b.CityID,b.CityName,b.ProvinceID,b.ProvinceName,b.PostalCode 	
GO

IF EXISTS(SELECT 1 from sys.views where name='vPackages' and type='v')
	DROP VIEW [log].[vPackages]
GO

Create View [log].[vPackages]
As
	--Select PackCode=convert(char(1),a.ShipTypeID)+
	--	Right('000000000'+Convert(varchar(9),a.PackID),9)+
	--	Right('000'+Convert(varchar(3),a.Boxes),3),
	Select
		a.PackID,a.Boxes,a.BoxGeneric,a.Note,a.State,a.ReEntry,
		a.ColdType,a.LargeVolume,a.Priority,c.Urgent,
		a.CarrierID,CarrierName=b.Name,
		a.ServiceTypeID,ServiceTypeName=c.Name,
		ServiceCode=case when d.ServiceCode is not null 
			then d.ServiceCode else c.ServiceCode end,
		a.ShipTypeID,ShipTypeName=f.Name,
		b.DCarrierID,DCarrierName=isnull(g.Name,''),
		a.EntityName,a.LogAgentID,a.LogAgentName,
		f.ProvinceID,f.ProvinceName,CityName=f.Name,
		a.Address,a.PostalCode,a.AddressNote,
		a.DeliveryPayment,a.NotDispatch,
		a.UpdUser,a.UpdDate
		From [log].[Packages] a
		Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
		Left Outer Join [log].[ServiceTypes] c On a.ServiceTypeID=c.ServiceTypeID
		Left Outer Join [log].[ServiceTypesCarr] d On a.CarrierID=d.CarrierID
			and a.ServiceTypeID=d.ServiceTypeID
		Left Outer Join [log].[ShipTypes] e On a.ShipTypeID=e.ShipTypeID
		Left Outer Join [gen].[vCities] f On a.CityID=f.CityID
		Left Outer Join [log].[Carriers] g On b.DCarrierID=g.CarrierID
GO

IF EXISTS(SELECT 1 from sys.views where name='vReEntries' and type='v')
	DROP VIEW [log].[vReEntries]
IF EXISTS(SELECT 1 from sys.views where name='vPreDispatchs' and type='v')
	DROP VIEW [log].[vPreDispatchs]
IF EXISTS(SELECT 1 from sys.views where name='vPreDispatchsDetail' and type='v')
	DROP VIEW [log].[vPreDispatchsDetail]
IF EXISTS(SELECT 1 from sys.views where name='vPreShipments' and type='v')
	DROP VIEW [log].[vPreShipments]
IF EXISTS(SELECT 1 from sys.views where name='vShipmentsDetail' and type='v')
	DROP VIEW [log].[vShipmentsDetail]
IF EXISTS(SELECT 1 from sys.views where name='vShipments' and type='v')
	DROP VIEW [log].[vShipments]
GO


Create View [log].[vPreDispatchs]
As
Select a.PackID,a.UpdDate,a.DCarrierID,a.DCarrierName,
	a.CarrierID,a.CarrierName,
	a.NotDispatch,a.LogAgentName,a.EntityName,a.ReEntry,
	a.Boxes,a.ColdType,a.Urgent,a.Priority,
	a.DeliveryPayment,a.LargeVolume,a.ServiceTypeName
	From [log].[vPackages] a
	Where a.DCarrierID<>0 and a.State=' '  
GO

Create View [log].[vPreDispatchsDetail]
As
	Select PackID,SendID,Boxes=count(PackCode)
		From [log].[PreDispatchsBoxes]
		Group By PackID,SendID
GO

Create View [log].[vPreShipments]
As
Select ShipID=a.PackID,ShipDate=a.UpdDate,c.ShipTypeID,
	c.PackID,c.UpdDate,RouteOrd=0,
	c.CarrierID,c.CarrierName,
	d.CarrierZoneID,CarrierZoneName=isnull(e.Name,''),
	c.NotDispatch,c.LogAgentName,c.EntityName,c.ReEntry,
	c.ProvinceID,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
	c.AddressNote,c.Note,b.Boxes,c.ColdType,c.Urgent,c.Priority,
	c.DeliveryPayment,c.LargeVolume,c.ServiceTypeName,c.ServiceCode
	From [log].[Packages] a
	Left Outer Join [log].[vPreDispatchsDetail] b On a.PackID=b.PackID
	Left Outer Join [log].[vPackages] c On b.SendID=c.PackID
	Left Outer Join [log].[PreShipments] d On a.PackID=d.PackID
	Left Outer Join [log].[CarrierZones] e On d.CarrierZoneID=e.CarrierZoneID
	Where a.ShipTypeID=9
GO

Create View [log].[vShipmentsDetail]
As
	Select ShipID,PackID,Boxes=count(PackCode)
		From [log].[ShipmentsBoxes]
		Group By ShipID,PackID
GO

Create View [log].[vShipments]
As
Select a.ShipID,ShipDate=a.UpdDate,
	a.DPersonID,DPersonName=isnull(d.Name,''),
	c.ShipTypeID,c.PackID,c.UpdDate,
	c.CarrierID,c.CarrierName,
	a.CarrierZoneID,CarrierZoneName=isnull(f.Name,''),
	c.NotDispatch,c.LogAgentName,c.EntityName,c.ReEntry,
	c.ProvinceID,c.ProvinceName,c.CityName,c.PostalCode,c.Address,
	c.AddressNote,c.Note,b.Boxes,c.ColdType,c.Urgent,c.Priority,
	c.DeliveryPayment,c.LargeVolume,c.ServiceTypeName,c.ServiceCode,
	RouteOrd=ISNULL(e.RouteOrd,0)
	From [log].[Shipments] a
	Left Outer Join [log].[vShipmentsDetail] b On a.ShipID=b.ShipID
	Left Outer Join [log].[vPackages] c On b.PackID=c.PackID
	Left Outer Join [log].[DeliveryPerson] d On a.DPersonID=d.DPersonID
	Left Outer Join [log].[CarrierZonesDetail] e On a.CarrierZoneID=e.CarrierZoneID
	Left Outer Join [log].[CarrierZones] f On a.CarrierZoneID=f.CarrierZoneID
		--and c.LogAgentID=e.LogAgentID
GO

Create View [log].[vReEntries]
As
	Select a.REntID,a.UpdDate,b.PackCode,c.PackID,c.EntityName,c.CarrierName
		From [log].[ReEntries] a
		Left Outer Join [log].[ReEntriesBoxes] b On a.REntID=b.REntID
		Left Outer Join [log].[vPackages] c On b.PackID=c.PackID
GO

IF EXISTS(SELECT 1 from sys.views where name='vReceivings' and type='v')
	DROP VIEW [snt].[vReceivings]
IF EXISTS(SELECT 1 from sys.views where name='vDispatchNotes' and type='v')
	DROP VIEW [snt].[vDispatchNotes]
IF EXISTS(SELECT 1 from sys.views where name='vInvoices' and type='v')
	DROP VIEW [snt].[vInvoices]
IF EXISTS(SELECT 1 from sys.views where name='vPDevolutions' and type='v')
	DROP VIEW [snt].[vPDevolutions]
IF EXISTS(SELECT 1 from sys.views where name='vSDevolutions' and type='v')
	DROP VIEW [snt].[vSDevolutions]
IF EXISTS(SELECT 1 from sys.views where name='vDestructions' and type='v')
	DROP VIEW [snt].[vDestructions]
IF EXISTS(SELECT 1 from sys.views where name='vLosses' and type='v')
	DROP VIEW [snt].[vLosses]
GO

Create View [snt].[vReceivings]
As
	Select a.DocID,a.DocDate,a.RemLet,a.RemPto,a.RemNum,
		a.InvLet,a.InvPto,a.InvNum,
		EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [pur].[Receivings] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [pur].[Suppliers] c On a.LogAgentID=c.SupplierID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeTID=1 and d.ATypeSID=c.ATypeID
GO

Create View [snt].[vDispatchNotes]
As
	Select a.DocID,a.DocDate,
		RemLet=a.DocLet,RemPto=a.DocPto,RemNum=a.DocNum,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sal].[DispatchNotes] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeSID=1 and d.ATypeTID=c.ATypeID
GO

Create View [snt].[vInvoices]
As
	Select a.DocID,a.DocDate,
		RemLet='',RemPto=0,RemNum=0,
		InvLet=a.DocLet,InvPto=a.DocPto,InvNum=a.DocNum,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sal].[Invoices] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [sal].[Customers] c On a.LogAgentID=c.CustomerID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeSID=1 and d.ATypeTID=c.ATypeID
GO

Create View [snt].[vPDevolutions]
As
	Select a.DocID,a.DocDate,
		RemLet=a.DocLet,RemPto=a.DocPto,RemNum=a.DocNum,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=a.SupplierID,EntityName=isnull(b.Name,''),
		a.LogAgentID,LogAgentName=isnull(c.Name,''),
		Gln=isnull(c.Gln,''),Cuit=isnull(c.Cuit,''),
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [pur].[Devolutions] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [pur].[Suppliers] c On a.LogAgentID=c.SupplierID
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
			and d.ATypeSID=1 and d.ATypeTID=c.ATypeID
GO

Create View [snt].[vSDevolutions]
As
	Select a.DocID,a.DocDate,
		RemLet=case when c.DocLet='R' then c.DocLet else '' end,
		RemPto=case when c.DocLet='R' then c.DocPto else 0 end,
		RemNum=case when c.DocLet='R' then c.DocNum else 0 end,
		InvLet=case when c.DocLet='R' then '' else c.DocLet end,
		InvPto=case when c.DocLet='R' then 0 else c.DocPto end,
		InvNum=case when c.DocLet='R' then 0 else c.DocNum end,
		EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
		c.LogAgentID,LogAgentName=isnull(d.Name,''),
		Gln=isnull(d.Gln,''),Cuit=isnull(d.Cuit,''),
		EventID=isnull(z.EventID,0),
		EventName=isnull(z.EventName,''),EventType=isnull(z.EventType,'')
		From [sal].[Devolutions] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [sal].[vDevOrders] c On a.OrdID=c.DocID
		Left Outer Join [sal].[Customers] d On c.LogAgentID=d.CustomerID
		Left Outer Join [snt].[vEvents] z On c.EventTypeID=z.EventTypeID
			and z.ATypeTID=1 and z.ATypeSID=d.ATypeID
GO

Create View [snt].[vDestructions]
As
	Select a.DocID,a.DocDate,
		RemLet=a.DocLet,RemPto=a.DocPto,RemNum=a.DocNum,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=0,EntityName='',
		LogAgentID=0,LogAgentName='',
		Gln='',Cuit='',
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sto].[Destructions] a
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
GO

Create View [snt].[vLosses]
As
	Select a.DocID,a.DocDate,
		RemLet='',RemPto=0,RemNum=0,
		InvLet='',InvPto=0,InvNum=0,
		EntityID=0,EntityName='',
		LogAgentID=0,LogAgentName='',
		Gln='',Cuit='',
		EventID=isnull(d.EventID,0),
		EventName=isnull(d.EventName,''),EventType=isnull(d.EventType,'')
		From [sto].[Losses] a
		Left Outer Join [snt].[vEvents] d On a.EventTypeID=d.EventTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vEventGroupTypes' and type='v')
	DROP VIEW [snt].[vEventGroupTypes]
GO

Create View [snt].[vEventGroupTypes]
As
	Select a.EventGroupID,EventGroupName=a.Name,
		EventTypeID=isnull(b.EventTypeID,0),
		EventTypeName=isnull(c.Name,''),
		a.TransTypeID,TransType=case when a.TransTypeID=1 then 'SERIE'
			when a.TransTypeID=2 then 'PRODUCTO' else 'COMPROBANTE' end,
		DocType=isnull(c.DocType,'')
		From [snt].[EventGroups] a
		Left Outer Join [snt].[EventGroupTypes] b On a.EventGroupID=b.EventGroupID
		Left Outer Join [snt].[EventTypes] c On b.EventTypeID=c.EventTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vEvents' and type='v')
	DROP VIEW [snt].[vEvents]
GO

Create View [snt].[vEvents]
As
Select a.EventID,a.EventTypeID,EventTypeName=isnull(b.Name,''),
	EventType=isnull(b.DocType,''),
	EventName=case when d.name is not null and e.name is not null then 
		rtrim(b.name)+' ('+RTRIM(d.name)+'-'+RTRIM(e.name)+')' else b.Name end,
	a.ATypeNID,ATypeNName=isnull(c.name,''),
	a.ATypeSID,ATypeSName=isnull(d.name,''),
	a.ATypeTID,ATypeTName=isnull(e.name,''),
	a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
	From [snt].[Events] a
	Left Outer Join [snt].[EventTypes] b On a.EventTypeID=b.EventTypeID
	Left Outer Join [snt].[AgentTypes] c On a.ATypeNID=c.ATypeID
	Left Outer Join [snt].[AgentTypes] d On a.ATypeSID=d.ATypeID
	Left Outer Join [snt].[AgentTypes] e On a.ATypeTID=e.ATypeID
GO


IF EXISTS(SELECT 1 from sys.views where name='vEventsDoc' and type='v')
	DROP VIEW [snt].[vEventsDoc]
GO

Create View [snt].[vEventsDoc]
As
	Select a.Doc,a.SNTInf,
		a.EventTypeID,EventTypeName=b.name,
		c.ATypeNID,c.ATypeNName,
		c.ATypeSID,c.ATypeSName,
		c.ATypeTID,c.ATypeTName
		From [snt].[EventsDoc] a
		Left Outer Join [snt].[EventTypes] b On a.EventTypeID=b.EventTypeID
		Left Outer Join [snt].[vEvents] c On a.EventTypeID=c.EventTypeID
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNeg]'))
	DROP INDEX [IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsNegDetail]'))
	DROP INDEX [IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsNegDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegCancel' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[AdjustmentsNegCancel]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNegDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNegDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsNegDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsNeg' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsNeg] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsNeg]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNegDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNegDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsNeg' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsNeg]
GO

CREATE TABLE [sto].[AdjustmentsNeg](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('AN'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL default(13),
	[DocCauseID] [gen].[StdCauseID],
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsNeg] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNeg] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[AdjustmentsNeg] ADD CONSTRAINT [DF_AdjustmentsNeg_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsNeg]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNeg]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNeg))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNeg_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNeg (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[AdjustmentsNegDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyNeg] [int] NOT NULL,
	[QtyPos] [int] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsNegDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNegDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsNegDetail] ADD CONSTRAINT [DF_AdjustmentsNegDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsNegDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsNegDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsNegDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsNegDetail_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsNegDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO 

CREATE TABLE [sto].[AdjustmentsNegCancel](
	[OrdID] [gen].[DocID] NOT NULL,
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsNegCancel] PRIMARY KEY CLUSTERED 
	([OrdID] ASC, [Doc] ASC, [DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsNegCancel] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsNegCancel] ADD CONSTRAINT [DF_AdjustmentsNegCancel_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsPos_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsPos]'))
	DROP INDEX [IX_stoAdjustmentsPos_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoAdjustmentsPosDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoAdjustmentsPosDetail]'))
	DROP INDEX [IX_stoAdjustmentsPosDetail_ID_PERIOD_COLUMNS] ON [his].[stoAdjustmentsPosDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsPosDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsPosDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsPosDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AdjustmentsPos' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[AdjustmentsPos] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[AdjustmentsPos]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsPosDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsPosDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoAdjustmentsPos' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoAdjustmentsPos]
GO

CREATE TABLE [sto].[AdjustmentsPos](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('AP'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL default(7),
	[DocCauseID] [gen].[StdCauseID],
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsPos] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsPos] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[AdjustmentsPos] ADD CONSTRAINT [DF_AdjustmentsPos_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsPos]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsPos]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsPos))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsPos_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsPos (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[AdjustmentsPosDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.AdjustmentsPosDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.AdjustmentsPosDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[AdjustmentsPosDetail] ADD CONSTRAINT [DF_AdjustmentsPosDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[AdjustmentsPosDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[AdjustmentsPosDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoAdjustmentsPosDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoAdjustmentsPosDetail_ID_PERIOD_COLUMNS   
   ON his.stoAdjustmentsPosDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO 

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDesOrders_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDesOrders]'))
	DROP INDEX [IX_stoDesOrders_ID_PERIOD_COLUMNS] ON [his].[stoDesOrders]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDesOrdersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDesOrdersDetail]'))
	DROP INDEX [IX_stoDesOrdersDetail_ID_PERIOD_COLUMNS] ON [his].[stoDesOrdersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DesOrdersDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DesOrdersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[DesOrdersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DesOrders' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DesOrders] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[DesOrders]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDesOrdersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDesOrdersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDesOrders' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDesOrders]
GO

CREATE TABLE [sto].[DesOrders](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('OT'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.DesOrders] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.DesOrders] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[DesOrders] ADD CONSTRAINT [DF_DesOrders_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[DesOrders]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[DesOrders]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDesOrders))   
GO

CREATE NONCLUSTERED INDEX IX_stoDesOrders_ID_PERIOD_COLUMNS   
   ON his.stoDesOrders (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sto].[DesOrdersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[OrdID] [gen].[DocID] NOT NULL default(0),
	[Item] [int] NOT NULL default(0),
	[QtyRet] [int] NOT NULL,
	[QtyDes] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.DesOrdersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC, [OrdID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.DesOrdersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[DesOrdersDetail] ADD CONSTRAINT [DF_DesOrdersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[DesOrdersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[DesOrdersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDesOrdersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoDesOrdersDetail_ID_PERIOD_COLUMNS   
   ON his.stoDesOrdersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDestructions_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDestructions]'))
	DROP INDEX [IX_stoDestructions_ID_PERIOD_COLUMNS] ON [his].[stoDestructions]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoDestructionsDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoDestructionsDetail]'))
	DROP INDEX [IX_stoDestructionsDetail_ID_PERIOD_COLUMNS] ON [his].[stoDestructionsDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DestructionsDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[DestructionsDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[DestructionsDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Destructions' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Destructions] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Destructions]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDestructionsDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDestructionsDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoDestructions' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoDestructions]
GO

CREATE TABLE [sto].[Destructions](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('DE'),
	[DocLet] [gen].[DocLet] NOT NULL default('R'),
	[DocPto] [gen].[DocPto] NOT NULL,
	[DocNum] [gen].[DocNum] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[DocDate] [gen].[DocDate] NOT NULL,
	[SupplierID] [pur].[SupplierID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[LogAgentID] [pur].[SupplierID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[ShipTypeID] [log].[ShipTypeID] NOT NULL DEFAULT(3),
	[SignDispatchNotes] [bit] NOT NULL DEFAULT(0),
	[DeliveryPayment] [bit] NOT NULL DEFAULT(0),
	[Priority] [tinyint] NOT NULL,
	[NotDispatch] [bit] NOT NULL,
	[ColdType] [gen].[ColdType] NOT NULL,
	[LargeVolume] [bit] NOT NULL,
	[FixCarrier] [bit] NOT NULL,
	[CarrierID] [log].[CarrierID] NOT NULL,
	[PackID] [log].[PackID] NOT NULL DEFAULT(0),
	[ShipID] [log].[ShipID] NOT NULL DEFAULT(0),
	[ShipDate] [datetime] NULL,
	[Cai] [acc].[Cai] NOT NULL,
	[CaiExp] [acc].[CaiExp] NULL,	
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Destructions] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Destructions] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Destructions] ADD CONSTRAINT [DF_Destructions_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Destructions]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Destructions]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDestructions))   
GO

CREATE NONCLUSTERED INDEX IX_stoDestructions_ID_PERIOD_COLUMNS   
   ON his.stoDestructions (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[DestructionsDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[OrdID] [gen].[DocID] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.DestructionsDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.DestructionsDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[DestructionsDetail] ADD CONSTRAINT [DF_DestructionsDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[DestructionsDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[DestructionsDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoDestructionsDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoDestructionsDetail_ID_PERIOD_COLUMNS   
   ON his.stoDestructionsDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO 

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoInventories_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoInventories]'))
	DROP INDEX [IX_stoInventories_ID_PERIOD_COLUMNS] ON [his].[stoInventories]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoInventoriesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoInventoriesDetail]'))
	DROP INDEX [IX_stoInventoriesDetail_ID_PERIOD_COLUMNS] ON [his].[stoInventoriesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'InventoriesDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[InventoriesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[InventoriesDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Inventories' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Inventories] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Inventories]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoInventoriesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoInventoriesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoInventories' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoInventories]
GO

CREATE TABLE [sto].[Inventories](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('IN'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Inventories] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Inventories] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Inventories] ADD CONSTRAINT [DF_Inventories_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Inventories]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Inventories]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoInventories))   
GO

CREATE NONCLUSTERED INDEX IX_stoInventories_ID_PERIOD_COLUMNS   
   ON his.stoInventories (ValidFrom, ValidTo, DocID);   
GO 

CREATE TABLE [sto].[InventoriesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[QtyInv] [int] NOT NULL,
	[QtySer] [int] NOT NULL,
	[QtySnt] [int] NOT NULL default(0),
	[Controlled] [bit] NOT NULL default(0),
	[Retained] [bit] NOT NULL default(0),
	[Serialized] [bit] NOT NULL default(0),
	[Labelled] [bit] NOT NULL default(0),
	[SNTInf] [bit] NOT NULL default(0),
	[ConUser] [dbo].[UserName] NOT NULL,
	[ConDate] [datetime] NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.InventoriesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [ProductID] ASC, [BatchID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.InventoriesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[InventoriesDetail] ADD CONSTRAINT [DF_InventoriesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[InventoriesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[InventoriesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoInventoriesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoInventoriesDetail_ID_PERIOD_COLUMNS   
   ON his.stoInventoriesDetail (ValidFrom, ValidTo, DocID, ProductID, BatchID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoLosses_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoLosses]'))
	DROP INDEX [IX_stoLosses_ID_PERIOD_COLUMNS] ON [his].[stoLosses]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoLossesDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoLossesDetail]'))
	DROP INDEX [IX_stoLossesDetail_ID_PERIOD_COLUMNS] ON [his].[stoLossesDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LossesDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[LossesDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[LossesDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Losses' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Losses] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Losses]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoLossesDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoLossesDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoLosses' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoLosses]
GO

CREATE TABLE [sto].[Losses](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('PE'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[EventTypeID] [snt].[EventTypeID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Losses] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Losses] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Losses] ADD CONSTRAINT [DF_Losses_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Losses]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Losses]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoLosses))   
GO

CREATE NONCLUSTERED INDEX IX_stoLosses_ID_PERIOD_COLUMNS   
   ON his.stoLosses (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sto].[LossesDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[SNTInf] [bit] NOT NULL default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.LossesDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.LossesDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[LossesDetail] ADD CONSTRAINT [DF_LossesDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[LossesDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[LossesDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoLossesDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoLossesDetail_ID_PERIOD_COLUMNS   
   ON his.stoLossesDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoMovements_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoMovements]'))
	DROP INDEX [IX_stoMovements_ID_PERIOD_COLUMNS] ON [his].[stoMovements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Movements' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Movements] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Movements]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoMovements' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoMovements]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Movements' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Movements]
GO

CREATE TABLE [sto].[Movements](
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL Default(0),
	[Ing] [gen].[Doc] NOT NULL default(''),
	[IngID] [gen].[DocID] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[PackID] [pro].[PackID] NOT NULL Default(0),
	[SNTInf] [bit] NOT NULL Default(0),
	[TransNum] [snt].[TransNum] NOT NULL Default(0),
	[UpdDate] [datetime] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Movements] PRIMARY KEY CLUSTERED 
(	[Doc] ASC, [DocID] ASC, [StockID] ASC, [WareHID] ASC, 
	[ProductID] ASC, [BatchID] ASC, [SerialID] ASC,
	[Ing] ASC, [IngID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Movements] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sto].[Movements] ADD CONSTRAINT [DF_Movements_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Movements]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Movements]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoMovements))   
GO

CREATE NONCLUSTERED INDEX IX_stoMovements_ID_PERIOD_COLUMNS   
   ON his.stoMovements (ValidFrom, ValidTo, Doc, DocID, StockID, WareHID, ProductID, BatchID, SerialID, Ing, IngID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProdExpBatchs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProdExpBatchs]'))
	DROP INDEX [IX_stoProdExpBatchs_ID_PERIOD_COLUMNS] ON [his].[stoProdExpBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdExpBatchs' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProdExpBatchs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[ProdExpBatchs]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProdExpBatchs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoProdExpBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdExpBatchs' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[ProdExpBatchs]
GO

CREATE TABLE [sto].[ProdExpBatchs](
	[StockID] [sto].[StockID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Units] [int] NOT NULL Default(0),
	[WStoCon] [int] NOT NULL Default(0),
	[WStoEti] [int] NOT NULL Default(0),
	[WStoSer] [int] NOT NULL Default(0),
	[WStoSnt] [int] NOT NULL Default(0),
	[WStoRep] [int] NOT NULL Default(0),
	[WStoRev] [int] NOT NULL Default(0),
	[WStoAut] [int] NOT NULL Default(0),
	[WRetDev] [int] NOT NULL Default(0),
	[WRetSnv] [int] NOT NULL Default(0),
	[WRetDec] [int] NOT NULL Default(0),
	[WRetDes] [int] NOT NULL Default(0),
	[WRetFal] [int] NOT NULL Default(0),
	[WRetIng] [int] NOT NULL Default(0),
	[WRetRdv] [int] NOT NULL Default(0),
	[WRetSnt] [int] NOT NULL Default(0),	
	[WStoMan] As (Units-(WStoCon+WStoEti+WStoSer+WStoSnt+WStoRep+WStoRev+WStoAut+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[QtySRes] [int] NOT NULL Default(0),
	[QtySSeg] [int] NOT NULL Default(0),
	[QtySAdj] [int] NOT NULL Default(0),
	[QtyPMan] [int] NOT NULL Default(0),
	[QtyPAut] [int] NOT NULL Default(0),
	[QtyDisp] As (Units-(QtySRes+QtySSeg+QtySAdj+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.ProdExpBatchs] PRIMARY KEY CLUSTERED 
([StockID] ASC, [ProductID] ASC, [ExpDate] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.ProdExpBatchs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sto].[ProdExpBatchs] ADD CONSTRAINT [DF_ProdExpBatchs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[ProdExpBatchs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[ProdExpBatchs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProdExpBatchs))   
GO

CREATE NONCLUSTERED INDEX IX_stoProdExpBatchs_ID_PERIOD_COLUMNS   
   ON his.stoProdExpBatchs (ValidFrom, ValidTo, StockID, ProductID, ExpDate);   
GO


IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProductBatchs_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProductBatchs]'))
	DROP INDEX [IX_stoProductBatchs_ID_PERIOD_COLUMNS] ON [his].[stoProductBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductBatchs' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProductBatchs] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[ProductBatchs]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProductBatchs' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoProductBatchs]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductBatchs' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[ProductBatchs]
GO

CREATE TABLE [sto].[ProductBatchs](
	[StockID] [sto].[StockID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[Batch] [pro].[Batch] NOT NULL,
	[ExpDate] [pro].[ExpDate] NOT NULL,
	[Units] [int] NOT NULL Default(0),
	[WStoCon] [int] NOT NULL Default(0),
	[WStoEti] [int] NOT NULL Default(0),
	[WStoSer] [int] NOT NULL Default(0),
	[WStoSnt] [int] NOT NULL Default(0),
	[WStoRep] [int] NOT NULL Default(0),
	[WStoRev] [int] NOT NULL Default(0),
	[WStoAut] [int] NOT NULL Default(0),
	[WRetDev] [int] NOT NULL Default(0),
	[WRetSnv] [int] NOT NULL Default(0),
	[WRetDec] [int] NOT NULL Default(0),
	[WRetDes] [int] NOT NULL Default(0),
	[WRetFal] [int] NOT NULL Default(0),
	[WRetIng] [int] NOT NULL Default(0),
	[WRetRdv] [int] NOT NULL Default(0),
	[WRetSnt] [int] NOT NULL Default(0),	
	[WStoMan] As (Units-(WStoCon+WStoEti+WStoSer+WStoSnt+WStoRep+WStoRev+WStoAut+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.ProductBatchs] PRIMARY KEY CLUSTERED 
([StockID] ASC, [ProductID] ASC, [BatchID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.ProductBatchs] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [sto].[ProductBatchs] ADD CONSTRAINT [DF_ProductBatchs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[ProductBatchs]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[ProductBatchs]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProductBatchs))   
GO

CREATE NONCLUSTERED INDEX IX_stoProductBatchs_ID_PERIOD_COLUMNS   
   ON his.stoProductBatchs (ValidFrom, ValidTo, StockID, ProductID, BatchID);   
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoProductStock_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoProductStock]'))
	DROP INDEX [IX_stoProductStock_ID_PERIOD_COLUMNS] ON [his].[stoProductStock]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductStock' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[ProductStock] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[ProductStock]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoProductStock' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoProductStock]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductStock' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[ProductStock]
GO

CREATE TABLE [sto].[ProductStock](
	[StockID] [sto].[StockID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[Units] [int] NOT NULL Default(0),
	[WStoCon] [int] NOT NULL Default(0),
	[WStoEti] [int] NOT NULL Default(0),
	[WStoSer] [int] NOT NULL Default(0),
	[WStoSnt] [int] NOT NULL Default(0),
	[WStoRep] [int] NOT NULL Default(0),
	[WStoRev] [int] NOT NULL Default(0),
	[WStoAut] [int] NOT NULL Default(0),
	[WRetDev] [int] NOT NULL Default(0),
	[WRetSnv] [int] NOT NULL Default(0),
	[WRetDec] [int] NOT NULL Default(0),
	[WRetDes] [int] NOT NULL Default(0),
	[WRetFal] [int] NOT NULL Default(0),
	[WRetIng] [int] NOT NULL Default(0),
	[WRetRdv] [int] NOT NULL Default(0),
	[WRetSnt] [int] NOT NULL Default(0),	
	[WStoMan] As (Units-(WStoCon+WStoEti+WStoSer+WStoSnt+WStoRep+WStoRev+WStoAut+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[QtySRes] [int] NOT NULL Default(0),
	[QtySSeg] [int] NOT NULL Default(0),
	[QtySAdj] [int] NOT NULL Default(0),
	[QtyPMan] [int] NOT NULL Default(0),
	[QtyPAut] [int] NOT NULL Default(0),
	[QtyDisp] As (Units-(QtySRes+QtySSeg+QtySAdj+
		WRetDev+WRetSnv+WRetDec+WRetDes+WRetFal+WRetIng+WRetRdv+WRetSnt)) PERSISTED,
	[QtyPOrd] [int] NOT NULL Default(0),
	[QtySOrd] [int] NOT NULL Default(0),
	[QtySMin] [int] NOT NULL Default(0),
	[QtySFal] [int] NOT NULL Default(0),
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.ProductStock] PRIMARY KEY CLUSTERED 
([StockID] ASC, [ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.ProductStock] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[ProductStock] ADD CONSTRAINT [DF_ProductStock_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[ProductStock]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[ProductStock]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoProductStock))   
GO

CREATE NONCLUSTERED INDEX IX_stoProductStock_ID_PERIOD_COLUMNS   
   ON his.stoProductStock (ValidFrom, ValidTo, StockID, ProductID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Stocks' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Stocks]
GO

CREATE TABLE [sto].[Stocks](
	[StockID] [sto].[StockID] IDENTITY(1,1) NOT NULL,
	[Name] [char](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Stocks] PRIMARY KEY CLUSTERED 
([StockID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UN_sto.Stocks] UNIQUE NONCLUSTERED 
(	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Stocks] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Stocks] ADD CONSTRAINT [DF_Stocks_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransfers_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransfers]'))
	DROP INDEX [IX_stoTransfers_ID_PERIOD_COLUMNS] ON [his].[stoTransfers]
IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IX_stoTransfersDetail_ID_PERIOD_COLUMNS' 
    AND object_id = OBJECT_ID('[his].[stoTransfersDetail]'))
	DROP INDEX [IX_stoTransfersDetail_ID_PERIOD_COLUMNS] ON [his].[stoTransfersDetail]
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransfersDetail' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[TransfersDetail] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[TransfersDetail]
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Transfers' AND TABLE_SCHEMA = 'sto')
	BEGIN
		ALTER TABLE [sto].[Transfers] SET (SYSTEM_VERSIONING = OFF) 
		DROP TABLE  [sto].[Transfers]
	END
GO
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransfersDetail' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransfersDetail]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'stoTransfers' AND TABLE_SCHEMA = 'his')
    DROP TABLE  [his].[stoTransfers]
GO

CREATE TABLE [sto].[Transfers](
	[DocID] [gen].[DocID] IDENTITY(1,1)NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL default('TR'),
	[DocDate] [gen].[DocDate] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[DocCauseID] [gen].[StdCauseID],
	[StdID] [gen].[StdID],
	[StdCauseID] [gen].[StdCauseID],
	[StdNote] [gen].[Note],
	[StdWFlowID] [gen].[StdWFlowID],
	[Note] [gen].[Note],
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Transfers] PRIMARY KEY CLUSTERED 
	([DocID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Transfers] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Transfers] ADD CONSTRAINT [DF_Transfers_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[Transfers]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[Transfers]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransfers))   
GO

CREATE NONCLUSTERED INDEX IX_stoTransfers_ID_PERIOD_COLUMNS   
   ON his.stoTransfers (ValidFrom, ValidTo, DocID);   
GO

CREATE TABLE [sto].[TransfersDetail](
	[DocID] [gen].[DocID] NOT NULL,
	[StockID] [sto].[StockID] NOT NULL default(1),
	[PackID] [pro].[PackID] NOT NULL,
	[ProductID] [pro].[ProductID] NOT NULL,
	[BatchID] [pro].[BatchID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[WareHID] [sto].[WareHID] NOT NULL,
	[Item] [int] NOT NULL default(0),
	[Quantity] [int] NOT NULL,
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.TransfersDetail] PRIMARY KEY CLUSTERED 
	([DocID] ASC, [StockID] ASC, [PackID] ASC, [ProductID] ASC, [BatchID] ASC, [WareHID] ASC, [SerialID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.TransfersDetail] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter TABLE [sto].[TransfersDetail] ADD CONSTRAINT [DF_TransfersDetail_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

ALTER TABLE [sto].[TransfersDetail]
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START HIDDEN
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END HIDDEN
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO
  
ALTER TABLE [sto].[TransfersDetail]
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.stoTransfersDetail))   
GO

CREATE NONCLUSTERED INDEX IX_stoTransfersDetail_ID_PERIOD_COLUMNS   
   ON his.stoTransfersDetail (ValidFrom, ValidTo, DocID, PackID, ProductID, BatchID, WareHID, SerialID);   
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WareHouses' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[WareHouses]
GO

CREATE TABLE [sto].[WareHouses](
	[WareHID] [sto].[WareHID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[ColName] [char] (7) NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.WareHouses] PRIMARY KEY CLUSTERED 
([WareHID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.WareHouses_ColName] UNIQUE NONCLUSTERED 
(	[ColName] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.WareHouses] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[WareHouses] ADD CONSTRAINT [DF_WareHouses_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO






