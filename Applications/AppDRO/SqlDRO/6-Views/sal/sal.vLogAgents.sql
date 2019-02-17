IF EXISTS(SELECT 1 from sys.views where name='vLogAgents' and type='v')
	DROP VIEW [sal].[vLogAgents]
GO

Create View [sal].[vLogAgents]
As
	Select LogAgentID=a.Customerid,LogAgentName=a.Name,a.Active,a.Enabled,
		a.AddressStreet,a.AddressNumber,a.AddressFloor,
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
			then 1 else 0 end,a.Cuit,a.IvaID,
		NoteDel,a.ATypeID,a.Gln,a.GlnActive,ATypeName=isnull(c.Name,'')
		From [sal].[Customers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [snt].[AgentTypes] c On a.ATypeID=c.ATypeID
		Where a.ATypeID<>0
GO