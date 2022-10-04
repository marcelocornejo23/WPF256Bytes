Create Or Alter View [snt].[vAgents]
As
	Select a.AgentID,a.Name,AgentName=a.Name,a.TaxName,a.Active,a.Enabled,a.AdmDoc,
		a.AddressStreet,a.AddressNumber,a.AddressFloor,
		Address=rtrim(a.AddressStreet)+
			case when a.AddressNumber='' then '' else ' Nº '+a.AddressNumber end+
			case when a.AddressFloor=0 then '' else ' Piso '+
			Right('00'+Convert(varchar(2),a.AddressFloor),2) end,
		a.AddressNote,a.CityID,
		PostalCode=case when a.PostalCode='' then isnull(b.PostalCode,'')
			else a.PostalCode end,
		ProvCode=isnull(b.ProvCode,''),
		ProvinceName=isnull(b.ProvinceName,''),
		ProvinceID=isnull(b.ProvinceID,0),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.Email,a.Phone,a.Fax,a.Contact,a.Schedule,a.Note,
		Vacations=case when VacationsDateIni is not null and VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),VacationsDateEnd,112)
			then 1 else 0 end,a.VacationsDateIni,a.VacationsDateEnd,
		a.Cuit,a.ivaid,IvaName=isnull(d.Name,''),
		a.ATypeID,a.Gln,ATypeName=isnull(c.Name,''),
		GlnActive=case when a.active=0 or a.Enabled=0 or a.Gln='' then 0 
			when isnull(a.SNTDateBaja,'20010101')>'20010101' and a.SNTDateBaja<=getdate() 
			then 0 else 1 end,
		a.ExcepCompras,a.ExcepVentas,a.ExcepDevVtas,
		a.SNTDateAlta,a.SNTDateModi,a.SNTDateBaja,
		Compras=case when a.ExcepCompras=1 then 1 else isnull(c.Compras,0) end,
		Ventas=case when a.ExcepVentas=1 then 1 else isnull(c.Ventas,0) end,
		a.upduser,a.upddate,a.creuser,a.credate
		From [snt].[Agents] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [snt].[AgentTypes] c On a.ATypeID=c.ATypeID
		Left Outer Join [acc].[Iva] d On a.IvaID=d.IvaID
GO

