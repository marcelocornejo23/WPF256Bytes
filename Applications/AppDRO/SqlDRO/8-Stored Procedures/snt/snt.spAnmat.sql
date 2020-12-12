Create Or Alter Procedure [snt].[uspGetAnmatEstadoStock]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select EstadoID,Descripcion
			From [snt].[AnmatEstadoStock]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspGetAnmatStockControl]
(
	@EstadoID tinyint,@Gtin char(14),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.GTIN,a.NumeroSerial,a.SerialID,a.UpdUser,a.UpdDate,
			a.EstadoID,Estado=b.Descripcion,ProductID=isnull(c.ProductID,0),
			ProductName=isnull(c.Name,''),Detail=isnull(c.Detail,''),
			LaboratoryName=isnull(d.Name,'')
			From [snt].[AnmatStockControl] a
			Left Outer Join [snt].[AnmatEstadoStock] b On a.EstadoID=b.EstadoID
			Left Outer Join [pro].[Products] c On a.Gtin=c.Gtin 
			Left Outer Join [alf].[Laboratories] d On c.LaboratoryID=d.LaboratoryID
			Where (@EstadoID=0 or @EstadoID=a.EstadoID)
				and (@Gtin='' or @Gtin=a.GTIN)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspGetAnmatProvincias]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ProvinciaID,Nombre
			From [snt].[AnmatProvincias]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [snt].[uspGetAnmatLocalidades]
(
	@SearchText varchar(100),@SearchByID bit,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select LocalidadID,Nombre,ProvCode,Provincia,CodigoPostal
			From [snt].[vAnmatLocalidades]
			Where Substring(Nombre,1,len(@SearchText))=@SearchText
		Else
			If @SearchByID=1
				Select LocalidadID,Nombre,ProvCode,Provincia,CodigoPostal
				From [snt].[vAnmatLocalidades]
				Where Convert(int,@SearchText)=LocalidadID
			Else
				Select LocalidadID,Nombre,ProvCode,Provincia,CodigoPostal
				From [snt].[vAnmatLocalidades]
				Where len(@SearchText)=4 and
					Substring(CodigoPostal,1,len(@SearchText))=@SearchText
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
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

Create Or Alter Procedure [snt].[uspGetCrudAnmatAgentes] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(800),@Sql varchar(3000)
		Set @Source='[snt].[vAnmatAgentes]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [snt].[uspActCrudAnmatAgentes] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@Active bit,@Enabled bit,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [snt].[AnmatAgentes]
			Set Active=case when @Active is null then Active else @Active end,
				Agente=case when @Enabled is null then Agente else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [snt].[AnmatAgentes]
			Where GLN In (Select GLN From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (Gln char(13)))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter View [snt].[vAnmatLaboratorios]
As
	Select a.GLN,Laboratorio=a.Nombre
		From [snt].[AnmatAgentes] a
		Where a.GLN in (Select Distinct GLN From [snt].[AnmatMedicamentos])
GO

Create Or Alter Procedure [snt].[uspGetAnmatMonodrogas]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select MonodrogaID,Descripcion
			From [snt].[AnmatMonodrogas]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspGetAnmatFormasFarmaceuticas]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FormaID,Descripcion
			From [snt].[AnmatFormasFarmaceutica]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspGetAnmatDisposiciones]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select DisposicionID,Descripcion
			From [snt].[AnmatDisposiciones]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspRepAnmatMedicamentos]
(
	@Filter int,@GLN char(13),@MonodrogaID int,
	@DisposicionID tinyint,@FormaID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.* From [snt].[vAnmatMedicamentos] a
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@GLN='' or @GLN=a.GLN)
				and (@MonodrogaID=0 or a.GTIN In (Select GTIN From [snt].[AnmatGtinMonodrogas] Where MonodrogaID=@MonodrogaID))
				and (@DisposicionID=0 or @DisposicionID=a.DisposicionID or (@DisposicionID=100 and a.Disposicion=''))
				and (@FormaID=0 or @FormaID=a.FormaID or (@FormaID=100 and a.FormaFarmaceutica=''))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspGetCrudAnmatMedicamentos] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(800),@Sql varchar(3000)
		Set @Source='[snt].[vAnmatMedicamentos]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [snt].[uspGetCrudMonodrogasMed] 
(
	@GTIN char(14),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.MonodrogaID,Descripcion=isnull(b.Descripcion,'')
			From [snt].[AnmatGtinMonodrogas] a
			Left Outer Join [snt].[AnmatMonodrogas] b On a.MonodrogaID=b.MonodrogaID
			Where a.GTIN=@GTIN
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
