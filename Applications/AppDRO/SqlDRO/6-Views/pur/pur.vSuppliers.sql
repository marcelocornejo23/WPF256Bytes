Create Or Alter View [pur].[vSuppliersBase]
As
	Select a.Supplierid,a.Name,a.SuppTypeID,a.Active,
		GciaTypeID=isnull(z.GciaTypeID,0),
		a.CityID,ProvinceID=isnull(b.ProvinceID,0),
		InvTypeID=isnull(z.InvTypeID,0),
		PayTypeID=isnull(z.PayTypeID,0),DaysDue=isnull(z.DaysDue,0),
		PayMethID=isnull(z.PayMethID,0),
		FacTypeID=isnull(z.FacTypeID,0),FacItemID=isnull(z.FacItemID,0),
		FacComID=isnull(z.FacComID,0),FacAccID=isnull(z.FacAccID,0)
		From [pur].[Suppliers] a
		Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
		Left Outer Join [pur].[vFacTypesDef] y On a.SupplierID=y.EntityID
		Left Outer Join [pur].[vFacTypesEnt] z On y.EntityID=z.EntityID 
			and y.FacTypeID=z.FacTypeID and y.Description=z.Description
GO

Create Or Alter View [pur].[vSuppliers]
As
	Select a.supplierid,a.name,a.active,a.enabled,a.supptypeid,
		a.admdoc,a.taxname,a.cuit,a.ivaid,IvaName=isnull(d.Name,''),
		a.gciainsc,a.gciainscid,a.gciacomm,
		a.gciaivae,a.gciaivam,a.gciaexcini,a.gciaexcend,a.gciaexcper,
		a.ingbtypeid,a.ingbinsc,a.ingbexcini,a.ingbexcend,a.ingbexcper,
		a.cai,a.caiexp,a.bankid,a.bankaccount,a.cbu,
		a.addressstreet,a.addressnumber,a.addressfloor,
		a.addressnote,a.cityid,a.postalcode,
		ProvinceID=isnull(b.ProvinceID,0),
		ProvCode=isnull(b.ProvCode,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.email,a.phone,a.fax,a.contact,a.note,
		a.upduser,a.upddate,a.creuser,a.credate,
		a.NoteInv,a.SuppPayID,SuppPayName=isnull(c.Name,''),a.InvProd,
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
		AccAcrID=isnull(z.AccAcrID,''),AccAcrName=isnull(z.AccAcrName,''),
		GciaTypeID=isnull(z.GciaTypeID,0),GciaTypeName=isnull(z.GciaTypeName,''),
		Discount3=isnull(z.Discount3,0),Discount4=isnull(z.Discount4,0)
		From [pur].[Suppliers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [pur].[Suppliers] c On a.SuppPayID=c.SupplierID 
		Left Outer Join [acc].[Iva] d On a.IvaID=d.IvaID
		Left Outer Join [pur].[vFacTypesDef] y On a.SupplierID=y.EntityID
		Left Outer Join [pur].[vFacTypesEnt] z On y.EntityID=z.EntityID 
			and y.FacTypeID=z.FacTypeID and y.Description=z.Description
GO