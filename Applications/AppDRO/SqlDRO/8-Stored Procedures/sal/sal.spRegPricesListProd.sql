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
			PTypeName=isnull(h.Name,''),PurListID=b.PListID,
			e.Active,e.Discontinued,e.InPriceList,
			Disc1=isnull(d.Disc1,0),Disc2=isnull(d.Disc2,0),
			PTope=isnull(d.PTope,0),b.ApplyPTope,e.LPrice,
			e.PDisc1,e.PDisc2,e.PDisc3,e.UCostCli,e.UpdReplCosN,
			e.BaseCost,e.UpdBaseCost,e.ReplCostDate,e.InfNote,e.CostCtrlDate,
			CostCtrlDays=case when e.ReplCostUpdDays>0 then e.ReplCostUpdDays
				when e.HTypeID=1 and f.DaysUpdCostTroq>0 then f.DaysUpdCostTroq
				when e.HTypeID<>1 and f.DaysUpdCostHosp>0 then f.DaysUpdCostHosp
				when e.HTypeID=1 then p.DaysUpdCostTroq
				when e.HTypeID<>1 then p.DaysUpdCostHosp end,
			ProdClipID=isnull(y.COD,0),ProdClipName=isnull(y.NOM,''),
			ClipUnits=isnull(y.UNI,0),ClipCost=isnull(y.COC,0),
			ClipStock=isnull(y.STO,0)+isnull(y.DEV,0)+isnull(y.REC,0)
				-isnull(y.REV,0)-isnull(y.DEC,0)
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
		Left Outer Join [dbo].[Parameters] p On p.ParameterID=1
		Left Outer Join [pro].[ProductsErpHos] x On e.ProductID=x.ProductID
		Left Outer Join [256DBF].[dbf].[prdStoBOS] y On isnull(x.ProdCliID,case when e.ProductID<80000 then e.ProductID else 0 end)=y.COD
		Where a.PListID=@PListID and e.InPriceList=1
			and (@LaboratoryID=0 or @LaboratoryID=e.LaboratoryID)
			and (@DrugID=0 or @DrugID=e.DrugID)
			and (@PTypeID=0 or @PTypeID=e.PTypeID)
			and (@HTypeID=0 or @HTypeID=e.HTypeID)
			and (@GroupID=0 or c.EntityID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and a.Enabled=1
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
		Select a.PListID,PListName=a.Name,a.DaysDue,a.BasListID,
			a.PerUtiSug,a.PerHosSug,a.PerUtiAdj,a.PerHosAdj,
			ProductID=c.EntityID,ProductName=e.Name,Detail=e.Detail,
			e.HTypeID,e.DrugID,e.DosageID,e.Power,e.MUnitID,e.PriceUnq,
			DosageComp=case when isnull(i.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),e.DosageID),3) else i.DosageComp end,
			e.UPrice,e.UPriceDate,e.Units,e.PAdjCost,e.PAdjPrec,
			LaboratoryName=isnull(f.Name,''),DrugName=isnull(g.Name,''),
			PTypeName=isnull(h.Name,''),e.InfNote,
			Disc1=isnull(d.Disc1,0),Disc2=isnull(d.Disc2,0),
			PTope=isnull(d.PTope,0),b.ApplyPTope,
			PurListID=b.PListID,e.BaseCost,e.UCostCli,e.UpdReplCosN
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
			and e.InPriceList=1
			and (@LaboratoryID=0 or @LaboratoryID=e.LaboratoryID)
			and (@DrugID=0 or @DrugID=e.DrugID)
			and (@PTypeID=0 or @PTypeID=e.PTypeID)
			and (@HTypeID=0 or @HTypeID=e.HTypeID)
			and (@GroupID=0 or c.EntityID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and a.Enabled=1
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
			PurListID=b.PListID,e.BaseCost,e.UCostCli,e.UpdReplCosN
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
			and e.InPriceList=1
			and (@LaboratoryID=0 or @LaboratoryID=e.LaboratoryID)
			and (@DrugID=0 or @DrugID=e.DrugID)
			and (@PTypeID=0 or @PTypeID=e.PTypeID)
			and (@HTypeID=0 or @HTypeID=e.HTypeID)
			and (@GroupID=0 or c.EntityID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and a.Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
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
			PurListID=b.PListID,e.BaseCost,e.InfNote,a.PerUtiAdj,e.UCostCli,e.UpdReplCosN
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
			and e.InPriceList=1
			and (@LaboratoryID=0 or @LaboratoryID=e.LaboratoryID)
			and (@DrugID=0 or @DrugID=e.DrugID)
			and (@PTypeID=0 or @PTypeID=e.PTypeID)
			and (@HTypeID=0 or @HTypeID=e.HTypeID)
			and (@GroupID=0 or c.EntityID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and a.Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspUpdPricesVtosBase]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	
	Begin Try
		Set @Flag=1
		Begin Transaction
            --VENCIMIENTOS CORTOS--------------------------------------
			Update [sal].[PricesListProducts]
				Set Disc1=z.Disc1,Disc2=z.Disc2,
					UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[PricesListProducts] y,
				(Select a.PListID,b.ProductID,b.Disc1,b.Disc2
					From [sal].[PricesList] a
					Left Outer Join [sal].[PricesListProducts] b On b.PListID=1
					Left Outer Join [sal].[PricesListProducts] c On a.PListID=c.PListID and b.ProductID=c.ProductID
					Where b.ProductID in (Select ProductID From [pro].[Products] Where HTypeID=7)) z
				Where y.PListID=z.PListID and y.ProductID=z.ProductID
					and (y.Disc1<>z.Disc1 or y.Disc2<>z.Disc2)
			Insert [sal].[PricesListProducts]
				(PListID,ProductID,Disc1,Disc2,UpdUser)
				Select a.PListID,b.ProductID,b.Disc1,b.Disc2,@UserLog
					From [sal].[PricesList] a
					Left Outer Join [sal].[PricesListProducts] b On b.PListID=1
					Left Outer Join [sal].[PricesListProducts] c On a.PListID=c.PListID and b.ProductID=c.ProductID
					Where b.ProductID in (Select ProductID From [pro].[Products] Where HTypeID=7)
						and c.ProductID is null
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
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
				Set InfNote=z.InfNote
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,InfNote=x.InfNote
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,InfNote varchar(250)) x
					Left Outer Join [pro].[Products] p On x.ProductID=p.ProductID
					Where x.ProductID=p.ProductID and x.InfNote<>p.InfNote) z
				Where y.ProductID=z.ProductID
			Update [pro].[Products]
				Set HTypeID=z.HTypeID
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,
					HTypeID=case when upper(SaleType)='E' then 1
						when upper(SaleType)='H' then 2
						when upper(SaleType)='I' then 3
						when upper(SaleType)='F' then 4
						when upper(SaleType)='X' then 5 
						when upper(SaleType)='S' then 6
						when upper(SaleType)='V' then 7
						when upper(SaleType)='Z' then 8 
						else 0 end
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,SaleType char(1)) x
					Group By x.ProductID,x.SaleType) z
				Where y.ProductID=z.ProductID 
					and z.HTypeID>0
					and y.HTypeID<>Z.HTypeID 
			Update [pro].[Products]
				Set UPrice=z.UPrice,PAdjPrec=z.PAdjPrec,
					InPriceList=z.InPriceList
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,UPrice=x.UPrice,
					PAdjPrec=x.PAdjPrec,InPriceList=x.InPriceList
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,InPriceList bit,
						UPrice money,PAdjPrec decimal(19,7)) x
					Group By x.ProductID,x.UPrice,
						x.PAdjPrec,x.InPriceList) z
				Where y.ProductID=z.ProductID and y.HTypeID>1 
					and (y.UPrice<>z.UPrice or y.PAdjPrec<>z.PAdjPrec)
			Update [pro].[Products]
				Set InPriceList=z.InPriceList,
					Active=case when z.InPriceList=1 then 1 else y.Active end,
					Enabled=case when z.InPriceList=1 then 1 else y.Enabled end
				From [pro].[Products] y,
				(Select ProductID=x.ProductID,InPriceList=x.InPriceList
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,InPriceList bit) x
					Group By x.ProductID,x.InPriceList) z
				Where y.ProductID=z.ProductID
					and y.InPriceList<>z.InPriceList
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
					Group By z.PListID,z.ProductID,z.Disc1,z.Disc2
			Exec sp_xml_removedocument @iDoc
			Delete [sal].[PricesListProducts]
				Where ProductID In 
				(Select ProductID From [pro].[Products] Where InPriceList=0)
			Exec [sal].[uspUpdPricesVtosBase] @UserLog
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
			Delete [sal].[PricesListProducts]
				Where ProductID In 
				(Select ProductID From [pro].[Products] Where InPriceList=0)
			Exec [sal].[uspUpdPricesVtosBase] @UserLog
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
