IF EXISTS(SELECT 1 from sys.views where name='vCustomers' and type='v')
	DROP VIEW [sal].[vCustomers]
GO

Create View [sal].[vCustomers]
As
	Select a.Customerid,a.name,a.active,a.enabled,a.CustTypeID,
		a.paytypeid,a.paymethid,a.daysval,
		a.daysexp,a.discexp,a.daysfin,a.discfin,
		a.taxname,a.admdoc,a.cuit,a.ivaid,a.gciatypeid,a.gciainsc,
		a.ingbtypeid,a.ingbinsc,
		accdeuid=case when a.AccDeuID='' then (Select AccDeuID From [dbo].[Parameters]) else a.AccDeuID end,
		accacrid=case when a.AccAcrID='' then (Select Top 1 AccVtaID From [acc].[ParIngBrutos] Where ProvinceID=b.ProvinceID) else a.AccAcrID end,
		a.addressstreet,a.addressnumber,a.addressfloor,
		a.addressnote,a.cityid,a.postalcode,
		ProvCode=isnull(b.ProvCode,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.email,a.phone,a.fax,a.contact,a.schedule,a.note,
		a.discount1,a.discount2,a.discountg,a.ownchecks,a.fdiscount,
		a.upduser,a.upddate,a.creuser,a.credate,
		AccDeuName=isnull(c.Name,''),AccAcrName=isnull(d.Name,''),
		Vacations=case when a.VacationsDateIni is not null and a.VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),a.VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),a.VacationsDateEnd,112)
			then 1 else 0 end,a.VacationsDateIni,a.VacationsDateEnd,
		a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,a.NoteInv,
		a.CustPayID,CustPayName=isnull(z.Name,''),
		IvaName=isnull(e.Name,''),PayTypeName=isnull(f.Name,''),PayMethName=isnull(g.Name,''),
		a.NoteDoc,a.NoteDel,a.ATypeID,a.Gln,a.GlnActive,
		a.InvTypeID,a.SPersonID,a.PerSale,a.PerPaid,a.SManagerID,a.AManagerID,
		a.PListID,a.Discount3,a.Discount4,
		a.FinPrice,a.DocTypeID,a.RemCopies,a.InvCopies,a.InvProd,a.PanelGroupID
		From [sal].[Customers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [acc].[Accounts] c On case when a.AccDeuID='' then (Select AccDeuID From [dbo].[Parameters]) else a.AccDeuID end=c.AccountID
		Left Outer Join [acc].[Accounts] d On case when a.AccAcrID='' then (Select Top 1 AccVtaID From [acc].[ParIngBrutos] 
			Where ProvinceID=b.ProvinceID) else a.AccAcrID end=d.AccountID
		Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
		Left Outer Join [acc].[PaymentTypes] f On a.PayTypeID=f.PayTypeID
		Left Outer Join [acc].[PaymentMethods] g On a.PayMethID=g.PayMethID
		Left Outer Join [sal].[Customers] z On a.CustPayID=z.CustomerID
GO