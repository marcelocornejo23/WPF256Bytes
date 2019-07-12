IF EXISTS(SELECT 1 from sys.views where name='vSuppliers' and type='v')
	DROP VIEW [pur].[vSuppliers]
GO

Create View [pur].[vSuppliers]
As
	Select a.supplierid,a.name,a.active,a.enabled,a.supptypeid,a.paytypeid,
		a.admdoc,a.taxname,a.cuit,a.ivaid,IvaName=isnull(e.Name,''),
		a.gciatypeid,a.gciainsc,a.gciainscid,a.gciacomm,a.gciaivam,
		a.gciaivae,a.gciaexcini,a.gciaexcend,a.gciaexcper,
		a.ingbtypeid,a.ingbinsc,a.ingbexcini,a.ingbexcend,a.ingbexcper,
		a.accdeuid,a.accacrid,
		a.cai,a.caiexp,a.bankid,a.bankaccount,a.cbu,
		a.addressstreet,a.addressnumber,a.addressfloor,
		a.addressnote,a.cityid,a.postalcode,
		ProvinceID=isnull(b.ProvinceID,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.email,a.phone,a.fax,a.contact,a.schedule,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,
		AccDeuName=isnull(c.Name,''),AccAcrName=isnull(d.Name,''),
		a.DaysExp,a.DaysFin,a.Discount1,a.Discount2,a.DiscFinc,
		Vacations=case when a.VacationsDateIni is not null and a.VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),a.VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),a.VacationsDateEnd,112)
			then 1 else 0 end,a.VacationsDateIni,a.VacationsDateEnd,
		a.InvTypeID,a.InvProd,a.NoteDoc,
		a.NoteInv,a.SuppPayID,SuppPayName=isnull(z.Name,''),
		a.ATypeID,a.Gln,a.GlnActive,a.PanelGroupID
		From [pur].[Suppliers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [acc].[Accounts] c On a.AccDeuID=c.AccountID
		Left Outer Join [acc].[Accounts] d On a.AccAcrID=d.AccountID
		Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
		Left Outer Join [pur].[Suppliers] z On a.SuppPayID=z.SupplierID
GO