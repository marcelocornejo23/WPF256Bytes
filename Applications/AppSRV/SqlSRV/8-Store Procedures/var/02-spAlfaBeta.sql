ALTER Procedure [srv].[uspUpdAlfaBeta]
(
	@XmlPathProd varchar(50),@XmlPathList varchar(50),
	@XmlArticulos nvarchar(max),@XmlLaborato nvarchar(max),
	@XmlTipoVen nvarchar(max),@XmlTamanio nvarchar(max),
	@XmlFormas nvarchar(max),@XmlVia nvarchar(max),
	@XmlMonodro nvarchar(max),@XmlAcciones nvarchar(max),
	@XmlNuevaDro nvarchar(max),@XmlPotencia nvarchar(max),
	@XmlCantidad nvarchar(max),@XmlControl nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @iDoc int,@XmlDoc varchar(max)
	Begin Try
		Begin Transaction
			-- Articulos ------------------------------------------
			Set @XmlDoc=substring(@XmlArticulos,2,len(@XmlArticulos)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [alf].[Articulos]
				Set PrecioPublico=b.PrecioPublico,Vigencia=b.vigencia,
					Troquel=case when a.Troquel='' then b.Troquel else a.Troquel end,
					CodigoBarras=case when a.CodigoBarras='' then b.CodigoBarras else a.CodigoBarras end,
					Gtin=case when a.Gtin='' then b.Gtin else a.Gtin end
				From [alf].[Articulos] a,
				(Select id,preciopublico,vigencia,codigobarras,gtin,troquel
					From OpenXml (@iDoc,@XmlPathProd,2) 
					With (id int,preciopublico money,vigencia date,
						troquel varchar(8),codigobarras varchar(13),
						gtin varchar(14))) b
				Where a.id=b.id and a.vigencia<b.vigencia
				
			Set Identity_Insert [alf].[Articulos] On
			Insert Into [alf].[Articulos]
				(ID,Producto,Presentacion,preciopublico,vigencia,troquel,
					codigobarras,gtin,idlaboratorio,idtipoven,idcontrol,
					idtamanio,idforma,idvia,idmonodroga,idaccion,potencia,
					idpotencia,unidades,activo,importado,frio,iva,
					gravamen,celiaco,idcantidad,CreUser)
				Select a.id,a.producto,a.presentacion,a.preciopublico,
					a.vigencia,a.troquel,a.codigobarras,a.gtin,a.idlaboratorio,
					a.idtipoven,a.idcontrol,a.idtamanio,a.idforma,a.idvia,
					a.idmonodroga,a.idaccion,a.potencia,a.idpotencia,a.unidades,
					a.activo,a.importado,a.frio,a.iva,a.gravamen,
					a.celiaco,a.idcantidad,@UserLog
					From OpenXml (@iDoc,@XmlPathProd,2) 
					With (id int,producto varchar(50),presentacion varchar(50),
						preciopublico money, vigencia date,troquel varchar(8),
						codigobarras varchar(13),gtin varchar(14),
						idlaboratorio int,idtipoven int,idcontrol int,
						idtamanio int,idforma int,idvia int,idcantidad int,
						idmonodroga int,idaccion int,potencia varchar(10),
						idpotencia int,unidades int,activo bit,importado bit,
						frio bit,iva bit,gravamen bit,celiaco bit)	a
					Left Outer Join [alf].[Articulos] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[Articulos] Off					
			Exec sp_xml_removedocument @iDoc		
		
			-- Laboratorios ------------------------------------------
			Set @XmlDoc=substring(@XmlLaborato,2,len(@XmlLaborato)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[Laboratorios] On
			Insert Into [alf].[Laboratorios]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[Laboratorios] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[Laboratorios] Off
			Exec sp_xml_removedocument @iDoc
			
			-- Monodrogas ------------------------------------------
			Set @XmlDoc=substring(@XmlMonodro,2,len(@XmlMonodro)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[Monodrogas] On
			Insert Into [alf].[Monodrogas]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[Monodrogas] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[Monodrogas] Off
			Exec sp_xml_removedocument @iDoc	
			
			-- TipoVen ------------------------------------------
			Set @XmlDoc=substring(@XmlTipoVen,2,len(@XmlTipoVen)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[TipoVen] On
			Insert Into [alf].[TipoVen]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[TipoVen] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[TipoVen] Off
			Exec sp_xml_removedocument @iDoc
			
			-- Tamanio ------------------------------------------
			Set @XmlDoc=substring(@XmlTamanio,2,len(@XmlTamanio)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[Tamanio] On
			Insert Into [alf].[Tamanio]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[Tamanio] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[Tamanio] Off
			Exec sp_xml_removedocument @iDoc
			
			-- Formas ------------------------------------------
			Set @XmlDoc=substring(@XmlFormas,2,len(@XmlFormas)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[Formas] On
			Insert Into [alf].[Formas]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[Formas] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[Formas] Off
			Exec sp_xml_removedocument @iDoc							

			-- Via ------------------------------------------
			Set @XmlDoc=substring(@XmlVia,2,len(@XmlVia)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[Via] On
			Insert Into [alf].[Via]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[Via] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[Via] Off
			Exec sp_xml_removedocument @iDoc	
			
			-- Acciones ------------------------------------------
			Set @XmlDoc=substring(@XmlAcciones,2,len(@XmlAcciones)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[Acciones] On
			Insert Into [alf].[Acciones]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[Acciones] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[Acciones] Off
			Exec sp_xml_removedocument @iDoc		
			
			-- NuevaDro ------------------------------------------
			Set @XmlDoc=substring(@XmlNuevaDro,2,len(@XmlNuevaDro)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[NuevaDro] On
			Insert Into [alf].[NuevaDro]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[NuevaDro] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[NuevaDro] Off
			Exec sp_xml_removedocument @iDoc	
			
			-- Potencia ------------------------------------------
			Set @XmlDoc=substring(@XmlPotencia,2,len(@XmlPotencia)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[Potencia] On
			Insert Into [alf].[Potencia]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[Potencia] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[Potencia] Off
			Exec sp_xml_removedocument @iDoc	
																						
			-- Cantidad ------------------------------------------
			Set @XmlDoc=substring(@XmlCantidad,2,len(@XmlCantidad)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[Cantidad] On
			Insert Into [alf].[Cantidad]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[Cantidad] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[Cantidad] Off
			Exec sp_xml_removedocument @iDoc	
			
			-- Control ------------------------------------------
			Set @XmlDoc=substring(@XmlControl,2,len(@XmlControl)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set Identity_Insert [alf].[Control] On
			Insert Into [alf].[Control]
				(ID,Name,CreUser)
				Select a.id,a.des,@UserLog
					From OpenXml (@iDoc,@XmlPathList,2) 
					With (id int,des varchar(50))	a
					Left Outer Join [alf].[Control] b On a.id=b.ID
					Where b.ID is null
			Set Identity_Insert [alf].[Control] Off
			Exec sp_xml_removedocument @iDoc				
		Commit Transaction
	End Try
	Begin Catch
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@ErrorMessage Nvarchar(800),
			@ErrorSeverity Int,@ErrorState Int
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Select @ErrorMessage='SQLError Nº: '+Convert(varchar(10),@ErrorID)+
			' Proc: '+ErrorProcedure+' Line: '+Convert(varchar(10),ErrorLine)+
			' Msg: '+ErrorMessage,
			@ErrorSeverity=Error_Severity(),@ErrorState=Error_State()
			From [dbo].[ErrorLog]
			Where ErrorLogID=@ErrorID;
		Raiserror (@ErrorMessage,@ErrorSeverity,@ErrorState)
	End Catch
End
GO
