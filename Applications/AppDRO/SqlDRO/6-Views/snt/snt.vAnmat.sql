Create Or Alter View [snt].[vAnmatLocalidades]
As
Select a.LocalidadID,a.Nombre,a.ProvinciaID,
	Provincia=isnull(b.Nombre,''),ProvCode=isnull(c.ProvCode,''),
	a.CodigoPostal,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
	From [snt].[AnmatLocalidades] a
	Left Outer Join [snt].[AnmatProvincias] b On a.ProvinciaID=b.ProvinciaID
	Left Outer Join [gen].[Provinces] c On rtrim(b.Nombre)=rtrim(c.Name)
GO

Create Or Alter View [snt].[vAnmatAgentes]
As
	Select a.GLN,a.Nombre,a.ATypeID,ATypeName=isnull(c.Name,''),
		a.Cuit,a.LocalidadID,Localidad=isnull(b.Nombre,''),
		ProvCode=isnull(b.ProvCode,''),a.CodigoPostal,
		Provincia=isnull(b.Provincia,''),a.ProvinciaID,
		a.Direccion,a.Numero,a.EntreCalle1,a.EntreCalle2,
		a.Telefono,a.Email,a.FechaAlta,a.FechaBaja,a.FechaModi,
		a.Active,a.Agente,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [snt].[AnmatAgentes] a
		Left Outer Join [snt].[vAnmatLocalidades] b On a.LocalidadID=b.LocalidadID
		Left Outer Join [snt].[AgentTypes] c On a.ATypeID=c.ATypeID
GO

Create Or Alter View [snt].[vAnmatLaboratorios]
As
	Select a.GLN,Laboratorio=a.Nombre
		From [snt].[AnmatAgentes] a
		Where a.ATypeID=5
GO


Create Or Alter View [snt].[vAnmatMedicamentos]
As
	Select a.GTIN,a.Descripcion,a.Presentacion,
		a.GLN,Laboratorio=isnull(b.Laboratorio,''),
		a.DisposicionID,Disposicion=isnull(c.Descripcion,''),
		a.FormaID,FormaFarmaceutica=isnull(d.Descripcion,''),
		a.Unidades,a.FechaAlta,a.FechaModi,
		a.Active,a.UpdUser,a.UpdDate,a.CreUser,a.CreDate
		From [snt].[AnmatMedicamentos] a
		Left Outer Join [snt].[vAnmatLaboratorios] b On a.GLN=b.GLN
		Left Outer Join [snt].[AnmatDisposiciones] c On a.DisposicionID=c.DisposicionID
		Left Outer Join [snt].[AnmatFormasFarmaceutica] d On a.FormaID=d.FormaID
GO

