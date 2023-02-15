Create Or Alter View [med].[vMembers]
As
	Select a.MemberID,a.Name,a.Active,a.Enabled,
		a.MembCode,a.DNI,a.CUIL,
		a.MedInsID,MedInsName=isnull(c.Name,''),
		a.AgentID,a.PhysicianID,a.DiagnoseID,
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
		a.Email,a.Phone,a.WhatsApp,a.Contact,a.Note,
		a.upduser,a.upddate,a.creuser,a.credate
		From [med].[Members] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [med].[Insurances] c On a.MedInsID=c.MedInsID
GO
