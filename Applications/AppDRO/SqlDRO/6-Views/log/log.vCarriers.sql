Create Or Alter View [log].[vCarriers]
As
	Select a.CarrierID,a.Name,a.ShortName,a.Active,a.Enabled,
		a.OwnCarrier,a.DirDispatch,a.DCarrierZoneID,
		a.AddressStreet,a.AddressNumber,a.AddressFloor,
		a.CityID,a.PostalCode,
		a.SupplierID,SupplierName=isnull(c.Name,''),
		ProvCode=isnull(b.ProvCode,''),
		ProvinceName=isnull(b.ProvinceName,''),
		CityName=isnull(b.name,''),
		CityPostalCode=isnull(b.PostalCode,''),
		a.Email,a.Phone,a.Fax,a.Contact,a.Note,
		a.Schedule,a.PickupTime,a.PickupRequest,
		a.PickupTimeStop,a.Incomes,
		a.ShipFileEmail,a.ShipFileEsp,
		a.ShipFileTxt,a.ShipFileXls,a.ShipFilePdf,
		a.ShipFileZip,a.ShipTxtHeader,a.ShipTxtSchema,
		a.ShipTxtFixed,a.ShipTxtSeparator,
		a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [log].[Carriers] a
		Left Outer Join [gen].[vCities] b On a.CityID=b.CityID
		Left Outer Join [pur].[Suppliers] c On a.SupplierID=c.SupplierID
GO

