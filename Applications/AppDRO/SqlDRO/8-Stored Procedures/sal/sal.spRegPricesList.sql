Create Or Alter Procedure [sal].[uspGetPricesListProd]
(
	@GPListID int,@PListID1 int,
	@PListID2 int,@PListID3 int,
	@PListID4 int,@PListID5 int,
	@LaboratoryID int,@DrugID int,
	@PTypeID int,@HTypeID int,
	@GroupID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetPricesListProd] 13,1,2,0,0,0,0,0,0,0,0,'mc'
--tomar precios bases de publico o de precios formados en listas de compras
--tomar los costos desde las listas de compras
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PListID,PListName=a.Name,a.DaysDue,a.BasListID,a.PerAdj,
			ProductID=c.EntityID,ProductName=e.Name,Detail=e.Detail,
			e.HTypeID,e.UPrice,e.UPriceDate,e.Units,e.PAdjCost,e.PAdjPrec,
			LaboratoryName=isnull(f.Name,''),DrugName=isnull(g.Name,''),
			PTypeName=isnull(h.Name,''),
			Disc1=isnull(d.Disc1,0),Disc2=isnull(d.Disc2,0),
			PTope=isnull(d.PTope,0),b.ApplyPTope,
			PurListID=b.PListID,Cost=e.ReplCost
		From [sal].[PricesList] a
		Left Outer Join [sal].[PriceListTypes] b On a.PListTypeID=b.PListTypeID
		Left Outer Join [pro].[ProductGroupsDetail] c On c.GroupName='PRODUCTOS'
			and c.GroupID=@GPListID
		Left Outer Join [sal].[PricesListProducts] d On a.PListID=d.PListID
			and c.EntityID=d.ProductID
		Left Outer Join [pro].[Products] e On c.EntityID=e.ProductID
		Left Outer Join [alf].[Laboratories] f On e.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On e.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On e.PTypeID=h.PTypeID
		Where a.PListID In (@PListID1,@PListID2,@PListID3,@PListID4,@PListID5)
			and (@LaboratoryID=0 or @LaboratoryID=e.LaboratoryID)
			and (@DrugID=0 or @DrugID=e.DrugID)
			and (@PTypeID=0 or @PTypeID=e.PTypeID)
			and (@HTypeID=0 or @HTypeID=e.HTypeID)
			and (@GroupID=0 or c.EntityID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and a.Enabled=1
			and d.ProductID is not null
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspUpdPricesListProd]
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