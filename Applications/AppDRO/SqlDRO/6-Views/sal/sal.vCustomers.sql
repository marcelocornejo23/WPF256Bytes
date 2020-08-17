IF EXISTS(SELECT 1 from sys.views where name='vCustomersBase' and type='v')
	DROP VIEW [sal].[vCustomersBase]
GO

Create View [sal].[vCustomersBase]
As
	Select a.Customerid,a.Name,a.Active,a.CustTypeid,a.ATypeID,
		a.CityID,ProvinceID=isnull(b.ProvinceID,0),
		InvTypeID=isnull(z.InvTypeID,0),
		PayTypeID=isnull(z.PayTypeID,0),DaysDue=isnull(z.DaysDue,0),
		PayMethID=isnull(z.PayMethID,0),FDiscount=isnull(z.FDiscount,0),
		SPersonID=isnull(z.SPersonID,0),
		PListID=isnull(z.PListID,0),
		FacTypeID=isnull(z.FacTypeID,0),FacItemID=isnull(z.FacItemID,0),
		FacComID=isnull(z.FacComID,0),FacAccID=isnull(z.FacAccID,0),
		FalDocID=isnull(z.FacDocID,0),FacSalID=isnull(z.FacSalID,0),
		a.SManagerID,a.AManagerID
		From [sal].[Customers] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Left Outer Join [sal].[vFacTypesDef] y On a.CustomerID=y.EntityID
		Left Outer Join [sal].[vFacTypesEnt] z On y.EntityID=z.EntityID 
			and y.FacTypeID=z.FacTypeID and y.Description=z.Description
GO

IF EXISTS(SELECT 1 from sys.views where name='vCustomers' and type='v')
	DROP VIEW [sal].[vCustomers]
GO

Create View [sal].[vCustomers]
As
	Select a.Customerid,a.name,a.active,a.enabled,a.custtypeid,
		a.admdoc,a.taxname,a.cuit,a.ivaid,IvaName=isnull(d.Name,''),
		a.gciatypeid,a.gciainsc,a.ingbtypeid,a.ingbinsc,
		a.addressstreet,a.addressnumber,a.addressfloor,
		a.addressnote,a.cityid,a.postalcode,
		ProvinceID=isnull(b.ProvinceID,0),		
		ProvCode=isnull(b.ProvCode,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.email,a.phone,a.fax,a.contact,a.schedule,a.note,a.OwnChecks,a.FCE,
		a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,GenDaysTol=e.DaysTol,
		a.upduser,a.upddate,a.creuser,a.credate,
		Vacations=case when a.VacationsDateIni is not null and a.VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),a.VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),a.VacationsDateEnd,112)
			then 1 else 0 end,a.VacationsDateIni,a.VacationsDateEnd,
		a.NoteInv,a.CustPayID,CustPayName=isnull(c.Name,''),
		a.InvProd,a.NoteDel,
		a.ATypeID,a.Gln,a.GlnActive,a.SManagerID,a.AManagerID,
		InvTypeID=isnull(z.InvTypeID,0),
		FacTypeID=isnull(z.FacTypeID,0),FacItemID=isnull(z.FacItemID,0),
		PayTypeID=isnull(z.PayTypeID,0),PayTypeName=isnull(z.PayTypeName,''),
		PayMethID=isnull(z.PayMethID,0),PayMethName=isnull(z.PayMethName,''),
		DaysVal=isnull(z.DaysVal,0),
		DaysDue=isnull(z.DaysDue,0),DiscDue=isnull(z.DiscDue,0),
		DaysFin=isnull(z.DaysFin,0),DiscFin=isnull(z.DiscFin,0),
		Discount1=isnull(z.Discount1,0),Discount2=isnull(z.Discount2,0),
		DiscountG=isnull(z.DiscountG,0),FDiscount=isnull(z.FDiscount,0),
		AccDeuID=isnull(z.AccDeuID,''),AccDeuName=isnull(z.AccDeuName,''),
		AccAcrID=case when isnull(z.AccAcrID,'')<>'' then isnull(z.AccAcrID,'') else isnull(w.AccVtaID,'') end,
		AccAcrName=case when isnull(z.AccAcrID,'')<>'' then isnull(z.AccAcrName,'') else isnull(x.Name,'') end,
		SPersonID=isnull(z.SPersonID,0),PerSale=isnull(z.PerSale,0),PerPaid=isnull(z.PerPaid,0),
		Discount3=isnull(z.Discount3,0),Discount4=isnull(z.Discount4,0),
		PListID=isnull(z.PListID,0)
		From [sal].[Customers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [sal].[Customers] c On a.CustPayID=c.CustomerID 
		Left Outer Join [acc].[Iva] d On a.IvaID=d.IvaID
		Left Outer Join [dbo].[Parameters] e On e.ParameterID=1
		Left Outer Join [acc].[ParIngBrutos] w On b.ProvinceID=w.ProvinceID
		Left Outer Join [acc].[Accounts] x On w.AccVtaID=x.AccountID
		Left Outer Join [sal].[vFacTypesDef] y On a.CustomerID=y.EntityID
		Left Outer Join [sal].[vFacTypesEnt] z On y.EntityID=z.EntityID 
			and y.FacTypeID=z.FacTypeID and y.Description=z.Description
GO