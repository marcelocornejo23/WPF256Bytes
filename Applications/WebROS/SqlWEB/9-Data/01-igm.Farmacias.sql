
Insert Into [igm].[Farmacias]
	(IdCliente,IdPraxys,Nombre,Provincia,Localidad,Direccion,CodigoPami,GLN,CUIT,UltimoPedido,CreUser)
	Select IdCliente,IdPraxys,
		Nombre=upper(Farmacia),upper(Provincia),upper(Localidad),upper(Direccion),
			isnull(CodigoPami,''),isnull(ltrim(rtrim(gln)),''),
			isnull(CUIT,''),UltimoPedido=convert(date,substring(UltimaSolicitudAutorizacion,1,4)+
			substring(UltimaSolicitudAutorizacion,6,2)+substring(UltimaSolicitudAutorizacion,9,2)),CreUser='MC'
		From [256ROS].[tmp].[FarmaciasRosfar250611]
		Where IdCliente is not null
GO

Select * From [igm].[Farmacias]
GO

Update [igm].[Farmacias]
	Set CustomerID=z.CustomerID,ERPVinculado=1,ERPDiferencias=0,
		Note='FCIA ACTIVA - CONCIDE CUIT,GLN, SIN DIFERENCIAS EN CODIGO PAMI'
	From [igm].[Farmacias] y,
	(Select	a.IdCliente,b.CustomerID
		From [igm].[Farmacias] a
		Left Outer Join [ERPRosfar].[Sales].[Customers] b On a.Cuit=b.Cuit and a.GLN=b.GLN and b.Active=1
			and (a.CodigoPami=b.PamiCode or rtrim(b.PamiCode)='')
		Where a.CustomerID=0 and b.CustomerID is not null) z
	Where y.IdCliente=z.IdCliente
GO
Update [igm].[Farmacias]
	Set CustomerID=z.CustomerID,ERPVinculado=1,ERPDiferencias=1,
		Note='FCIA ACTIVA - CONCIDE CUIT,GLN, NO COINCEDE CODIGO PAMI (DROGUERIA '+z.PamiCode+')'
	From [igm].[Farmacias] y,
	(Select	a.IdCliente,b.CustomerID,PamiCode=isnull(rtrim(b.PamiCode),'')
		From [igm].[Farmacias] a
		Left Outer Join [ERPRosfar].[Sales].[Customers] b On a.Cuit=b.Cuit and a.GLN=b.GLN and b.Active=1
			and a.CodigoPami<>b.PamiCode and rtrim(b.PamiCode)<>''
		Where a.CustomerID=0 and b.CustomerID is not null) z
	Where y.IdCliente=z.IdCliente
GO
Update [igm].[Farmacias]
	Set CustomerID=z.CustomerID,ERPVinculado=0,ERPDiferencias=1,
		Note='FCIA INACTIVA - CONCIDE CUIT,GLN Y CODIGO PAMI'
	From [igm].[Farmacias] y,
	(Select	a.IdCliente,b.CustomerID
		From [igm].[Farmacias] a
		Left Outer Join [ERPRosfar].[Sales].[Customers] b On a.Cuit=b.Cuit and a.GLN=b.GLN and b.Active=0
			and (a.CodigoPami=b.PamiCode or rtrim(b.pamicode)='')
		Where a.CustomerID=0 and b.CustomerID is not null) z
	Where y.IdCliente=z.IdCliente
GO
Update [igm].[Farmacias]
	Set CustomerID=z.CustomerID,ERPVinculado=0,ERPDiferencias=1,
		Note='FCIA INACTIVA - CONCIDE CUIT,GLN NO COINCEDE CODIGO PAMI (DROGUERIA '+z.PamiCode+')'
	From [igm].[Farmacias] y,
	(Select	a.IdCliente,b.CustomerID,PamiCode=isnull(rtrim(b.PamiCode),'')
		From [igm].[Farmacias] a
		Left Outer Join [ERPRosfar].[Sales].[Customers] b On a.Cuit=b.Cuit and a.GLN=b.GLN and b.Active=0
			and a.CodigoPami<>b.PamiCode and rtrim(b.PamiCode)<>''
		Where a.CustomerID=0 and b.CustomerID is not null) z
	Where y.IdCliente=z.IdCliente
GO
Update [igm].[Farmacias]
	Set ERPVinculado=0,ERPDiferencias=1,
		Note='FCIA NO REGISTRADA EN DROGUERIA'
	From [igm].[Farmacias] y,
	(Select	a.IdCliente
		From [igm].[Farmacias] a
		Left Outer Join [ERPRosfar].[Sales].[Customers] b On a.Cuit=b.Cuit and a.GLN=b.GLN 
		Where a.CustomerID=0 and b.CustomerID is null) z
	Where y.IdCliente=z.IdCliente
GO

Select ERPVinculado,ERPDiferencias,Note,Farmacias=count(idCliente)
From [igm].[Farmacias]
Group By ERPVinculado,ERPDiferencias,Note
Order By ERPVinculado desc,ERPDiferencias


Select * From [igm].[Farmacias]
where ERPVinculado=0 and ERPDiferencias=0 and note=''
GO
