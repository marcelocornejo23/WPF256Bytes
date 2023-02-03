Create Or Alter Procedure [pro].[uspGetProductsDat]
(
	@LaboratoryID int,@DrugID int,@PTypeID int,
	@DosageID int,@HTypeID int,@AMethID int,
	@CTypeID int,@STypeID int,@TClassID int,
	@CTempID int,@Facturados bit,@Revisado bit,@Revisar bit,
	@Serialized bit,@Labelled bit,@Active bit,@SNTInf bit,
	@UserLog varchar(20)
)
As
--EXEC [pro].[uspGetProductsDat] 0,0,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,'MC'
Begin
	Begin Try
		Select a.ProductID,a.Name,a.Detail,a.UnitName,a.Units,a.Power,
			a.Troquel,a.BarCode,a.Gtin,a.Certificate,a.Active,a.Enabled,
			a.HTypeID,HTypeName=isnull(m.Name,''),a.InPriceList,
			a.CTempID,CTempName=isnull(l.Name,''),a.CTempNote,
			a.Serialized,a.Labelled,a.SNTInf,a.Discontinued,
			a.Revision,a.RevUser,a.RevDate,
			a.LaboratoryID,LaboratoryName=isnull(b.Name,''),
			a.DrugID,DrugName=isnull(c.Name,''),
			a.PTypeID,PTypeName=isnull(d.Name,''),
			a.DosageID,DosageName=isnull(e.Name,''),
			DosageComp=case when isnull(e.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),a.DosageID),3) else e.DosageComp end,
			DosageUnit=isnull(e.UnitName,''),
			a.MUnitID,MUnitName=isnull(f.Name,''),
			a.UTypeID,UTypeName=isnull(g.UnitName,''),
			a.AMethID,AMethName=isnull(h.Name,''),
			a.CTypeID,CTypeName=isnull(i.Name,''),
			a.STypeID,STypeName=isnull(j.Name,''),
			a.TClassID,TClassName=isnull(k.Name,''),
			ClipID=isnull(z.COD,0),ClipName=upper(isnull(z.NOM,'')),
			ClipUnit=upper(isnull(z.DES,''))
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c on a.DrugID=c.DrugID
			Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
			Left Outer Join [alf].[DosageForms] e On a.DosageID=e.DosageID
			Left Outer Join [alf].[UnitsOfMeasurement] f On a.MUnitID=f.MUnitID
			Left Outer Join [alf].[UnitTypes] g On a.UTypeID=g.UTypeID
			Left Outer Join [alf].[AdministrationMethods] h On a.AMethID=h.AMethID
			Left Outer Join [alf].[ControlTypes] i On a.CTypeID=i.CTypeID
			Left Outer Join [alf].[SaleTypes] j On a.STypeID=j.STypeID
			Left Outer Join [alf].[TherapeuticClass] k On a.TClassID=k.TClassID
			Left Outer Join [pro].[ConservationTemps] l On a.CTempID=l.CTempID
			Left Outer Join [pro].[SaleTypes] m On a.HTypeID=m.HTypeID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] z On z.COD>0 and z.COD=
				case when z.COD<80000 then a.AlfaBetaID else a.ProdCliID end
			Where (@Active=0 or a.Active=1)
				and (@LaboratoryID=a.LaboratoryID or @LaboratoryID=0)
				and (@DrugID=a.DrugID or @DrugID=0)
				and (@PTypeID=a.PTypeID or @PTypeID=0)
				and (@DosageID=a.DosageID or @DosageID=0)
				and (@HTypeID=a.HTypeID or @HTypeID=0)
				and (@AMethID=a.AMethID or @AMethID=0)
				and (@CTypeID=a.CTypeID or @CTypeID=0)
				and (@STypeID=a.STypeID or @STypeID=0)
				and (@TClassID=a.TClassID or @TClassID=0)
				and (@CTempID=a.CTempID or @CTempID=0)
				and (@Facturados=0 or (@Facturados=1 and 
					(a.ProductID>80000 or a.ProductID in 
						(Select ProductID From [sal].[InvDesProds] 
							Where ProductID<80000 Group By ProductID))))
				and (@Revisado=0 or (@Revisado=1 and a.Revision=1))
				and (@Revisar=0 or (@Revisar=1 and a.Revision=0))
				and (@Serialized=a.Serialized or @Serialized=0)
				and (@Labelled=a.Labelled or @Labelled=0)
				and (@SNTInf=a.SNTInf or @SNTInf=0)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [pro].[uspUpdProductsDat]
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
				Set Name=z.ProductName,Detail=z.Detail,UnitName=z.UnitName,
					Active=z.Active,Enabled=z.Enabled,InPriceList=z.InPriceList,
					BarCode=z.BarCode,Troquel=z.Troquel,Gtin=z.Gtin,
					Certificate=z.Certificate,HTypeID=z.HTypeID,CTempID=z.CTempID,
					SNTInf=z.SNTInf,Serialized=z.Serialized,Labelled=z.Labelled,
					Discontinued=z.Discontinued,Units=z.Units,
					LaboratoryID=z.LaboratoryID,DrugID=z.DrugID,PTypeID=z.PTypeID,
					DosageID=z.DosageID,MUnitID=z.MUnitID,UTypeID=z.UTypeID,
					AMethID=z.AMethID,CTypeID=z.CTypeID,STypeID=z.STypeID,
					TClassID=z.TClassID,
					RevUser=case when z.Revision=1 then @UserLog else y.RevUser end,
					RevDate=case when z.Revision=1 then getdate() else y.RevDate end,
					Revision=z.Revision,UpdUser=@UserLog,UpdDate=getdate()
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,ProductName=x.ProductName,
					Detail=x.Detail,UnitName=x.UnitName,Active=x.Active,
					Enabled=x.Enabled,InPriceList=x.InPriceList,
					BarCode=x.BarCode,Troquel=x.Troquel,Gtin=x.Gtin,
					Certificate=x.Certificate,HTypeID=x.HTypeID,
					CTempID=x.CTempID,SNTInf=x.SNTInf,
					Serialized=x.Serialized,Labelled=x.Labelled,
					Discontinued=x.Discontinued,Units=x.Units,
					LaboratoryID=x.LaboratoryID,DrugID=x.DrugID,
					PTypeID=x.PTypeID,DosageID=x.DosageID,
					MUnitID=x.MUnitID,UTypeID=x.UTypeID,
					AMethID=x.AMethID,CTypeID=x.CTypeID,
					STypeID=x.STypeID,TClassID=x.TClassID,
					Revision=x.Revision
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,ProductName varchar(50),
						Detail varchar(50),UnitName varchar(100),
						Active bit,Enabled bit,InPriceList bit,
						BarCode char(13),Troquel char(7),Power char(16),
						Gtin char(14),Certificate char(5),
						HTypeID int,CTempID int,SNTInf bit,
						Serialized bit,Labelled bit,Discontinued bit,
						Units int,LaboratoryID int,DrugID int,
						PTypeID int,DosageID int,MUnitID int,
						UTypeID int,AMethID int,CTypeID int,
						STypeID int,TClassID int,Revision bit) x) z
				Where y.ProductID=z.ProductID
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




