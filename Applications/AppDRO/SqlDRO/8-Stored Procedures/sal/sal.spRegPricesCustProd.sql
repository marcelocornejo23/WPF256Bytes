--Select * From sal.PricesCustProducts
--GO

Create Or Alter Procedure [sal].[uspGetProductsPre]
(
	@CustomerID int,@SearchText varchar(100),
	@UserLog varchar(20)
)
As
--exec [sal].[uspGetProductsPre] 101,'41088','mc'
--exec [sal].[uspGetProductsPre] 101,'L','mc'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select a.ProductID,ProductName=a.Name,a.Detail,a.UnitName,
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,''),a.Active,
				PTypeName=isnull(d.name,''),a.Units,a.Power,
				a.DosageID,a.MUnitID,a.HTypeID,a.PriceUnq,
				UnitPrice=a.UPrice,UnitPCost=a.ReplCost,
				CustomerID=@CustomerID,CustomerName=isnull(e.name,''),
				InvTypeID=isnull(e.InvTypeID,0),InvTypeName=isnull(f.name,''),
				Disc1=isnull(y.Disc1,isnull(z.Disc1,0)),
				Disc2=isnull(y.Disc2,isnull(z.Disc2,0)),
				PTope=isnull(y.PTope,isnull(z.PTope,0))
				From [pro].[Products] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
				Left Outer Join [sal].[vCustomersBase] e On e.CustomerID=@CustomerID
				Left Outer Join [sal].[InvTypes] f On e.InvTypeID=f.InvTypeID
				Left Outer Join [sal].[PricesCustProducts] y On a.ProductID=y.ProductID
					and y.CustomerID=e.CustomerID and y.InvTypeID=e.InvTypeID
				Left Outer Join [sal].[PricesListProducts] z On a.ProductID=z.ProductID
					and e.PListID=z.PListID
				Where (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and a.Enabled=1
		Else
			Select a.ProductID,ProductName=a.Name,a.Detail,a.UnitName,
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,''),a.Active,
				PTypeName=isnull(d.name,''),a.Units,a.Power,
				a.DosageID,a.MUnitID,a.HTypeID,a.PriceUnq,
				UnitPrice=a.UPrice,UnitPCost=a.ReplCost,
				CustomerID=@CustomerID,CustomerName=isnull(e.name,''),
				InvTypeID=isnull(e.InvTypeID,0),InvTypeName=isnull(f.name,''),
				Disc1=isnull(y.Disc1,isnull(z.Disc1,0)),
				Disc2=isnull(y.Disc2,isnull(z.Disc2,0)),
				PTope=isnull(y.PTope,isnull(z.PTope,0))
				From [pro].[Products] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
				Left Outer Join [sal].[vCustomersBase] e On e.CustomerID=@CustomerID
				Left Outer Join [sal].[InvTypes] f On e.InvTypeID=f.InvTypeID
				Left Outer Join [sal].[PricesCustProducts] y On a.ProductID=y.ProductID
					and y.CustomerID=e.CustomerID and y.InvTypeID=e.InvTypeID
				Left Outer Join [sal].[PricesListProducts] z On a.ProductID=z.ProductID
					and e.PListID=z.PListID
				Where Convert(int,@SearchText)=a.ProductID
					and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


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
			UnitPrice=d.UPrice,d.UPriceDate,d.Units,UnitPCost=d.ReplCost,
			LaboratoryName=isnull(e.Name,''),DrugName=isnull(f.Name,''),
			PTypeName=isnull(g.Name,''),PurListID=0,
			a.Disc1,a.Disc2,a.PTope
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
		@XmlPathProdDels varchar(100),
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
			Delete a From [sal].[PricesCustProducts] a
				Left Outer Join OpenXml (@iDoc,@XmlPathProdDels,2) 
					With (InvTypeID int,CustomerID int,ProductID int) x
					On a.InvTypeID=x.InvTypeID 
						and a.CustomerID=x.CustomerID
						and a.ProductID=x.ProductID
					Where x.CustomerID is not null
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
