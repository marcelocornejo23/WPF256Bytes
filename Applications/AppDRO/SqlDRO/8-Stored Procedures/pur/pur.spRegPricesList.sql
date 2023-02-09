Create Or Alter Procedure [pur].[uspGetPricesListProd]
(
	@PListID int,@LaboratoryID int,
	@DrugID int,@PTypeID int,
	@HTypeID int,@GroupID int,
	@InfNote bit,@InfDays bit,
	@StockCri bit,@TempLack bit,
	@AllowChg bit,@QuoteReq bit,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		--FALTA ALLOWDEV, STOCKSEG
		Select a.ProductID,a.Active,a.Units,
			a.Serialized,a.Labelled,a.SntInf,a.CTempID,a.CTypeID,
			a.HTypeID,a.DrugID,a.DosageID,a.Power,a.MUnitID,a.PriceUnq,
			ProductName=isnull(a.Name,''),Detail=isnull(a.detail,''),
			a.Discontinued,a.TempLack,a.StockMin,a.StockCri,
			a.AllowChg,a.QuoteReq,a.PAdjCost,a.ReplCost,
			a.InfDays,a.InfNote,a.InfUser,a.InfDate,
			LaboratoryName=isnull(b.Name,''),DrugName=isnull(c.Name,''),
			PTypeName=isnull(d.Name,''),StockDis=isnull(z.QtyDisp,0),
			PriceList=case when a.AlfaBetaID>0 and a.HTypeID=1 then a.PPrice else isnull(y.PriceLis,0) end,
			PriceDate=case when a.AlfaBetaID>0 and a.HTypeID=1 then a.PPriceDate else y.UpdDate end,
			Disc1=isnull(y.Disc1,0),Disc2=isnull(y.Disc2,0),
			Disc3=isnull(y.Disc3,0),Disc4=isnull(y.Disc4,0)
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
			Left Outer Join [pur].[PricesListProducts] y On a.ProductID=y.ProductID
				and y.PListID=@PListID
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=1
			Where (@LaboratoryID=0 or @LaboratoryID=a.LaboratoryID)
			and (@DrugID=0 or @DrugID=a.DrugID)
			and (@PTypeID=0 or @PTypeID=a.PTypeID)
			and (@HTypeID=0 or @HTypeID=a.HTypeID)
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and (@InfNote=0 or a.InfNote<>'')
			and (@InfDays=0 or datediff(dd,a.InfDate,getdate())>a.InfDays)
			and (@TempLack=0 or a.TempLack=1)
			and (@AllowChg=0 or a.AllowChg=1)
			and (@QuoteReq=0 or a.QuoteReq=1)
			and a.Enabled=1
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


Create Or Alter Procedure [pur].[uspUpdPricesListProd]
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
				Set ReplCost=z.ReplCost,PAdjCost=z.PAdjCost,
					Discontinued=z.Discontinued,TempLack=z.TempLack,
					AllowChg=z.AllowChg,QuoteReq=z.QuoteReq,
					StockMin=z.StockMin,StockCri=z.StockCri,
					InfNote=z.InfNote,InfDays=z.InfDays,
					InfUser=@UserLog,InfDate=getdate()
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,ReplCost=x.ReplCost,
					PAdjCost=x.PAdjCost,Discontinued=x.Discontinued,
					TempLack=x.TempLack,AllowChg=x.AllowChg,
					QuoteReq=x.QuoteReq,
					StockMin=x.StockMin,StockCri=x.StockCri,
					InfDays=x.InfDays,InfNote=x.InfNote
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,ReplCost money,UPrice money,
						PAdjCost decimal(19,7),Discontinued bit,
						TempLack bit,AllowChg bit,QuoteReq bit,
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
