Create Or Alter Procedure [pur].[uspGetDrugsCostProd]
(
	@DrugID int,@Power varchar(16),
	@MUnitID int,@DosageID int,
	@LaboratoryID int,@GroupID int,
	@HTypeID int,@Active int,@Enabled int,
	@UserLog varchar(20)
)
As
--EXEC [pur].[uspGetDrugsCostProd] 10235,'10',3,201,0,0,0,1,1,'MC'
--EXEC [pur].[uspGetDrugsCostProd] 456,'300',3,201,0,0,0,1,1,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,ProductName=a.Name,Detail=a.detail,
			a.Active,a.Enabled,a.Units,a.BaseCost,
			a.HTypeID,a.Power,a.Marketed,a.QuoteReq,
			a.DrugID,DrugName=isnull(c.Name,''),
			a.MUnitID,MUnitName=isnull(d.Name,''),
			a.DosageID,DosageName=isnull(e.Name,''),e.DosageComp,
			a.LaboratoryID,LaboratoryName=isnull(b.Name,''),
			PTypeName=isnull(d.Name,''),a.UCostCli,a.UpdBaseCost,
			a.UPrice,UPriceDate,a.LPrice,a.LPriceDate,
			a.UpdUPrice,a.UpdLPrice,a.UpdReplCost,a.UpdReplCosN,
			a.BaseCost,a.AverageCost,a.ReplCostDate,
			a.PDisc1,a.PDisc2,a.PDisc3,a.PAdjPrec,a.PUtiCost,
			a.CostCtrlDate,a.CostCtrlUser,a.CostCtrlNote,
			CostCtrlDays=case when a.ReplCostUpdDays>0 then a.ReplCostUpdDays
			when a.HTypeID=1 and b.DaysUpdCostTroq>0 then b.DaysUpdCostTroq
			when a.HTypeID<>1 and b.DaysUpdCostHosp>0 then b.DaysUpdCostHosp
			when a.HTypeID=1 then p.DaysUpdCostTroq
			when a.HTypeID<>1 then p.DaysUpdCostHosp end,
			StockDis=isnull(z.QtyDisp,0),
			ProdClipID=isnull(y.COD,0),ProdClipName=isnull(y.NOM,''),
			ClipUnits=isnull(y.UNI,0),ClipCost=isnull(y.COC,0),
			ClipStock=isnull(y.STO,0)+isnull(y.DEV,0)+isnull(y.REC,0)
				-isnull(y.REV,0)-isnull(y.DEC,0),
			SupplierID=isnull(g.SupplierID,0),
			SupplierName=isnull(g.Name,''),
			DaysDue=isnull(g.DaysDue,0)
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [alf].[UnitsOfMeasurement] d On a.MUnitID=d.MUnitID
			Left Outer Join [alf].[DosageForms] e On a.DosageID=e.DosageID
			Left Outer Join [pro].[DosageCompForms] f On a.DosageID=f.DosageID
			Left Outer Join [pur].[vSuppliers] g On b.SupplierID=g.SupplierID
			Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=1
			Left Outer Join [pro].[ProductsErpHos] x On a.ProductID=x.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] y On isnull(x.ProdCliID,case when a.ProductID<80000 then a.ProductID else 0 end)=y.COD
			Where (@DrugID=0 or @DrugID=a.DrugID)
			and (@Power='' or @Power=a.Power)
			and (@MunitID=0 or @MUnitID=a.MUnitID)
			and (@DosageID=0 or (@DosageID=a.DosageID or a.DosageID in (Select DosageID From [pro].[DosageCompForms] Where DosageCompID=isnull(f.DosageCompID,0))))
			and (@LaboratoryID=0 or @LaboratoryID=a.LaboratoryID)
			and (@HTypeID=0 or @HTypeID=a.HTypeID)
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and case when @Active=0 then 1 when @Active=1 and a.Active=1 then 1 when @Active=2 and a.Active=0 then 1 else 0 end=1
			and case when @Enabled=0 then 1 when @Enabled=1 and a.Enabled=1 then 1 when @Enabled=2 and a.Enabled=0 then 1 else 0 end=1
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

Create Or Alter Procedure [pur].[uspUpdDrugsCostProd]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathProducts varchar(100),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pro].[Products]
				Set Marketed=z.Marketed,QuoteReq=z.QuoteReq
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,
					Marketed=x.Marketed,QuoteReq=x.QuoteReq
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,Marketed bit,QuoteReq bit) x) z
				Where y.ProductID=z.ProductID and
					(y.Marketed<>z.Marketed
						or y.QuoteReq<>z.QuoteReq) 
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
