Create Or Alter View [snt].[vAgents]
As
	Select LogAgentID=a.AgentID,LogAgentName=a.name,a.active,a.enabled,
		a.AddressStreet,a.AddressNumber,a.AddressFloor,
		Address=rtrim(a.AddressStreet)+
			case when a.AddressNumber='' then '' else ' Nº '+a.AddressNumber end+
			case when a.AddressFloor=0 then '' else ' Piso '+
			Right('00'+Convert(varchar(2),a.AddressFloor),2) end,
		a.AddressNote,a.CityID,a.PostalCode,
		ProvCode=isnull(b.ProvCode,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		Vacations=case when VacationsDateIni is not null and VacationsDateEnd is not null
			and Convert(varchar(8),GetDate(),112)>=Convert(varchar(8),VacationsDateIni,112)
			and Convert(varchar(8),GetDate(),112)<=Convert(varchar(8),VacationsDateEnd,112)
			then 1 else 0 end,a.Cuit,a.IvaID,
		a.ATypeID,a.Gln,ATypeName=isnull(c.Name,''),
		GlnActive=case when a.active=0 or a.Enabled=0 then 0 
			when a.SNTDateBaja is not null and a.SNTDateBaja<=getdate() 
			then 0 else 1 end,
		Compras=case when a.ExcepCompras=1 then 1 else isnull(c.Compras,0) end,
		Ventas=case when a.ExcepVentas=1 then 1 else isnull(c.Ventas,0) end
		From [snt].[Agents] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [snt].[AgentTypes] c On a.ATypeID=c.ATypeID
GO

Create Or Alter View [pur].[vLogAgents]
As
	Select *
		From [snt].[vAgents] a
		Where a.Compras=1
GO

Create Or Alter View [sal].[vLogAgents]
As
	Select *
		From [snt].[vAgents] a
		Where a.Ventas=1
GO
