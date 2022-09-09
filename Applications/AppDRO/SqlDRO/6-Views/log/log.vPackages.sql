Create Or Alter View [log].[vPackages]
As
	--Select PackCode=convert(char(1),a.ShipTypeID)+
	--	Right('000000000'+Convert(varchar(9),a.PackID),9)+
	--	Right('000'+Convert(varchar(3),a.Boxes),3),
	Select
		a.PackID,a.Boxes,a.BoxGeneric,a.Note,a.StdID,a.ReEntry,
		a.ColdType,a.Priority,Urgent=isnull(c.Urgent,0),
		a.CarrierID,CarrierName=b.Name,
		a.ServiceTypeID,ServiceTypeName=c.Name,
		ServiceCode=case when d.ServiceCode is not null 
			then d.ServiceCode else c.ServiceCode end,
		a.ShipTypeID,ShipTypeName=e.Name,
		b.DCarrierZoneID,DCarrierName=isnull(h.Name,''),
		a.EntityID,a.EntityName,a.AgentID,a.AgentName,a.CityID,
		f.ProvinceID,f.ProvCode,f.ProvinceName,CityName=f.Name,
		a.Address,a.PostalCode,a.AddressNote,
		a.DeliveryPayment,a.UpdUser,a.UpdDate
		From [log].[Packages] a
		Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
		Left Outer Join [log].[ServiceTypes] c On a.ServiceTypeID=c.ServiceTypeID
		Left Outer Join [log].[ServiceTypesCarr] d On a.CarrierID=d.CarrierID
			and a.ServiceTypeID=d.ServiceTypeID
		Left Outer Join [log].[ShipTypes] e On a.ShipTypeID=e.ShipTypeID
		Left Outer Join [gen].[vCities] f On a.CityID=f.CityID
		Left Outer Join [log].[CarrierZones] g On b.DCarrierZoneID=g.CarrierZoneID
		Left Outer Join [log].[Carriers] h On g.CarrierID=h.CarrierID
GO

Create Or Alter View [log].[vDogPackages]
As
	Select a.*,
		CarrierZoneID=isnull(c.CarrierZoneID,d.CarrierZoneID),
		CarrierZoneName=isnull(c.Name,isnull(d.name,'')),
		AgentGln=isnull(e.Gln,''),AgentTypeName=isnull(f.Name,''),
		AgentCuit=isnull(e.Cuit,''),
		AgentExcepVentas=isnull(e.ExcepVentas,0),
		AgentExcepCompras=isnull(e.ExcepCompras,0),
		CustomerID=case when a.ShipTypeID in (1,4) then a.EntityID else 0 end,
		SupplierID=case when a.ShipTypeID in (2,3) then a.EntityID else 0 end
		From [log].[vPackages] a
		Left Outer Join [log].[CarrierCoverage] b On a.CarrierID=b.CarrierID
			and ((b.EntityType='A' and b.EntityID=a.AgentID) or
				(b.EntityType='C' and b.EntityID=a.CityID) or 
				(b.EntityType='P' and b.EntityID=(Select ProvinceID From [gen].[Cities] Where CityID=a.CityID)))
		Left Outer Join [log].[CarrierZones] c On c.CarrierID=a.CarrierID 
			and b.CarrierZoneID=c.CarrierZoneID
		Left Outer Join [log].[CarrierZones] d On d.CarrierID=a.CarrierID 
			and d.Name='GENERAL'
		Left Outer Join [snt].[Agents] e On a.AgentID=e.AgentID
		Left Outer Join [snt].[AgentTypes] f On e.ATypeID=f.ATypeID
GO

Create Or Alter View [log].[vDocPackages]
As
	Select a.PackID,a.Boxes,a.BoxGeneric,a.Note,a.StdID,a.ReEntry,
		a.ColdType,a.Priority,a.Urgent,
		a.CarrierID,a.CarrierName,
		a.ServiceTypeID,a.ServiceTypeName,a.ServiceCode,
		a.ShipTypeID,a.ShipTypeName,
		a.DCarrierZoneID,a.DCarrierName,
		a.EntityID,a.EntityName,a.AgentID,a.AgentName,a.CityID,
		a.ProvinceID,a.ProvCode,a.ProvinceName,a.CityName,
		a.Address,a.PostalCode,a.AddressNote,
		a.DeliveryPayment,a.UpdUser,a.UpdDate,
		a.CarrierZoneID,a.CarrierZoneName,
		a.AgentGln,a.AgentTypeName,a.AgentCuit,
		a.AgentExcepVentas,a.AgentExcepCompras,
		a.CustomerID,a.SupplierID
		From [log].[vDogPackages] a
		Group By a.PackID,a.Boxes,a.BoxGeneric,a.Note,a.StdID,a.ReEntry,
			a.ColdType,a.Priority,a.Urgent,
			a.CarrierID,a.CarrierName,
			a.ServiceTypeID,a.ServiceTypeName,a.ServiceCode,
			a.ShipTypeID,a.ShipTypeName,
			a.DCarrierZoneID,a.DCarrierName,
			a.EntityID,a.EntityName,a.AgentID,a.AgentName,a.CityID,
			a.ProvinceID,a.ProvCode,a.ProvinceName,a.CityName,
			a.Address,a.PostalCode,a.AddressNote,
			a.DeliveryPayment,a.UpdUser,a.UpdDate,
			a.CarrierZoneID,a.CarrierZoneName,
			a.AgentGln,a.AgentTypeName,a.AgentCuit,
			a.AgentExcepVentas,a.AgentExcepCompras,
			a.CustomerID,a.SupplierID
GO

Create Or Alter View [log].[vPackagesDetail]
As
	Select a.PackID,a.ShipTypeID,a.StdID,b.SendID,c.DocTyp,c.DocID,
		c.DocLet,c.DocPto,c.DocNum,c.DocTypeID
	From [log].[Packages] a
	Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
	Left Outer Join [sal].[DispatchNotes] c On b.SendID=c.WorkID
	Where a.ShipTypeID=1 and b.PackID is not null
	Union
	Select a.PackID,a.ShipTypeID,a.StdID,b.SendID,c.DocTyp,c.DocID,
		DocLet=isnull(d.DocLet,''),DocPto=isnull(d.DocPto,0),
		DocNum=isnull(d.DocNum,0),DocTypeID=a.ShipTypeID
	From [log].[Packages] a
	Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
	Left Outer Join [pur].[Devolutions] c On b.SendID=c.WorkID
	Left Outer Join [sto].[DispatchNotes] d On d.DocID=c.DisID
	Where a.ShipTypeID=2 and b.PackID is not null
	Union
	Select a.PackID,a.ShipTypeID,a.StdID,b.SendID,c.DocTyp,c.DocID,
		DocLet=isnull(d.DocLet,''),DocPto=isnull(d.DocPto,0),
		DocNum=isnull(d.DocNum,0),DocTypeID=a.ShipTypeID
	From [log].[Packages] a
	Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
	Left Outer Join [sto].[Destructions] c On b.SendID=c.WorkID
	Left Outer Join [sto].[DispatchNotes] d On d.DocID=c.DisID
	Where a.ShipTypeID=3 and b.PackID is not null
	Union
	Select a.PackID,a.ShipTypeID,a.StdID,b.SendID,c.DocTyp,c.DocID,
		DocLet=isnull(d.DocLet,''),DocPto=isnull(d.DocPto,0),
		DocNum=isnull(d.DocNum,0),DocTypeID=a.ShipTypeID
	From [log].[Packages] a
	Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
	Left Outer Join [sal].[DevRejected] c On b.SendID=c.WorkID
	Left Outer Join [sto].[DispatchNotes] d On d.DocID=c.DisID
	Where a.ShipTypeID=4 and b.PackID is not null
	Union
	Select a.PackID,a.ShipTypeID,a.StdID,b.SendID,DocTyp='XX',DocID=c.PackID,
		DocLet='',DocPto=0,DocNum=0,DocTypeID=a.ShipTypeID
	From [log].[Packages] a
	Left Outer Join [log].[PackagesDetail] b On a.PackID=b.PackID
	Left Outer Join [log].[Packages] c On b.SendID=c.PackID
	Where a.ShipTypeID=9 and b.PackID is not null
GO

