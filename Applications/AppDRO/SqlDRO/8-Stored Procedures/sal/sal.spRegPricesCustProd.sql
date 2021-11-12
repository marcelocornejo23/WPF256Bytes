Create Or Alter Procedure [sal].[uspGetPricesCustProd]
(
	@InvTypeID int,@CustomerID int,@ProductID int,
	@LaboratoryID int,@DrugID int,
	@PTypeID int,@HTypeID int,
	@GroupID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetPricesCustProd] 1,111,0,0,0,0,0,0,'mc'
--tomar precios bases de publico o de precios formados en listas de compras
--tomar los costos desde las listas de compras
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.InvTypeID,InvTypeName=isnull(b.Name,''),
			a.CustomerID,CustomerName=isnull(c.Name,''),
			a.ProductID,ProductName=d.Name,Detail=d.Detail,
			d.HTypeID,d.DrugID,d.DosageID,d.Power,d.MUnitID,d.PriceUnq,
			d.UPrice,d.UPriceDate,d.Units,d.PAdjCost,d.PAdjPrec,
			LaboratoryName=isnull(e.Name,''),DrugName=isnull(f.Name,''),
			PTypeName=isnull(g.Name,''),
			PurListID=0,Cost=d.ReplCost
		From [sal].[PricesCustProducts] a
		Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Left Outer Join [sal].[Customers] c On a.CustomerID=c.CustomerID
		Left Outer Join [pro].[Products] d On a.ProductID=d.ProductID
		Left Outer Join [alf].[Laboratories] e On d.LaboratoryID=e.LaboratoryID
		Left Outer Join [alf].[Drugs] f On d.DrugID=f.DrugID
		Left Outer Join [pro].[ProductTypes] g On d.PTypeID=g.PTypeID
		Where (@InvTypeID=0 or a.InvTypeID=@InvTypeID)
			and (@CustomerID=0 or @CustomerID=a.CustomerID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@LaboratoryID=0 or @LaboratoryID=e.LaboratoryID)
			and (@DrugID=0 or @DrugID=d.DrugID)
			and (@PTypeID=0 or @PTypeID=d.PTypeID)
			and (@HTypeID=0 or @HTypeID=d.HTypeID)
			and (@GroupID=0 or d.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
			and d.Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspUpdPricesCustProd]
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
			Update [sal].[PricesCustProducts]
				Set Disc1=z.Disc1,Disc2=z.Disc2,
					UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[PricesCustProducts] y,
				(Select InvTypeID=x.InvTypeID,CustomerID=x.CustomerID,
					ProductID=x.ProductID,Disc1=x.Disc1,Disc2=x.Disc2
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (InvTypeID int,CustomerID int,ProductID int,
						Disc1 decimal(19,7),Disc2 decimal(9,2)) x) z
				Where y.InvTypeID=z.InvTypeID and y.CustomerID=z.CustomerID
					and y.ProductID=z.ProductID
					and (y.Disc1<>z.Disc1 or y.Disc2<>z.Disc2)
			Insert [sal].[PricesCustProducts]
				(InvTypeID,CustomerID,ProductID,Disc1,Disc2,UpdUser)
				Select z.InvTypeID,z.CustomerID,z.ProductID,
					z.Disc1,z.Disc2,@UserLog
					From OpenXml (@iDoc,@XmlPathProducts,2) 
					With (InvTypeID int,CustomerID int,ProductID int,
						Disc1 decimal(19,7),Disc2 decimal(9,2)) z
					Left Outer Join [sal].[PricesCustProducts] y On 
						y.InvTypeID=z.InvTypeID 
						and y.CustomerID=z.CustomerID
						and y.ProductID=z.ProductID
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
