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
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pro].[Products]
				Set UPrice=z.UPrice,PAdjPrec=z.PAdjPrec
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,UPrice=x.UPrice,PAdjPrec=x.PAdjPrec
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,UPrice money,PAdjPrec decimal(19,7)) x
					Group By x.ProductID,x.UPrice,x.PAdjPrec) z
				Where y.ProductID=z.ProductID and y.HTypeID>1 
					and (y.UPrice<>z.UPrice or y.PAdjPrec<>z.PAdjPrec)
			Update [sal].[PricesListProducts]
				Set Disc1=z.Disc1,Disc2=z.Disc2,
					UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[PricesListProducts] y,
				(Select PListID=x.PListID,ProductID=x.ProductID,
					Disc1=x.Disc1,Disc2=x.Disc2
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (PListID int,ProductID int,
						Disc1 decimal(19,7),Disc2 decimal(9,2)) x) z
				Where y.PListID=z.PListID and y.ProductID=z.ProductID
					and (y.Disc1<>z.Disc1 or y.Disc2<>z.Disc2)
			Insert [sal].[PricesListProducts]
				(PListID,ProductID,Disc1,Disc2,UpdUser)
				Select z.PListID,z.ProductID,z.Disc1,z.Disc2,@UserLog
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (PListID int,ProductID int,
						Disc1 decimal(19,7),Disc2 decimal(9,2)) z
					Left Outer Join [sal].[PricesListProducts] y On 
						y.PListID=z.PListID and y.ProductID=z.ProductID
				Where y.ProductID is null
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

Create Or Alter Procedure [sal].[uspGetPricesListBase]
(
	@PListID int,@GPListID int,
	@LaboratoryID int,@DrugID int,
	@PTypeID int,@HTypeID int,
	@GroupID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetPricesListBase] 1,13,0,0,0,0,0,'mc'
--tomar precios bases de publico o de precios formados en listas de compras
--tomar los costos desde las listas de compras
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PListID,PListName=a.Name,a.DaysDue,a.BasListID,a.PerUtiSug,
			ProductID=c.EntityID,ProductName=e.Name,Detail=e.Detail,
			e.HTypeID,e.DrugID,e.DosageID,e.Power,e.MUnitID,e.PriceUnq,
			DosageComp=case when isnull(i.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),e.DosageID),3) else i.DosageComp end,
			e.UPrice,e.UPriceDate,e.Units,e.PAdjCost,e.PAdjPrec,
			LaboratoryName=isnull(f.Name,''),DrugName=isnull(g.Name,''),
			PTypeName=isnull(h.Name,''),
			Disc1=isnull(d.Disc1,0),Disc2=isnull(d.Disc2,0),
			PTope=isnull(d.PTope,0),b.ApplyPTope,
			PurListID=b.PListID,Cost=e.ReplCost,
			PDisc1=e.Discount1,PDisc2=e.Discount2,
			e.UpdUPrice,e.UpdReplCost,e.ReplCostDate,e.InfNote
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
		Left Outer Join [alf].[DosageForms] i On e.DosageID=i.DosageID
		Where a.PListID=@PListID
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

Create Or Alter Procedure [sal].[uspGetPricesListDerv]
(
	@PListID int,@GPListID int,
	@LaboratoryID int,@DrugID int,
	@PTypeID int,@HTypeID int,
	@GroupID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetPricesListDerv] 2,13,0,0,0,0,0,'mc'
--tomar precios bases de publico o de precios formados en listas de compras
--tomar los costos desde las listas de compras
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PListID,PListName=a.Name,a.DaysDue,a.BasListID,a.PerUtiSug,
			ProductID=c.EntityID,ProductName=e.Name,Detail=e.Detail,
			e.HTypeID,e.DrugID,e.DosageID,e.Power,e.MUnitID,e.PriceUnq,
			DosageComp=case when isnull(i.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),e.DosageID),3) else i.DosageComp end,
			e.UPrice,e.UPriceDate,e.Units,e.PAdjCost,e.PAdjPrec,
			LaboratoryName=isnull(f.Name,''),DrugName=isnull(g.Name,''),
			PTypeName=isnull(h.Name,''),
			Disc1=isnull(d.Disc1,0),Disc2=isnull(d.Disc2,0),
			PTope=isnull(d.PTope,0),b.ApplyPTope,
			PurListID=b.PListID,Cost=e.ReplCost,
			PDisc1=e.Discount1,PDisc2=e.Discount2,
			e.UpdUPrice,e.UpdReplCost,e.ReplCostDate,e.InfNote,a.PerUtiAdj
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
		Left Outer Join [alf].[DosageForms] i On e.DosageID=i.DosageID
		Where (a.PListID=1 or a.PListID=@PListID)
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

Create Or Alter Procedure [sal].[uspGetPricesListComp]
(
	@GPListID int,@PListID1 int,
	@PListID2 int,@PListID3 int,
	@PListID4 int,@PListID5 int,
	@LaboratoryID int,@DrugID int,
	@PTypeID int,@HTypeID int,
	@GroupID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetPricesListComp] 13,1,2,0,0,0,0,0,0,0,0,'mc'
--tomar precios bases de publico o de precios formados en listas de compras
--tomar los costos desde las listas de compras
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PListID,PListName=a.Name,a.DaysDue,a.BasListID,a.PerUtiSug,
			ProductID=c.EntityID,ProductName=e.Name,Detail=e.Detail,
			e.HTypeID,e.DrugID,e.DosageID,e.Power,e.MUnitID,e.PriceUnq,
			DosageComp=case when isnull(i.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),e.DosageID),3) else i.DosageComp end,
			e.UPrice,e.UPriceDate,e.Units,e.PAdjCost,e.PAdjPrec,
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
		Left Outer Join [alf].[DosageForms] i On e.DosageID=i.DosageID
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

Create Or Alter Procedure [sal].[uspUpdPricesListBase]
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
				Set UPrice=z.UPrice,PAdjPrec=z.PAdjPrec
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,UPrice=x.UPrice,PAdjPrec=x.PAdjPrec
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,UPrice money,PAdjPrec decimal(19,7)) x
					Group By x.ProductID,x.UPrice,x.PAdjPrec) z
				Where y.ProductID=z.ProductID and y.HTypeID>1 
					and (y.UPrice<>z.UPrice or y.PAdjPrec<>z.PAdjPrec)
			Update [sal].[PricesListProducts]
				Set Disc1=z.Disc1,Disc2=z.Disc2,
					UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[PricesListProducts] y,
				(Select PListID=x.PListID,ProductID=x.ProductID,
					Disc1=x.Disc1,Disc2=x.Disc2
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (PListID int,ProductID int,
						Disc1 decimal(19,7),Disc2 decimal(9,2)) x) z
				Where y.PListID=z.PListID and y.ProductID=z.ProductID
					and (y.Disc1<>z.Disc1 or y.Disc2<>z.Disc2)
			Insert [sal].[PricesListProducts]
				(PListID,ProductID,Disc1,Disc2,UpdUser)
				Select z.PListID,z.ProductID,z.Disc1,z.Disc2,@UserLog
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (PListID int,ProductID int,
						Disc1 decimal(19,7),Disc2 decimal(9,2)) z
					Left Outer Join [sal].[PricesListProducts] y On 
						y.PListID=z.PListID and y.ProductID=z.ProductID
				Where y.ProductID is null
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
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[PricesListProducts]
				Set Disc1=z.Disc1,Disc2=z.Disc2,
					UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[PricesListProducts] y,
				(Select PListID=x.PListID,ProductID=x.ProductID,
					Disc1=x.Disc1,Disc2=x.Disc2
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (PListID int,ProductID int,
						Disc1 decimal(19,7),Disc2 decimal(9,2)) x) z
				Where y.PListID=z.PListID and y.ProductID=z.ProductID
					and (y.Disc1<>z.Disc1 or y.Disc2<>z.Disc2)
			Insert [sal].[PricesListProducts]
				(PListID,ProductID,Disc1,Disc2,UpdUser)
				Select z.PListID,z.ProductID,z.Disc1,z.Disc2,@UserLog
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (PListID int,ProductID int,
						Disc1 decimal(19,7),Disc2 decimal(9,2)) z
					Left Outer Join [sal].[PricesListProducts] y On 
						y.PListID=z.PListID and y.ProductID=z.ProductID
				Where y.ProductID is null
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

Create or Alter Procedure [sal].[uspGetPricesListBids]
(
	@PListID1 int,@PListID2 int,@GPListID int,
	@LaboratoryID int,@DrugID int,
	@PTypeID int,@HTypeID int,
	@GroupID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetPricesListBids] 6,1,13,0,0,0,0,0,'mc'
--tomar precios bases de publico o de precios formados en listas de compras
--tomar los costos desde las listas de compras
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PListID,PListName=a.Name,a.DaysDue,a.BasListID,a.PerUtiSug,
			ProductID=c.EntityID,ProductName=e.Name,Detail=e.Detail,
			e.HTypeID,e.DrugID,e.DosageID,e.Power,e.MUnitID,e.PriceUnq,
			DosageComp=case when isnull(i.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),e.DosageID),3) else i.DosageComp end,
			e.UPrice,e.UPriceDate,e.Units,e.PAdjCost,e.PAdjPrec,
			LaboratoryName=isnull(f.Name,''),DrugName=isnull(g.Name,''),
			PTypeName=isnull(h.Name,''),
			Disc1=isnull(d.Disc1,0),Disc2=isnull(d.Disc2,0),
			PTope=isnull(d.PTope,0),b.ApplyPTope,
			PurListID=b.PListID,Cost=e.ReplCost,
			PDisc1=e.Discount1,PDisc2=e.Discount2,
			e.UpdUPrice,e.UpdReplCost,e.ReplCostDate,e.InfNote,a.PerUtiAdj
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
		Left Outer Join [alf].[DosageForms] i On e.DosageID=i.DosageID
		Where (a.PListID=@PListID1 or a.PListID=@PListID2)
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
