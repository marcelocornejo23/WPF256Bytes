Create Or Alter Procedure [soc].[uspUpdTransaction03S]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@XmlPathRecetas varchar(200),@XmlPathDetalle varchar(300),
	@XmlPathProductos varchar(300),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [soc].[Respuesta03S]
				(MsgID,Credencial,Fecha,Hora,PrestadorCuit,RtaCod,RtaDescripcion,NroReferencia,CreUser)
				Select x.MsgID,x.Credencial,x.Fecha,x.Hora,x.PrestadorCuit,x.RtaCod,x.RtaDescripcion,x.NroReferencia,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (MsgID varchar(120),Fecha char(8),Hora varchar(10),PrestadorCuit varchar(11),
						RtaCod varchar(100),RtaDescripcion varchar(max),
						NroReferencia varchar(100),Credencial varchar(100)) x
					Left Outer Join [soc].[Respuesta03S] z On x.MsgID=z.MsgID
					Where z.MsgID is null
			Insert Into [soc].[Respuesta03SRecetas]
				(MsgID,FormularioNumero,FormularioFecha,FormularioTipo,FormularioSerie,NroReceta,Prescriptor)
				Select x.MsgID,x.FormularioNumero,x.FormularioFecha,x.FormularioTipo,x.FormularioSerie,x.NroReceta,x.Prescriptor
					From OpenXml (@iDoc,@XmlPathRecetas,2) 
					With (MsgID varchar(120),FormularioNumero varchar(50),FormularioFecha char(8),FormularioTipo varchar(100),
						FormularioSerie varchar(100),NroReceta varchar(50),Prescriptor varchar(300)) x
					Left Outer Join [soc].[Respuesta03SRecetas] z On x.MsgID=z.MsgID
						and x.FormularioNumero=z.FormularioNumero
					Where z.MsgID is null
			Insert Into [soc].[Respuesta03SRecetasDetalle]
				(MsgID,FormularioNumero,Item)
				Select x.MsgID,x.FormularioNumero,x.Item
					From OpenXml (@iDoc,@XmlPathDetalle,2) 
					With (MsgID varchar(120),FormularioNumero varchar(50),Item varchar(500)) x
					Left Outer Join [soc].[Respuesta03SRecetasDetalle] z On x.MsgID=z.MsgID
						and x.FormularioNumero=z.FormularioNumero
						and x.Item=z.Item
					Where z.MsgID is null
			Insert Into [soc].[Respuesta03RRecetasProductos]
				(MsgID,FormularioNumero,NroLinea,NroItem,GenericoPresentacion,
					DrogaCodigo,DrogaDescripcion,CantidadPrescripta,AlfaBeta,
					Descripcion,CodTroquel,CodBarras,Estado)
				Select x.MsgID,x.FormularioNumero,x.NroLinea,x.NroItem,
					x.GenericoPresentacion,x.DrogaCodigo,x.DrogaDescripcion,
					x.CantidadPrescripta,x.AlfaBeta,x.Descripcion,x.CodTroquel,
					x.CodBarras,x.Estado
					From OpenXml (@iDoc,@XmlPathProductos,2) 
					With (MsgID varchar(120),FormularioNumero varchar(50),NroLinea int,
						NroItem int,GenericoPresentacion varchar(300),DrogaCodigo varchar(10),
						DrogaDescripcion varchar(300),CantidadPrescripta int,AlfaBeta int,
						CodTroquel varchar(10),CodBarras varchar(13),Descripcion varchar(300),
						Estado varchar(10)) x
					Left Outer Join [soc].[Respuesta03RRecetasProductos] z On x.MsgID=z.MsgID
						and x.FormularioNumero=z.FormularioNumero
						and x.NroLinea=z.NroLinea
						and x.NroItem=z.NroItem
					Where z.MsgID is null
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
