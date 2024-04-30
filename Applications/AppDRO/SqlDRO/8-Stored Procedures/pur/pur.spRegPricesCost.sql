Create Or Alter Procedure [pur].[uspGetPricesCostProd]
(
	@LaboratoryID int,@DrugID int,@PTypeID int,
	@HTypeID int,@GroupID int, @UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,a.Active,a.Enabled,a.Units,a.AlfaBetaID,a.InPriceList,
			a.Serialized,a.Labelled,a.SntInf,a.CTempID,a.CTypeID,
			a.HTypeID,a.DrugID,a.DosageID,a.Power,a.MUnitID,a.PriceUnq,
			ProductName=a.Name,Detail=a.detail,
			a.CTempID,CTempName=isnull(e.Name,''),a.CTempNote,
			a.Discontinued,a.TempLack,a.StockMin,a.StockCri,
			a.AllowChg,a.AllowDev,a.QuoteReq,
			a.PAdjCost,a.PAdjPrec,a.PUtiCost,
			a.Discount1,a.Discount2,a.Discount3,
			a.ReplCostDate,a.ReplCostUser,a.ReplCostUpdID,a.UPrice,
			a.LPrice,a.LPriceDate,a.UpdLPrice,
			a.UpdUPrice,a.UpdReplCost,a.UpdBaseCost,
			a.InfNote,a.InfUser,a.InfDate,a.ClipperCost,
			InfDays=case when a.ReplCostUpdDays>0 then a.ReplCostUpdDays
			when a.HTypeID=1 and b.DaysUpdCostTroq>0 then b.DaysUpdCostTroq
			when a.HTypeID<>1 and b.DaysUpdCostHosp>0 then b.DaysUpdCostHosp
			when a.HTypeID=1 then p.DaysUpdCostTroq
			when a.HTypeID<>1 then p.DaysUpdCostHosp end,
			LaboratoryName=isnull(b.Name,''),DrugName=isnull(c.Name,''),
			PTypeName=isnull(d.Name,''),StockDis=isnull(z.QtyDisp,0),
			ProdClipID=isnull(y.COD,0),ProdClipName=isnull(y.NOM,''),
			ClipUnits=isnull(y.UNI,0),ClipCost=isnull(y.COC,0),
			ClipStock=isnull(y.STO,0)+isnull(y.DEV,0)+isnull(y.REC,0)
				-isnull(y.REV,0)-isnull(y.DEC,0)
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
			Left Outer Join [pro].[ConservationTemps] e On a.CTempID=e.CTempID
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=1
			Left Outer Join [pro].[ProductsErpHos] x On a.ProductID=x.ProductID
			Left Outer Join [256DBF].[dbf].[prdStoBOS] y On isnull(x.ProdCliID,case when a.ProductID<70000 then a.ProductID else 0 end)=y.COD
			Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
			Where (@LaboratoryID=0 or @LaboratoryID=a.LaboratoryID)
			and (@DrugID=0 or @DrugID=a.DrugID)
			and (@PTypeID=0 or @PTypeID=a.PTypeID)
			and (@HTypeID=0 or @HTypeID=a.HTypeID)
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and a.Enabled=1 and a.Active=1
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

--FALTA VER QUE VOY A GRABAR
Create Or Alter Procedure [pur].[uspUpdPricesCostProd]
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
				Set BaseCost=case when y.UpdBaseCost=1 then z.ReplCost else y.BaseCost end,
					PAdjCost=z.PAdjCost,
					Discontinued=z.Discontinued,TempLack=z.TempLack,
					AllowChg=z.AllowChg,AllowDev=z.AllowDev,
					QuoteReq=z.QuoteReq,ClipperCost=z.ClipperCost,
					StockMin=z.StockMin,StockCri=z.StockCri,
					InfNote=z.InfNote,InfDays=z.InfDays,
					InfUser=@UserLog,InfDate=getdate()
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,ReplCost=x.ReplCost,
					PAdjCost=x.PAdjCost,Discontinued=x.Discontinued,
					TempLack=x.TempLack,AllowChg=x.AllowChg,AllowDev=x.AllowDev,
					QuoteReq=x.QuoteReq,ClipperCost=x.ClipperCost,
					StockMin=x.StockMin,StockCri=x.StockCri,
					InfDays=x.InfDays,InfNote=x.InfNote
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,
						Discount1 smallmoney,Discount2 smallmoney,
						Active bit,Enabled bit,
						ReplCost money,UPrice money,
						PAdjCost decimal(19,7),Discontinued bit,
						TempLack bit,AllowChg bit,AllowDev bit,
						QuoteReq bit,ClipperCost bit,
						StockMin int,StockCri int,
						InfDays int,InfNote varchar(250)) x) z
				Where y.ProductID=z.ProductID and
					(y.ReplCost<>z.ReplCost 
						or y.PAdjCost<>z.PAdjCost 
						or y.Discontinued<>z.Discontinued
						or y.TempLack<>z.TempLack
						or y.AllowChg<>z.AllowChg
						or y.StockMin<>z.StockMin
						or y.StockCri<>z.StockCri
						or y.InfDays<>z.InfDays
						or y.InfNote<>z.InfNote)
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
