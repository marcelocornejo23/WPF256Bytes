Create Or Alter Procedure [alf].[uspGetProductPrice]
(
	@AlfaBetaID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PPriceDate,a.PPrice
			From [alf].[UpdPrices] a
			Where a.AlfaBetaID=@AlfaBetaID
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [alf].[uspAddProcTherapeuticClass]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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

			--LO USO PARA CORREGIR LOS ACENTOS PROCESANDO ACIOFARSINACENTOS.TXT
			--Update [alf].[TherapeuticClass]
			--	Set Name=x.Description
			--	From [alf].[TherapeuticClass] a,
			--	OpenXml (@iDoc,@XmlPath,2) 
			--		With (Code int,Description varchar(50)) x
			--	Where a.TClassID=x.Code

			Set Identity_Insert [alf].[TherapeuticClass] On
			Insert Into [alf].[TherapeuticClass]
				(TClassID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[TherapeuticClass] b On a.Code=b.TClassID
					Where b.TClassID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[TherapeuticClass] Off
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

Create Or Alter Procedure [alf].[uspAddProcDosageForms]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set Identity_Insert [alf].[DosageForms] On
			Insert Into [alf].[DosageForms]
				(DosageID,Name,Active,CreUser)
				Select Code,Description,1,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[DosageForms] b On a.Code=b.DosageID
					Where b.DosageID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[DosageForms] Off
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

Create Or Alter Procedure [alf].[uspAddProcDrugs]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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

			--LO USO PARA CORREGIR LOS ACENTOS PROCESANDO MONODROSINACENTOS.DAT
			--Update [alf].[Drugs]
			--	Set Name=x.Description
			--	From [alf].[Drugs] a,
			--	OpenXml (@iDoc,@XmlPath,2) 
			--		With (Code int,Description varchar(50)) x
			--	Where a.DrugID=x.Code

			Set Identity_Insert [alf].[Drugs] On
			Insert Into [alf].[Drugs]
				(DrugID,Name,Active,CreUser)
				Select Code,Description,1,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[Drugs] b On a.Code=b.DrugID
					Where b.DrugID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[Drugs] Off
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

Create Or Alter Procedure [alf].[uspAddProcMultiDrugs]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set Identity_Insert [alf].[MultiDrugs] On
			Insert Into [alf].[MultiDrugs]
				(MDrugID,Name,Active,CreUser)
				Select Code,Description,1,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[MultiDrugs] b On a.Code=b.MDrugID
					Where b.MDrugID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[MultiDrugs] Off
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

Create Or Alter Procedure [alf].[uspAddProcSizeTypes]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set Identity_Insert [alf].[SizeTypes] On
			Insert Into [alf].[SizeTypes]
				(ZTypeID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[SizeTypes] b On a.Code=b.ZTypeID
					Where b.ZTypeID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[SizeTypes] Off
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

Create Or Alter Procedure [alf].[uspAddProcUnitTypes]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set Identity_Insert [alf].[UnitTypes] On
			Insert Into [alf].[UnitTypes]
				(UTypeID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[UnitTypes] b On a.Code=b.UTypeID
					Where b.UTypeID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[UnitTypes] Off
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

Create Or Alter Procedure [alf].[uspAddProcUnitsOfMeasurement]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set Identity_Insert [alf].[UnitsOfMeasurement] On
			Insert Into [alf].[UnitsOfMeasurement]
				(MUnitID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[UnitsOfMeasurement] b On a.Code=b.MUnitID
					Where b.MUnitID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[UnitsOfMeasurement] Off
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

Create Or Alter Procedure [alf].[uspAddProcAdministrationMethods]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set Identity_Insert [alf].[AdministrationMethods] On
			Insert Into [alf].[AdministrationMethods]
				(AMethID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[AdministrationMethods] b On a.Code=b.AMethID
					Where b.AMethID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[AdministrationMethods] Off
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

Create Or Alter Procedure [alf].[uspAddProcLaboratories]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set Identity_Insert [alf].[Laboratories] On
			Insert Into [alf].[Laboratories]
				(LaboratoryID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[Laboratories] b On a.Code=b.LaboratoryID
					Where b.LaboratoryID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[AdministrationMethods] Off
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

Create Or Alter Procedure [alf].[uspUpdProcBarCode]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Update [pro].[Products]
				Set BarCode=b.BarCode,AlfUser=@UserLog,AlfDate=GETDATE()
				From [pro].[Products] a,
				(Select a.AlfaBetaID,BarCode=case when z.AlfaBetaID is not null then '' else a.BarCode end
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,BarCode char(13)) a
					Left Outer Join [pro].[Products] z On rtrim(a.BarCode)<>'' and a.BarCode=z.BarCode and a.AlfaBetaID<>z.AlfaBetaID) b
				Where a.AlfaBetaID=b.AlfaBetaID
					and rtrim(a.BarCode)='' and rtrim(b.BarCode)<>''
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

Create Or Alter Procedure [alf].[uspUpdProcGtin]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Update [pro].[Products]
				Set Gtin=b.Gtin,Serialized=case when b.Serialized=1 then 1 else a.Serialized end,
					SNTInf=case when b.SNTInf=1 then 1 else a.SNTInf end,
					BarCode=substring(b.Gtin,2,13),
					AlfUser=@UserLog,AlfDate=GETDATE()
				From [pro].[Products] a,
				(Select AlfaBetaID=a.AlfaBetaID,Gtin=case when z.AlfaBetaID is not null then '' else a.Gtin end,
					Serialized=case when isnull(c.DisposicionID,0)>1 then 1 else 0 end,
					SNTInf=case when isnull(c.DisposicionID,0)>1 then 1 else 0 end
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,Gtin char(14)) a
					Left Outer Join [pro].[Products] z On rtrim(a.Gtin)<>'' and a.Gtin=z.Gtin and a.AlfaBetaID<>z.AlfaBetaID
					Left Outer Join [snt].[AnmatMedicamentos] c On a.Gtin=c.Gtin) b
				Where a.AlfaBetaID=b.AlfaBetaID
					and rtrim(a.Gtin)='' and rtrim(b.Gtin)<>''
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

Create Or Alter Procedure [alf].[uspUpdProcManextra]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Declare @AlfDate date=(Select Top 1 substring(FileName,1,8)
				From OpenXml (@iDoc,@XmlPath,2)	With (FileName varchar(50)))
			Update [pro].[Products]
				Set ZTypeID=case when a.ZTypeID=0 then case when b.ZTypeID=0 then 10 
						when b.ZTypeID=9 then 11 else b.ZTypeID end else a.ZTypeID end,
					HTypeID=case when a.HTypeID=0 then case when b.ZTypeID=11 then 2 
						when b.ZTypeID=9 then 2 else 1 end else a.HTypeID end,
					TClassID=case when a.TClassID=0 then b.TClassID else a.TClassID end,
					DrugID=case when a.DrugID=0 then b.DrugID else a.DrugID end,
					DosageID=case when a.DosageID=0 then b.DosageID else a.DosageID end,
					Power=case when rtrim(a.Power)='' then b.Power else a.Power end,
					MUnitID=case when a.MUnitID=0 then b.MUnitID else a.MUnitID end,
					UTypeID=case when a.UTypeID=0 then b.UTypeID else a.UTypeID end,
					AMethID=case when a.AMethID=0 then b.AMethID else a.AMethID end,
					AlfUser=@UserLog,AlfDate=@AlfDate
				From [pro].[Products] a,
				(Select AlfaBetaID,ZTypeID,TClassID,DrugID,
					DosageID,Power,MUnitID,UTypeID,AMethID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,ZTypeID int,TClassID int,
						DrugID int,DosageID int,Power char(16),
						MUnitID int,UTypeID int,AMethID int)) b
				Where a.AlfaBetaID=b.AlfaBetaID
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

Create Or Alter Procedure [alf].[uspAddProcProdMultiDrugs]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Insert Into [alf].[ProdMultiDrugs]
				(AlfaBetaID,MDrugID,Power,MUnitID)
				Select a.AlfaBetaID,a.MDrugID,a.Power,a.MUnitID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,MDrugID int,Power char(16),MUnitID int) a
					Left Outer Join [alf].[ProdMultiDrugs] b 
						On a.AlfaBetaID=b.AlfaBetaID and a.MDrugID=b.MDrugID
					Where b.MDrugID is null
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

--Create Or ALTER Procedure [alf].[uspAddProcManualDat]
--(
--	@XmlPath varchar(50),@XmlCollection nvarchar(max),
--		@UserLog varchar(20)
--)
--As
--Begin
--	Set Xact_Abort, NoCount On
--	Declare @Flag int
--	Declare @iDoc int,@XmlDoc varchar(max)	
--	Begin Try
--		Set @Flag=1
--		Begin Transaction
--			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
--			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
--			Declare @AlfDate date=(Select Top 1 substring(FileName,1,8)
--				From OpenXml (@iDoc,@XmlPath,2)	With (FileName varchar(50)))
--			Insert Into [alf].[UpdPrices]
--				(AlfaBetaID,PPriceDate,PPrice,FileName,UpdUser,UpdDate)
--				Select a.AlfaBetaID,a.PPriceDate,a.PPrice,a.FileName,@UserLog,@AlfDate
--					From OpenXml (@iDoc,@XmlPath,2) 
--					With (AlfaBetaID int,PPrice money,PPriceDate date,FileName varchar(50)) a
--					Left Outer Join [alf].[UpdPrices] b 
--						On a.AlfaBetaID=b.AlfaBetaID and a.PPriceDate=b.PPriceDate
--					Where b.AlfaBetaID Is Null and a.PPrice>0
--			Update [pro].[Products]
--				Set Troquel=case when RTRIM(a.Troquel)='' then b.Troquel else b.Troquel end,
--					BarCode=case when RTRIM(a.BarCode)='' then b.BarCode else a.BarCode end,
--					CTypeID=case when a.CTypeID=0 then b.CTypeID else a.CTypeID end,
--					STypeID=case when a.STypeID=0 then b.STypeID else a.STypeID end,
--					ZTypeID=case when a.ZTypeID=0 then case when b.ZTypeID=0 then 10 
--						when b.ZTypeID=9 then 11 else b.ZTypeID end else a.ZTypeID end,
--					HTypeID=case when a.HTypeID=0 then case when b.ZTypeID=11 then 2 
--						when b.ZTypeID=9 then 2 else 1 end else a.HTypeID end,
--					PPrice=case when a.PPriceDate<=b.PPriceDate then b.PPrice else a.PPrice end,
--					PPriceDate=case when a.PPriceDate<b.PPriceDate then b.PPriceDate else a.PPriceDate end,
--					--UPrice=case when a.UpdUPrice=1 and a.UPriceDate<=b.PPriceDate 
--					--	then b.PPrice else a.UPrice end,
--					--UPriceDate=case when a.UpdUPrice=1 and a.UPriceDate<=b.PPriceDate
--					--	then b.PPriceDate else a.UPriceDate end,
--					--ReplCost=case when a.UpdReplCost=1 and a.UPriceDate<=b.PPriceDate 
--					--	then a.UPrice-round(a.UPrice*a.Discount1/100,2)-
--					--		round((a.UPrice-round(a.UPrice*a.Discount1/100,2))*a.Discount2/100,2)
--					--		else a.ReplCost end,
--					--ReplCostDate=case when a.UpdReplCost=1 and a.UPriceDate<=b.PPriceDate
--					--	then b.PPriceDate else a.ReplCostDate end,
--					CTempID=b.CTempID,Imported=b.Imported,Discontinued=b.Discontinued,
--					AlfUser=@UserLog,AlfDate=@AlfDate
--				From [pro].[Products] a,
--				(Select AlfaBetaID=a.AlfaBetaID,a.Name,a.Detail,
--					PPrice=a.PPrice,PPriceDate=a.PPriceDate,
--					CTypeID=a.CTypeID,Imported=a.Imported,STypeID=a.STypeID,
--					IvaTasaID=case when a.IvaFcia=0 then 1 when a.Imported=1 then 3 else 2 end,
--					a.LaboratoryID,Discontinued=a.Discontinued,a.Units,ZTypeID=a.ZTypeID,
--					CTempID=case when a.Cold=0 then 1 else 2 end,
--					Troquel=case when y.AlfaBetaID Is Not Null then '' else a.Troquel end,
--					BarCode=case when x.AlfaBetaID Is Not Null then '' else a.BarCode end
--					From OpenXml (@iDoc,@XmlPath,2) 
--					With (AlfaBetaID int,Troquel char(7),
--						Name char(44),Detail char(24),
--						PPrice money,PPriceDate datetime,
--						CTypeID int,Imported bit,STypeID int,
--						IvaFcia bit,LaboratoryID int,Discontinued bit,
--						BarCode char(13),Units int,ZTypeID int,Cold bit) a
--					Left Outer Join [pro].[Products] x On rtrim(a.BarCode)<>'' and a.BarCode=x.BarCode and a.AlfaBetaID<>x.AlfaBetaID
--					Left Outer Join [pro].[Products] y On rtrim(a.Troquel)<>'' and a.Troquel=y.Troquel and a.AlfaBetaID<>y.AlfaBetaID) b
--				Where a.AlfaBetaID=b.AlfaBetaID	and b.PPrice>0		
			
--			--LO USO PARA CORREGIR LOS ACENTOS PROCESANDO MANUALSINACENTOS.DAT
--			--Update [pro].[Products]
--			--	Set Name=b.Name,Detail=b.Detail
--			--	From [pro].[Products] a,
--			--	OpenXml (@iDoc,@XmlPath,2) 
--			--		With (AlfaBetaID int,Name char(44),Detail char(24)) b
--			--	Where a.AlfaBetaID=b.AlfaBetaID	

--			--Update [alf].[Laboratories]
--			--	Set Name=x.LaboratoryName
--			--	From [alf].[Laboratories] a,
--			--	OpenXml (@iDoc,@XmlPath,2) 
--			--		With (LaboratoryID int,LaboratoryName char(16)) x
--			--	Where a.LaboratoryID=x.LaboratoryID


--			Set Identity_Insert [alf].[Laboratories] On
--			Insert Into [alf].[Laboratories]
--				(LaboratoryID,Name,Active)
--				Select a.LaboratoryID,a.LaboratoryName,1
--					From OpenXml (@iDoc,@XmlPath,2) 
--					With (LaboratoryID int,LaboratoryName char(16)) a
--					Left Outer Join [alf].[Laboratories] b
--						On a.LaboratoryID=b.LaboratoryID
--					Where b.LaboratoryID is null
--					Group By a.LaboratoryID,a.LaboratoryName
--			Set Identity_Insert [alf].[Laboratories] Off				
			
--			Set Identity_Insert [pro].[Products] On						
--			Insert Into [pro].[Products]
--				(ProductID,AlfaBetaID,Name,Detail,HTypeID,
--					PPrice,PPriceDate,UPrice,UPriceDate,
--					CTypeID,Imported,STypeID,UpdUPrice,
--					IvaTasaID,LaboratoryID,Discontinued,
--					Units,ZTypeID,CTempID,Troquel,BarCode)
--				Select ProductID=a.AlfaBetaID,
--					a.AlfaBetaID,a.Name,a.Detail,
--					HTypeID=case when b.ZTypeID=11 then 2 
--						when b.ZTypeID=9 then 2 else 1 end,
--					a.PPrice,a.PPriceDate,
--					UPrice=a.PPrice,UPriceDate=a.PPriceDate,
--					a.CTypeID,a.Imported,a.STypeID,
--					IvaTasaID=case when a.IvaFcia=0 then 1 
--						when a.Imported=1 then 3 else 2 end,
--					a.LaboratoryID,a.Discontinued,
--					a.Units,a.ZTypeID,UpdUPrice=1,
--					CTempID=case when a.Cold=0 then 1 else 2 end,
--					Troquel=case when y.AlfaBetaID Is Not Null then '' else a.Troquel end,
--					BarCode=case when x.AlfaBetaID Is Not Null then '' else a.BarCode end					
--					From OpenXml (@iDoc,@XmlPath,2) 
--					With (AlfaBetaID int,Troquel char(7),
--						Name char(44),Detail char(24),
--						PPrice money,PPriceDate datetime,
--						CTypeID int,Imported bit,STypeID int,
--						IvaFcia bit,LaboratoryID int,Discontinued bit,
--						BarCode char(13),Units int,ZTypeID int,Cold bit) a
--					Left Outer Join [pro].[Products] b 	On a.AlfaBetaID=b.AlfaBetaID 
--					Left Outer Join [pro].[Products] x On rtrim(a.BarCode)<>'' and a.BarCode=x.BarCode and a.AlfaBetaID<>x.AlfaBetaID
--					Left Outer Join [pro].[Products] y On rtrim(a.Troquel)<>'' and a.Troquel=y.Troquel and a.AlfaBetaID<>y.AlfaBetaID
--					Where b.AlfaBetaID is null
--			Set @Flag=@@Rowcount
--			Set Identity_Insert [pro].[Products] On
--			Exec sp_xml_removedocument @iDoc
--		Commit Transaction
--	End Try
--	Begin Catch
--		Set @Flag=-1
--		If @idoc is not null Exec sp_xml_removedocument @idoc
--		If @@Trancount>0 Rollback Transaction
--		Declare @ErrorID int,@RaisError bit=1
--		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
--	End Catch
--End
--Return @Flag
--GO

Create Or ALTER Procedure [alf].[uspAddProcManualDat]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Declare @AlfDate date=(Select Top 1 substring(FileName,1,8)
				From OpenXml (@iDoc,@XmlPath,2)	With (FileName varchar(50)))
			Insert Into [alf].[UpdPrices]
				(AlfaBetaID,PPriceDate,PPrice,FileName,UpdUser,UpdDate)
				Select a.AlfaBetaID,a.PPriceDate,a.PPrice,a.FileName,@UserLog,@AlfDate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,PPrice money,PPriceDate date,FileName varchar(50)) a
					Left Outer Join [alf].[UpdPrices] b 
						On a.AlfaBetaID=b.AlfaBetaID and a.PPriceDate=b.PPriceDate
					Where b.AlfaBetaID Is Null and a.PPrice>0
			Update [pro].[Products]
				Set Troquel=case when RTRIM(a.Troquel)='' then b.Troquel else b.Troquel end,
					BarCode=case when RTRIM(a.BarCode)='' then b.BarCode else a.BarCode end,
					CTypeID=case when a.CTypeID=0 then b.CTypeID else a.CTypeID end,
					STypeID=case when a.STypeID=0 then b.STypeID else a.STypeID end,
					ZTypeID=case when a.ZTypeID=0 then case when b.ZTypeID=0 then 10 
						when b.ZTypeID=9 then 11 else b.ZTypeID end else a.ZTypeID end,
					HTypeID=case when a.HTypeID=0 then case when b.ZTypeID=11 then 2 
						when b.ZTypeID=9 then 2 else 1 end else a.HTypeID end,
					PPrice=case when a.PPriceDate<=b.PPriceDate then b.PPrice else a.PPrice end,
					PPriceDate=case when a.PPriceDate<b.PPriceDate then b.PPriceDate else a.PPriceDate end,
					UPrice=case when a.UpdUPrice=1 and a.UPriceDate<=b.PPriceDate 
						then b.PPrice else a.UPrice end,
					UPriceDate=case when a.UpdUPrice=1 and a.UPriceDate<=b.PPriceDate
						then b.PPriceDate else a.UPriceDate end,
					CTempID=b.CTempID,Imported=b.Imported,Discontinued=b.Discontinued,
					AlfUser=@UserLog,AlfDate=@AlfDate
				From [pro].[Products] a,
				(Select AlfaBetaID=a.AlfaBetaID,a.Name,a.Detail,
					PPrice=a.PPrice,PPriceDate=a.PPriceDate,
					CTypeID=a.CTypeID,Imported=a.Imported,STypeID=a.STypeID,
					IvaTasaID=case when a.IvaFcia=0 then 1 when a.Imported=1 then 3 else 2 end,
					a.LaboratoryID,Discontinued=a.Discontinued,a.Units,ZTypeID=a.ZTypeID,
					CTempID=case when a.Cold=0 then 1 else 2 end,
					Troquel=case when y.AlfaBetaID Is Not Null then '' else a.Troquel end,
					BarCode=case when x.AlfaBetaID Is Not Null then '' else a.BarCode end
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,Troquel char(7),
						Name char(44),Detail char(24),
						PPrice money,PPriceDate datetime,
						CTypeID int,Imported bit,STypeID int,
						IvaFcia bit,LaboratoryID int,Discontinued bit,
						BarCode char(13),Units int,ZTypeID int,Cold bit) a
					Left Outer Join [pro].[Products] x On rtrim(a.BarCode)<>'' and a.BarCode=x.BarCode and a.AlfaBetaID<>x.AlfaBetaID
					Left Outer Join [pro].[Products] y On rtrim(a.Troquel)<>'' and a.Troquel=y.Troquel and a.AlfaBetaID<>y.AlfaBetaID) b
				Where a.AlfaBetaID=b.AlfaBetaID	and b.PPrice>0		
			
			--LO USO PARA CORREGIR LOS ACENTOS PROCESANDO MANUALSINACENTOS.DAT
			--Update [pro].[Products]
			--	Set Name=b.Name,Detail=b.Detail
			--	From [pro].[Products] a,
			--	OpenXml (@iDoc,@XmlPath,2) 
			--		With (AlfaBetaID int,Name char(44),Detail char(24)) b
			--	Where a.AlfaBetaID=b.AlfaBetaID	

			--Update [alf].[Laboratories]
			--	Set Name=x.LaboratoryName
			--	From [alf].[Laboratories] a,
			--	OpenXml (@iDoc,@XmlPath,2) 
			--		With (LaboratoryID int,LaboratoryName char(16)) x
			--	Where a.LaboratoryID=x.LaboratoryID


			Set Identity_Insert [alf].[Laboratories] On
			Insert Into [alf].[Laboratories]
				(LaboratoryID,Name,Active)
				Select a.LaboratoryID,a.LaboratoryName,1
					From OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,LaboratoryName char(16)) a
					Left Outer Join [alf].[Laboratories] b
						On a.LaboratoryID=b.LaboratoryID
					Where b.LaboratoryID is null
					Group By a.LaboratoryID,a.LaboratoryName
			Set Identity_Insert [alf].[Laboratories] Off				
			
			Set Identity_Insert [pro].[Products] On						
			Insert Into [pro].[Products]
				(ProductID,AlfaBetaID,Name,Detail,HTypeID,
					PPrice,PPriceDate,UPrice,UPriceDate,
					CTypeID,Imported,STypeID,
					IvaTasaID,LaboratoryID,Discontinued,
					Units,ZTypeID,CTempID,Troquel,BarCode)
				Select ProductID=a.AlfaBetaID,
					a.AlfaBetaID,a.Name,a.Detail,
					HTypeID=case when b.ZTypeID=11 then 2 
						when b.ZTypeID=9 then 2 else 1 end,
					a.PPrice,a.PPriceDate,
					UPrice=a.PPrice,UPriceDate=a.PPriceDate,
					a.CTypeID,a.Imported,a.STypeID,
					IvaTasaID=case when a.IvaFcia=0 then 1 
						when a.Imported=1 then 3 else 2 end,
					a.LaboratoryID,a.Discontinued,
					a.Units,a.ZTypeID,
					CTempID=case when a.Cold=0 then 1 else 2 end,
					Troquel=case when y.AlfaBetaID Is Not Null then '' else a.Troquel end,
					BarCode=case when x.AlfaBetaID Is Not Null then '' else a.BarCode end					
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,Troquel char(7),
						Name char(44),Detail char(24),
						PPrice money,PPriceDate datetime,
						CTypeID int,Imported bit,STypeID int,
						IvaFcia bit,LaboratoryID int,Discontinued bit,
						BarCode char(13),Units int,ZTypeID int,Cold bit) a
					Left Outer Join [pro].[Products] b 	On a.AlfaBetaID=b.AlfaBetaID 
					Left Outer Join [pro].[Products] x On rtrim(a.BarCode)<>'' and a.BarCode=x.BarCode and a.AlfaBetaID<>x.AlfaBetaID
					Left Outer Join [pro].[Products] y On rtrim(a.Troquel)<>'' and a.Troquel=y.Troquel and a.AlfaBetaID<>y.AlfaBetaID
					Where b.AlfaBetaID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [pro].[Products] On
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



