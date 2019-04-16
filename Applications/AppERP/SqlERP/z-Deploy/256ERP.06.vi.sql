IF EXISTS(SELECT 1 from sys.views where name='vCities' and type='v')
	DROP VIEW [gen].[vCities]
GO

Create View [gen].[vCities]
As
Select a.CityID,a.Name,a.ProvinceID,ProvinceName=b.name,
	a.Active,a.Enabled,a.PostalCode,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
	From [gen].[Cities] a
	Left Outer Join [gen].[Provinces] b On a.ProvinceID=b.ProvinceID
GO

IF EXISTS(SELECT 1 from sys.views where name='vEntries' and type='v')
	DROP VIEW [acc].[vEntries]
GO

Create View [acc].[vEntries]
As
	Select a.EntryID,a.EntDesc,a.EntDate,a.DocID,a.Closed,
		a.SubDiaID,SubDiaName=isnull(b.Name,''),a.StdID,
		a.upduser,a.upddate,a.creuser,a.credate
		From [acc].[Entries] a
		Left Outer Join [acc].[SubDialy] b On a.SubDiaID=b.SubDiaID
GO


IF EXISTS(SELECT 1 from sys.views where name='vIvaTasas' and type='v')
	DROP VIEW [acc].[vIvaTasas]
GO

Create View [acc].[vIvaTasas]
As
Select a.IvaTasaID,a.Name,a.Tasa,a.ActiveSal,a.ActivePur,
	a.IvaTypeID,IvaTypeName=b.Name,
	a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
	From [acc].[IvaTasas] a
	Left Outer Join [acc].[IvaTasaTypes] b On a.IvaTypeID=b.IvaTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vIvaCompras' and type='v')
	DROP VIEW [acc].[vIvaCompras]
IF EXISTS(SELECT 1 from sys.views where name='vIvaVentas' and type='v')
	DROP VIEW [acc].[vIvaVentas]
GO

Create View [acc].[vIvaCompras]
As
Select Periodo=str(year(a.RegDate),4)+Right('00'+Convert(varchar(2),month(a.RegDate)),2),
	FechaReg=a.RegDate,FechaDoc=a.DocDate,
	Comprobante=a.Doc+a.DocLet+
		Right('0000'+Convert(varchar(4),a.DocPto),4)+
		Right('00000000'+Convert(varchar(8),a.DocNum),8),
	Codigo=a.SupplierID,RazonSocial=case when b.TaxName<>'' then b.TaxName else b.Name end,
	b.Cuit,Iva=ISNULL(c.Name,''),
	PercepcionIva=a.AmountPIva,PercepcionIBr=a.AmountPIBr,PercepcionMun=a.AmountPMun,
	ImpuestoInt=a.AmountIInt,NoGravado=a.AmountNGra,OtrosTributos=a.AmountOTri,
	Gravado=isnull(e.AmountGrav,0),TasaIva=isnull(e.Tasa,0),ImporteIva=isnull(e.AmountTax,0),
	GravDif=isnull(f.AmountGrav,0),TasaDif=isnull(f.Tasa,0),ImpIvaDif=isnull(f.AmountTax,0),
	a.IvaTasas,Total=a.Amount
	From pur.Invoices a
	Left Outer Join pur.Suppliers b On a.SupplierID=b.SupplierID
	Left Outer Join acc.Iva c On b.IvaID=c.IvaID
	Left Outer Join acc.Taxes d On d.TaxGroupID=2 and d.TaxTypeID=1
	Left Outer Join acc.TaxBook e On a.DocID=e.DocID
		and d.TaxID=e.TaxID 
		and e.Tasa In (Select Tasa From acc.IvaTasas Where IvaBookGral=1)
	Left Outer Join acc.TaxBook f On a.DocID=f.DocID
		and d.TaxID=f.TaxID 
		and f.Tasa not In (Select Tasa From acc.IvaTasas Where IvaBookGral=1)
	Where a.StdID<>'A'
GO

Create View [acc].[vIvaVentas]
As
Select Periodo=str(year(a.DocDate),4)+Right('00'+Convert(varchar(2),month(a.DocDate)),2),
	FechaReg=a.DocDate,FechaDoc=a.DocDate,
	Comprobante=a.Doc+a.DocLet+
		Right('0000'+Convert(varchar(4),a.DocPto),4)+
		Right('00000000'+Convert(varchar(8),a.DocNum),8),
	Codigo=a.CustomerID,RazonSocial=case when b.TaxName<>'' then b.TaxName else b.Name end,
	b.Cuit,Iva=ISNULL(c.Name,''),
	PercepcionIva=a.AmountPIva,PercepcionIBr=a.AmountPIBr,PercepcionMun=a.AmountPMun,
	ImpuestoInt=a.AmountIInt,NoGravado=a.AmountNGra,OtrosTributos=a.AmountOTri,
	Gravado=isnull(e.AmountGrav,0),TasaIva=isnull(e.Tasa,0),ImporteIva=isnull(e.AmountTax,0),
	GravDif=isnull(f.AmountGrav,0),TasaDif=isnull(f.Tasa,0),ImpIvaDif=isnull(f.AmountTax,0),
	a.IvaTasas,Total=a.Amount
	From sal.Invoices a
	Left Outer Join sal.Customers b On a.CustomerID=b.CustomerID
	Left Outer Join acc.Iva c On b.IvaID=c.IvaID
	Left Outer Join acc.Taxes d On d.TaxGroupID=1 and d.TaxTypeID=1
	Left Outer Join acc.TaxBook e On a.DocID=e.DocID
		and d.TaxID=e.TaxID 
		and e.Tasa In (Select Tasa From acc.IvaTasas Where IvaBookGral=1)
	Left Outer Join acc.TaxBook f On a.DocID=f.DocID
		and d.TaxID=f.TaxID 
		and f.Tasa not In (Select Tasa From acc.IvaTasas Where IvaBookGral=1)
	Where a.StdID<>'A'
GO


IF EXISTS(SELECT 1 from sys.views where name='vTaxBook' and type='v')
	DROP VIEW [acc].[vTaxBook]
GO

Create View [acc].[vTaxBook]
As
	Select b.TaxGroupID,TaxGroupName=f.Name,
		b.TaxTypeID,TaxTypeName=e.Name,
		a.TaxID,TaxName=isnull(b.Name,''),
		TaxDate=d.EntDate,Description=isnull(d.EntDesc,''),
		a.AmountGrav,a.AmountTax,a.Tasa,a.Coeficiente,
		b.AccountID,AccountName=isnull(c.Name,''),a.DocID
		From [acc].[TaxBook] a
		Left Outer Join [acc].[Taxes] b On a.TaxID=b.TaxID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Left Outer Join [acc].[Entries] d On a.DocID=d.DocID
		Left Outer Join [acc].[TaxTypes] e On b.TaxTypeID=e.TaxTypeID
		Left Outer Join [acc].[TaxGroups] f On b.TaxGroupID=f.TaxGroupID
GO

IF EXISTS(SELECT 1 from sys.views where name='vBankAccounts' and type='v')
	DROP VIEW [fin].[vBankAccounts]
GO

Create View [fin].[vBankAccounts]
As
	Select a.BankID,a.Name,a.Active,a.Enabled,a.Cbu,a.BankAccount,
		a.currencyid,currencyname=isnull(b.name,''),
		currency=isnull(b.currency,''),a.cityid,
		ProvinceID=isnull(d.ProvinceID,''),
		ProvinceName=isnull(d.ProvinceName,''),
		CityName=isnull(d.name,''),
		CityPostalCode=isnull(d.PostalCode,''),
		a.btypeid,btypename=isnull(c.name,''),a.hsa,a.idc,
		a.accountid,a.accpdebid,a.accpcreid,a.accptraid,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[BankAccounts] a
		Left Outer Join [fin].[Currencies] b On a.currencyid=b.currencyid
		Left Outer Join [fin].[BankAccountTypes] c On a.btypeid=c.btypeid
		Left Outer Join [gen].[vCities] d On a.CityID=d.CityID
GO

IF EXISTS(SELECT 1 from sys.views where name='vCash' and type='v')
	DROP VIEW [fin].[vCash]
GO

Create View [fin].[vCash]
As
	Select a.CashID,a.Name,a.Active,a.Enabled,a.accountid,
		a.currencyid,currencyname=isnull(b.name,''),
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[Cash] a
		Left Outer Join [fin].[Currencies] b On a.currencyid=b.currencyid
GO

IF EXISTS(SELECT 1 from sys.views where name='vCheckPBook' and type='v')
	DROP VIEW [fin].[vCheckPBook]
GO

Create View [fin].[vCheckPBook]
As
	Select a.TBankID,a.bankid,bankname=isnull(b.name,''),
		a.checknum,a.checkdate,a.depodate,a.bankdate,
		b.currencyid,b.currency,checktype='P',b.cityID,
		City=b.provinceid+' '+b.cityname,
		AccountID=b.AccPDebID,AccountName=isnull(c.name,''),
		a.hsa,a.amount,a.doc,a.docid,a.stdid,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[CheckPBook] a
		Left Outer Join [fin].[vBankAccounts] b On a.bankid=b.bankid
		Left Outer Join [acc].[Accounts] c On b.AccPDebID=c.AccountID
GO

IF EXISTS(SELECT 1 from sys.views where name='vChecksBook' and type='v')
	DROP VIEW [fin].[vChecksBook]
GO

Create View [fin].[vChecksBook]
As
	Select a.checkid,a.bankid,bankname=isnull(b.name,''),
		a.checknumi,a.checknume,a.checknumc,a.active,a.enabled,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[ChecksBook] a
		Left Outer Join [fin].[BankAccounts] b On a.bankid=b.bankid
GO

IF EXISTS(SELECT 1 from sys.views where name='vCheckTBook' and type='v')
	DROP VIEW [fin].[vCheckTBook]
GO

Create View [fin].[vCheckTBook]
As
	Select a.TBankID,a.bankid,bankname=isnull(b.name,''),
		a.checknum,a.checkdate,a.depodate,a.bankdate,
		a.currencyid,d.currency,checktype='T',a.cityID,
		City=c.provinceid+' '+c.name,
		AccountID=d.AccountID,d.AccountName,
		a.hsa,a.amount,a.doci,a.docidi,a.doco,a.docido,a.stdid,
		a.upduser,a.upddate,a.creuser,a.credate
		From [fin].[CheckTBook] a
		Left Outer Join [fin].[Banks] b On a.bankid=b.bankid
		Left Outer Join [gen].[Cities] c On a.cityid=c.cityid
		Left Outer Join [fin].[vCurrencies] d On a.currencyid=d.currencyid
GO

IF EXISTS(SELECT 1 from sys.views where name='vCurrencies' and type='v')
	DROP VIEW [fin].[vCurrencies]
GO

Create View [fin].[vCurrencies]
As
	Select a.CurrencyID,a.Name,a.Currency,
		a.AccountID,AccountName=isnull(b.name,''),
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [fin].[Currencies] a
		Left Outer Join [acc].[Accounts] b On a.AccountID=b.AccountID
GO


IF EXISTS(SELECT 1 from sys.views where name='vProvinces' and type='v')
	DROP VIEW [gen].[vProvinces]
GO

Create View [gen].[vProvinces]
As
	Select a.ProvinceID,a.Name,a.RegionID,RegionName=isnull(b.name,''),
		a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
		From [gen].[Provinces] a
		Left Outer Join [gen].[Regions] b On a.RegionID=b.RegionID
GO

IF EXISTS(SELECT 1 from sys.views where name='vAdjustmentsAcc' and type='v')
	DROP VIEW [pur].[vAdjustmentsAcc]
IF EXISTS(SELECT 1 from sys.views where name='vDocAdjustmentsAcc' and type='v')
	DROP VIEW [pur].[vDocAdjustmentsAcc]
GO

Create View [pur].[vAdjustmentsAcc]
As
	Select a.docid,a.doctyp,a.invtypeid,a.doclet,a.doc,a.docpto,a.docnum,a.docdate,
		a.supplierid,SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.amount,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [pur].[AdjustmentsAcc] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [pur].[vDocAdjustmentsAcc]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vAdjustmentsAcc] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

IF EXISTS(SELECT 1 from sys.views where name='vAdmDocTypes' and type='v')
	DROP VIEW [pur].[vAdmDocTypes]
GO

Create View [pur].[vAdmDocTypes]
As
	Select a.AdmDocID,AdmDocName=b.Name,a.SuppTypeID,SuppTypeName=c.Name,a.IsRequired
		From [pur].[AdmDocTypes] a
		Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
		Left Outer Join [pur].[SupplierTypes] c On a.SuppTypeID=c.SuppTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDocInvoices' and type='v')
	DROP VIEW [pur].[vDocInvoices]
IF EXISTS(SELECT 1 from sys.views where name='vInvoices' and type='v')
	DROP VIEW [pur].[vInvoices]
GO

Create View [pur].[vInvoices]
As
	Select a.docid,a.doctyp,a.invtypeid,a.factypeid,
		a.doclet,a.doc,a.docpto,a.docnum,a.trans,
		a.docdate,a.expdate,a.regdate,a.findate,
		a.Supplierid,a.SuppPayid,a.paytypeid,
		SupplierName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		daysexp=case when a.docdate is not null and a.expdate is not null 
			then datediff(dd,a.docdate,a.expdate) else 0 end,
		daysfin=case when a.docdate is not null and a.findate is not null 
			then datediff(dd,a.docdate,a.findate) else 0 end,
		a.amount,a.amountgrav,a.amountngra,a.amountiva,a.ivatasas,
		a.amountpiva,a.amountpibr,a.amountpmun,a.amountiint,
		a.amountotri,a.amountifac,a.discount1,a.discount2,a.discfinc,
		a.cai,a.caiexp,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed
		From [pur].[Invoices] a
		Left Outer Join [pur].[Suppliers] b On a.SupplierID=b.SupplierID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [pur].[vDocInvoices]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [pur].[vInvoices] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

IF EXISTS(SELECT 1 from sys.views where name='vInvTypeSupp' and type='v')
	DROP VIEW [pur].[vInvTypeSupp]
GO

Create View [pur].[vInvTypeSupp]
As
	Select b.InvTypeID,a.SupplierID
		From [pur].[FacTypeSupp] a
		Left Outer Join [pur].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Where a.Active=1
		Group By b.InvTypeID,a.SupplierID
GO

IF EXISTS(SELECT 1 from sys.views where name='vSuppliers' and type='v')
	DROP VIEW [pur].[vSuppliers]
GO

Create View [pur].[vSuppliers]
As
	Select a.supplierid,a.name,a.active,a.enabled,a.supptypeid,a.paytypeid,
		a.admdoc,a.taxname,a.cuit,a.ivaid,a.gciatypeid,a.gciainsc,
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
			then 1 else 0 end,VacationsDateIni,VacationsDateEnd,a.NoteInv
		From [pur].[Suppliers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [acc].[Accounts] c On a.AccDeuID=c.AccountID
		Left Outer Join [acc].[Accounts] d On a.AccAcrID=d.AccountID
GO

IF EXISTS(SELECT 1 from sys.views where name='vComplaintDocs' and type='v')
	DROP VIEW [qms].[vComplaintDocs]
GO
-- esta vista muestra el ultimo desvio de cada comprobante
Create View [qms].[vComplaintDocs]
As
Select DocTyp,DocID,ComplaintID,Complaint From
(
	Select a.DocTyp,a.DocID,a.ComplaintID,Complaint=b.StdID,
		ROW_NUMBER() Over (Partition by a.DocID order by a.ComplaintID Desc) y
		From [qms].[ComplaintDocs] a
		Left Outer Join [qms].[Complaints] b On a.ComplaintID=b.DocID
) z
Where y=1
GO

IF EXISTS(SELECT 1 from sys.views where name='vDetourDocs' and type='v')
	DROP VIEW [qms].[vDetourDocs]
GO
-- esta vista muestra el ultimo desvio de cada comprobante
Create View [qms].[vDetourDocs]
As
Select DocTyp,DocID,DetourID,Detour From
(
	Select a.DocTyp,a.DocID,a.DetourID,Detour=b.StdID,
		ROW_NUMBER() Over (Partition by a.DocID order by a.DetourID Desc) y
		From [qms].[DetourDocs] a
		Left Outer Join [qms].[Detours] b On a.DetourID=b.DocID
) z
Where y=1
GO

IF EXISTS(SELECT 1 from sys.views where name='vTicketDocs' and type='v')
	DROP VIEW [qms].[vTicketDocs]
GO
-- esta vista muestra el ultimo desvio de cada comprobante
Create View [qms].[vTicketDocs]
As
Select DocTyp,DocID,TicketID,Ticket From
(
	Select a.DocTyp,a.DocID,a.TicketID,Ticket=b.StdID,
		ROW_NUMBER() Over (Partition by a.DocID order by a.TicketID Desc) y
		From [qms].[TicketDocs] a
		Left Outer Join [qms].[Tickets] b On a.TicketID=b.DocID
) z
Where y=1
GO

IF EXISTS(SELECT 1 from sys.views where name='vDocAdjustmentsAcc' and type='v')
	DROP VIEW [sal].[vDocAdjustmentsAcc]
IF EXISTS(SELECT 1 from sys.views where name='vAdjustmentsAcc' and type='v')
	DROP VIEW [sal].[vAdjustmentsAcc]
GO

Create View [sal].[vAdjustmentsAcc]
As
	Select a.docid,a.doctyp,a.invtypeid,a.doclet,a.doc,a.docpto,a.docnum,a.docdate,
		a.customerid,CustomerName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.amount,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,a.note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [sal].[AdjustmentsAcc] a
		Left Outer Join [sal].[Customers] b On a.customerid=b.customerid
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
GO

Create View [sal].[vDocAdjustmentsAcc]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vAdjustmentsAcc] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

IF EXISTS(SELECT 1 from sys.views where name='vAdmDocTypes' and type='v')
	DROP VIEW [sal].[vAdmDocTypes]
GO

Create View [sal].[vAdmDocTypes]
As
	Select a.AdmDocID,AdmDocName=b.Name,a.CustTypeID,CustTypeName=c.Name,a.IsRequired
		From [sal].[AdmDocTypes] a
		Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
		Left Outer Join [sal].[CustomerTypes] c On a.CustTypeID=c.CustTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vCustomers' and type='v')
	DROP VIEW [sal].[vCustomers]
GO

Create View [sal].[vCustomers]
As
	Select a.Customerid,a.name,a.active,a.enabled,a.CustTypeID,
		a.paytypeid,a.daysexp,a.daysfin,a.taxname,
		a.admdoc,a.cuit,a.ivaid,a.gciatypeid,a.gciainsc,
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
		a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,a.NoteInv,
		IvaName=isnull(e.Name,''),PayTypeName=isnull(f.Name,'')
		From [sal].[Customers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [acc].[Accounts] c On case when a.AccDeuID='' then (Select AccDeuID From [dbo].[Parameters]) else a.AccDeuID end=c.AccountID
		Left Outer Join [acc].[Accounts] d On case when a.AccAcrID='' then (Select Top 1 AccVtaID From [acc].[ParIngBrutos] 
			Where ProvinceID=b.ProvinceID) else a.AccAcrID end=d.AccountID
		Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
		Left Outer Join [acc].[PaymentTypes] f On a.PayTypeID=f.PayTypeID
GO

IF EXISTS(SELECT 1 from sys.views where name='vDocInvoices' and type='v')
	DROP VIEW [sal].[vDocInvoices]
IF EXISTS(SELECT 1 from sys.views where name='vInvoices' and type='v')
	DROP VIEW [sal].[vInvoices]
GO

Create View [sal].[vInvoices]
As
	Select a.docid,a.doctyp,a.invtypeid,a.factypeid,a.doctypeid,
		a.doclet,a.doc,a.docpto,a.docnum,a.trans,
		a.docdate,a.expdate,a.findate,a.concepto,a.perserini,a.perserend,
		daysexp=case when a.docdate is not null and a.expdate is not null 
			then datediff(dd,a.docdate,a.expdate) else 0 end,
		daysfin=case when a.docdate is not null and a.findate is not null 
			then datediff(dd,a.docdate,a.findate) else 0 end,
		a.customerid,a.custpayid,a.paytypeid,
		CustomerName=isnull(b.Name,''),
		ProvinceID=isnull(c.ProvinceID,''),
		CityName=isnull(c.name,''),
		a.amount,a.amountgrav,a.amountngra,a.amountiva,a.ivatasas,
		a.amountpiva,a.amountpibr,a.amountpmun,a.amountiint,
		a.amountotri,a.amountifac,a.discount1,a.discount2,a.discfinc,
		a.cai,a.caiexp,a.stdid,a.stdcauseid,a.stdnote,a.stdwflowid,
		a.note,a.noteheader,a.notefooter,a.copies,
		a.upduser,a.upddate,a.creuser,a.credate,a.closed,
		b.cuit,ivaname=isnull(d.Name,''),paytypename=isnull(e.Name,''),
		postalcode=case when b.postalcode<>'' then b.postalcode
			else c.postalcode end,c.provincename,
		address=rtrim(b.addressstreet)+' '+rtrim(b.addressnumber)+
			case when b.addressfloor=0 then '' else +rtrim(b.addressfloor) end,
		z.ObsAdicionales1,z.ObsAdicionales2,z.ObsAdicionales3,
		z.ObsAdicionales4,z.ObsAdicionales5,z.ObsAdicionales6
		From [sal].[Invoices] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [gen].[vCities] c On b.CityID=c.CityID
		Left Outer Join [acc].[Iva] d On b.IvaID=d.IvaID
		Left Outer Join [acc].[PaymentTypes] e On a.PayTypeID=e.PayTypeID
		Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
GO

Create View [sal].[vDocInvoices]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vInvoices] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO
IF EXISTS(SELECT 1 from sys.views where name='vInvTypeCust' and type='v')
	DROP VIEW [sal].[vInvTypeCust]
GO

Create View [sal].[vInvTypeCust]
As
	Select b.InvTypeID,a.CustomerID
		From [sal].[FacTypeCust] a
		Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
		Where a.Active=1
		Group By b.InvTypeID,a.CustomerID
GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnRepIvaSiap]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnRepIvaSiap]
GO

Create Function [acc].[ufnRepIvaSiap]
	(
		@DateIni char(8),@DateEnd char(8)
	)
Returns Table
As
Return
(	
	Select a.Periodo,TasaIva=a.TasaIva,Orden=1,Tipo='VENTAS',Concepto=a.Iva,
		Iva=sum(a.ImporteIva),Importe=SUM(a.Gravado+a.ImporteIva)
	From [acc].[vIvaVentas] a
	Where a.Gravado>0 
		and a.FechaReg>=@DateIni and a.FechaReg<DATEADD(dd,1,@DateEnd)
	Group By a.Periodo,a.TasaIva,a.Iva
	Union
	Select a.Periodo,TasaIva=a.TasaDif,Orden=1,Tipo='VENTAS',Concepto=a.Iva,
		Iva=sum(a.ImpIvaDif),Importe=SUM(a.GravDif+a.ImpIvaDif)
	From [acc].[vIvaVentas] a
	Where a.GravDif>0
		and a.FechaReg>=@DateIni and a.FechaReg<DATEADD(dd,1,@DateEnd)
	Group By a.Periodo,a.TasaDif,a.Iva
	Union
	Select z.Periodo,z.TasaIva,z.Orden,z.Tipo,z.Concepto,
		Iva=SUM(Iva),Importe=SUM(Importe)
		From (
			Select a.Periodo,TasaIva=0,Orden=2,Tipo='COMPRAS',
				Concepto=case when c.AccAcrID is not null then 'BIENES' else 'SERVICIOS' end,
				Iva=sum(a.ImporteIva+a.ImpIvaDif),
				Importe=SUM(a.Gravado+a.ImporteIva+a.GravDif+a.ImpIvaDif)
			From [acc].[vIvaCompras] a
			Left Outer Join [pur].[Suppliers] b On a.Codigo=b.SupplierID
			Left Outer Join [dbo].[Parameters] c On b.AccDeuID=c.AccAcrID
			Where (a.Gravado>0 Or a.GravDif>0)
				and a.FechaReg>=@DateIni and a.FechaReg<DATEADD(dd,1,@DateEnd)
			Group By a.Periodo,a.TasaDif,a.Iva,c.AccAcrID) z
		Group By z.Periodo,z.TasaIva,z.Orden,z.Tipo,z.Concepto
)
GO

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



