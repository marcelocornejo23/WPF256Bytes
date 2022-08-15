Create Or Alter Procedure [snt].[uspGetAnmatAgentes]
(
	@Gln char(13),@Cuit char(11),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select * From [snt].[AnmatAgentes]
			Where (@Gln<>'' or @Cuit<>'')
				and (@Gln='' or Gln=@Gln)
				and (@Cuit='' or Cuit=@Cuit)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspUpdAnmatAgentes]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [snt].[AgentTypes]
				(ATypeID,Name)
				Select Distinct x.id_tipo_agente,x.nombre_tipo_agente
					From OpenXml (@iDoc,@XmlPath,2)
					With (id_tipo_agente int,nombre_tipo_agente varchar(50)) x
					Left Outer Join [snt].[AgentTypes] z On x.id_tipo_agente=z.ATypeID
					Where z.ATypeID is null
			Insert Into [snt].[AnmatProvincias] (ProvinciaID,Nombre)
				Select Distinct x.id_provincia,
					case when substring(upper(x.nombre_provincia),4,5)='RDOBA' 
					then 'CORDOBA' else upper(x.nombre_provincia) end
					From OpenXml (@iDoc,@XmlPath,2)
					With (id_provincia int,nombre_provincia nvarchar(250)) x
					Left Outer Join [snt].[AnmatProvincias] z On 
						case when substring(upper(x.nombre_provincia),4,5)='RDOBA' then 'CORDOBA' 
							else upper(x.nombre_provincia) end=rtrim(z.nombre)
					Where z.ProvinciaID is null
			Update [snt].[AnmatLocalidades]
				Set CodigoPostal=z.CodigoPostal,ProvinciaID=z.ProvinciaID
				From [snt].[AnmatLocalidades] y,
				(Select Distinct LocalidadID=id_localidad,
					CodigoPostal=isnull(codigo_postal,''),ProvinciaID=id_provincia
					From OpenXml (@iDoc,@XmlPath,2)
					With (id_localidad int,codigo_postal nvarchar(250),id_provincia int)) z
				Where y.LocalidadID=z.LocalidadID
			Insert Into [snt].[AnmatLocalidades]
				(LocalidadID,Nombre,ProvinciaID,CodigoPostal)
				Select Distinct id_localidad,nombre_localidad,id_provincia,''
					From OpenXml (@iDoc,@XmlPath,2)
					With (id_localidad int,nombre_localidad nvarchar(250),id_provincia int) x
					Left Outer Join [snt].[AnmatLocalidades] z On x.id_localidad=z.LocalidadID
					Where z.LocalidadID is null
			Update [snt].[AnmatAgentes]
				Set Nombre=z.Nombre,ATypeID=z.ATypeID,Cuit=z.Cuit,LocalidadID=z.LocalidadID,
					Direccion=z.Direccion,Numero=z.Numero,EntreCalle1=z.EntreCalle1,
					EntreCalle2=z.EntreCalle2,CodigoPostal=z.CodigoPostal,ProvinciaID=z.ProvinciaID,
					Telefono=z.Telefono,Email=z.Email,
					Active=case when z.FechaBaja<getdate() and z.FechaBaja>'20010101' then 0 else 1 end,
					FechaAlta=z.FechaAlta,FechaModi=z.FechaModi,FechaBaja=z.FechaBaja,
					UpdUser=@UserLog,UpdDate=getdate()
				From [snt].[AnmatAgentes] y,
				(Select Distinct GLN=gln,Nombre=isnull(razon_social,''),ATypeID=id_tipo_agente,
					Cuit=cuit,LocalidadID=id_localidad,ProvinciaID=id_provincia,
					Direccion=isnull(direccion,''),
					EntreCalle1=isnull(entre_calle_1,''),EntreCalle2=isnull(entre_calle_2,''),
					Numero=isnull(numero,''),CodigoPostal=isnull(codigo_postal,''),
					Telefono=isnull(telefono,''),Email=isnull(email,''),
					FechaAlta=fechaalta,FechaBaja=fechabaja,FechaModi=fechamodi
					From OpenXml (@iDoc,@XmlPath,2)
					With (codigo_postal nvarchar(250),cuit nvarchar(250),id_tipo_agente int,
						direccion nvarchar(250),email nvarchar(250),id_provincia int,
						entre_calle_1 nvarchar(250),entre_calle_2 nvarchar(250),
						fechaalta datetime,fechamodi datetime,fechabaja datetime,
						gln nvarchar(250),id_localidad int,nombre_tipo_agente nvarchar(250),
						numero nvarchar(250),razon_social nvarchar(250),telefono nvarchar(250))) z
				Where y.GLN=z.GLN
			Insert Into [snt].[AnmatAgentes]
				(GLN,Nombre,ATypeID,Cuit,LocalidadID,ProvinciaID,Direccion,EntreCalle1,EntreCalle2,
					Numero,CodigoPostal,Telefono,Email,Active,FechaAlta,FechaBaja,FechaModi,CreUser)
				Select Distinct GLN=x.gln,Nombre=isnull(x.razon_social,''),ATypeID=x.id_tipo_agente,
					Cuit=x.cuit,LocalidadID=x.id_localidad,x.id_provincia,Direccion=isnull(x.direccion,''),
					EntreCalle1=isnull(x.entre_calle_1,''),EntreCalle2=isnull(x.entre_calle_2,''),
					Numero=isnull(x.numero,''),CodigoPostal=isnull(x.codigo_postal,''),
					Telefono=isnull(x.telefono,''),Email=isnull(x.email,''),
					Active=case when x.FechaBaja<getdate() and x.FechaBaja>'20010101' then 0 else 1 end,
					FechaAlta=x.fechaalta,FechaBaja=x.fechabaja,FechaModi=x.fechamodi,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (codigo_postal nvarchar(250),cuit nvarchar(250),id_tipo_agente int,
						direccion nvarchar(250),email nvarchar(250),id_provincia int,
						entre_calle_1 nvarchar(250),entre_calle_2 nvarchar(250),
						fechaalta datetime,fechamodi datetime,fechabaja datetime,
						gln nvarchar(250),id_localidad int,nombre_tipo_agente nvarchar(250),
						numero nvarchar(250),razon_social nvarchar(250),telefono nvarchar(250)) x
					Left Outer Join [snt].[AnmatAgentes] z On x.gln=z.GLN
					Where z.GLN is null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Or Alter Procedure [snt].[uspGetAnmatGtinPropios]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select Distinct GTIN
			From [snt].[TransacInf] 
			Where GTIN<>''
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspUpdAnmatStock]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [snt].[AnmatStock]
			Insert Into [snt].[AnmatStock]
				(GTIN,NumeroSerial,UpdUser)
				Select Distinct GTIN=x.gtin,NumeroSerial=x.serie,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (gtin char(14),serie char(20)) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [snt].[uspUpdAnmatTransaccionesNoConfirmadas]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [snt].[AnmatTransaccionesNoConfirmadas]
				Where TransNum in (Select Distinct _id_transaccion
				From OpenXml (@iDoc,@XmlPath,2)
					With (_id_transaccion bigint))
			Insert Into [snt].[AnmatTransaccionesNoConfirmadas]
				(TransNum,TransNumGlobal,GLNOrigen,RazonSocialOrigen,
					GLNDestino,RazonSocialDestino,GTIN,NumeroSerial,
					Vencimiento,Lote,FechaTransaccion,id_evento,
					d_evento,FechaEvento,n_remito,n_factura,UpdUser)
				Select TransNum=x._id_transaccion,TransNumGlobal=x._id_transaccion_global,
					GLNOrigen=x._gln_origen,RazonSocialOrigen=x._razon_social_origen,
					GLNDestino=x._gln_destino,RazonSocialDestino=x._razon_social_destino,
					GTIN=x._gtin,NumeroSerial=x._numero_serial,
					Vencimiento=isnull(x._vencimiento,''),Lote=isnull(x._lote,''),
					FechaTransaccion=x.fechatransaccion,
					id_evento=isnull(x._id_evento,''),d_evento=isnull(x._d_evento,''),
					x.fechaevento,n_remito=isnull(x._n_remito,''),
					n_factura=isnull(x._n_factura,''),@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (_d_evento nvarchar(250),fechaevento datetime,
						fechatransaccion datetime,_gln_destino char(14),
						_gln_origen char(14),_gtin char(14),_id_evento nvarchar(250),
						_id_transaccion bigint,_id_transaccion_global bigint,
						_lote nvarchar(250),_n_remito nvarchar(250),_n_factura nvarchar(250),
						_nombre nvarchar(250),_numero_serial varchar(20),
						_razon_social_destino nvarchar(250),
						_razon_social_origen nvarchar(250),
						_vencimiento nvarchar(250)) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [snt].[uspUpdAnmatMedicamentos]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @XmlMonodrogaPath varchar(100)=@XmlPath+'/monodrogas/monodroga'
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [snt].[AnmatMonodrogas]
				(MonodrogaID,Descripcion,CreUser)
				Select Distinct x._c_monodroga,x._d_monodroga,@UserLog
					From OpenXml (@iDoc,@XmlMonodrogaPath,2)
					With (_c_monodroga int,_d_monodroga nvarchar(250)) x
					Left Outer Join [snt].[AnmatMonodrogas] z On x._c_monodroga=z.MonodrogaID
					Where z.MonodrogaID is null
			Insert Into [snt].[AnmatGtinMonodrogas]
				(GTIN,MonodrogaID,UpdUser)
				Select Distinct x.gtin,x._c_monodroga,@UserLog
					From OpenXml (@iDoc,@XmlMonodrogaPath,2)
					With (gtin char(14) '../../gtin',_c_monodroga int) x
					Left Outer Join [snt].[AnmatGtinMonodrogas] z On x.gtin=z.GTIN
						and x._c_monodroga=z.MonodrogaID
					Where z.GTIN is null
			Insert Into [snt].[AnmatDisposiciones]
				(Descripcion,CreUser)
				Select Distinct upper(isnull(x.disposicion_trazabilidad,'')),@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (disposicion_trazabilidad nvarchar(250)) x
					Left Outer Join [snt].[AnmatDisposiciones] z On upper(isnull(x.disposicion_trazabilidad,''))=z.Descripcion
					Where z.DisposicionID is null
			Insert Into [snt].[AnmatFormasFarmaceutica]
				(Descripcion,CreUser)
				Select Distinct upper(isnull(x.forma,'')),@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (forma nvarchar(250)) x
					Left Outer Join [snt].[AnmatFormasFarmaceutica] z On upper(isnull(x.forma,''))=z.Descripcion
					Where z.FormaID is null
			Update [snt].[AnmatMedicamentos]
				Set Descripcion=z.Descripcion,Presentacion=z.Presentacion,GLN=z.GLN,
					DisposicionID=z.DisposicionID,FormaID=z.FormaID,Unidades=z.Unidades,
					FechaAlta=z.FechaAlta,FechaModi=z.FechaModi,Active=z.Active,
					UpdUser=@UserLog,UpdDate=getdate()
				From [snt].[AnmatMedicamentos] y,
				(Select GTIN=x.gtin,Descripcion=isnull(x.descripcion,''),Presentacion=isnull(x.presentacion,''),
					GLN=x.gln,DisposicionID=isnull(a.DisposicionID,0),FormaID=isnull(b.FormaID,0),Unidades=x.unidades,
					FechaAlta=x.fechaalta,FechaModi=x.fechamodi,Active=x.active
					From OpenXml (@iDoc,@XmlPath,2)
					With (descripcion nvarchar(250),disposicion_trazabilidad nvarchar(250),
						fechaalta datetime,fechamodi datetime,active bit,
						forma nvarchar(250),gln char(13),gtin char(14),presentacion nvarchar(250),unidades int) x
					Left Outer Join [snt].[AnmatDisposiciones] a On upper(isnull(x.disposicion_trazabilidad,''))=a.Descripcion
					Left Outer Join [snt].[AnmatFormasFarmaceutica] b On upper(isnull(x.forma,''))=b.Descripcion) z
				Where y.GTIN=z.GTIN
			Insert Into [snt].[AnmatMedicamentos]
				(GTIN,Descripcion,Presentacion,GLN,DisposicionID,FormaID,Unidades,FechaAlta,FechaModi,Active,CreUser)
				Select Distinct GTIN=x.gtin,Descripcion=isnull(x.descripcion,''),Presentacion=isnull(x.presentacion,''),
					GLN=x.gln,DisposicionID=isnull(a.DisposicionID,0),FormaID=isnull(b.FormaID,0),Unidades=x.unidades,
					FechaAlta=x.fechaalta,FechaModi=x.fechamodi,Active=x.active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (descripcion nvarchar(250),disposicion_trazabilidad nvarchar(250),
						fechaalta datetime,fechamodi datetime,fechabaja datetime,active bit,
						forma nvarchar(250),gln char(13),gtin char(14),presentacion nvarchar(250),unidades int) x
					Left Outer Join [snt].[AnmatDisposiciones] a On upper(isnull(x.disposicion_trazabilidad,''))=a.Descripcion
					Left Outer Join [snt].[AnmatFormasFarmaceutica] b On upper(isnull(x.forma,''))=b.Descripcion
					Left Outer Join [snt].[AnmatMedicamentos] z On x.gtin=z.GTIN
					Where z.GTIN is null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


Create Or Alter Procedure [snt].[uspUpdAnmatAgente]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [snt].[AnmatAgentes]
				Set Active=case when z.FechaBaja<getdate() and z.FechaBaja>'20010101' then 0 else 1 end,
					FechaAlta=z.FechaAlta,FechaModi=z.FechaModi,FechaBaja=z.FechaBaja,
					UpdUser=@UserLog,UpdDate=getdate()
				From [snt].[AnmatAgentes] y,
				(Select Distinct GLN=gln,
					FechaAlta=fechaalta,FechaBaja=fechabaja,FechaModi=fechamodi
					From OpenXml (@iDoc,@XmlPath,2)
					With (gln nvarchar(250),
						fechaalta datetime,fechamodi datetime,fechabaja datetime)) z
				Where y.GLN=z.GLN
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

