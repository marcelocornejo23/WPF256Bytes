Create Or Alter Procedure [pur].[uspGetPricesListProd]
(
	@LaboratoryID int,@DrugID int,
	@PTypeID int,@HTypeID int,
	@GroupID int,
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
		Select a.ProductID,a.Active,a.Units,a.HTypeID,
			ProductName=isnull(a.Name,''),Detail=isnull(a.detail,''),
			UPrice=a.PPrice,UPriceDate=a.PPriceDate,
			a.Discontinued,a.TempLack,a.StockMin,a.StockCri,
			a.AllowChg,a.QuoteReq,a.PAdjCost,a.LastCost,
			a.InfDays,a.InfNote,a.InfUser,a.InfDate,
			LaboratoryName=isnull(b.Name,''),DrugName=isnull(b.Name,''),
			PTypeName=isnull(d.Name,''),
			StockDis=isnull(z.QtyDisp,0)
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
			Left Outer Join [pur].[PricesListProducts] y On a.ProductID=y.ProductID
				and y.PListID=1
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

