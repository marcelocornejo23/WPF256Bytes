Create or Alter View [pur].[vQuoteRequestsDocPrices]
As
	Select a.DocID,a.DocDate,a.DesTyp,a.DesID,b.ProductID,b.Item,b.ExpDate,b.Note,b.PriceUnit,
		UnitPCost=b.UnitPrice-round(b.UnitPrice*b.Disc1/100,b.DecPrice)-
			round((b.UnitPrice-round(b.UnitPrice*b.Disc1/100,b.DecPrice))*b.Disc2/100,b.DecPrice)
	From [pur].[QuoteRequests] a
	Left Outer Join [pur].[QuoteRequestsDetail] b On a.DocID=b.DocID
	Where a.DesTyp<>''
GO

Create or Alter View [pur].[vOrdersDocPrices]
As
	Select a.DocID,a.DocDate,a.DesTyp,a.DesID,b.ProductID,b.Item,b.ExpDate,b.Note,b.PriceUnit,
		UnitPCost=b.UnitPrice-round(b.UnitPrice*b.Disc1/100,b.DecPrice)-
			round((b.UnitPrice-round(b.UnitPrice*b.Disc1/100,b.DecPrice))*b.Disc2/100,b.DecPrice)
	From [pur].[Orders] a
	Left Outer Join [pur].[OrdersDetail] b On a.DocID=b.DocID
	Where a.DesTyp<>''
GO

Create or Alter View [sal].[vPricesListProducts]
As
	Select a.PListid,a.ProductID,
		Disc1=case when d.ProductID is not null then d.Disc1 else a.Disc1 end,
		Disc2=case when d.ProductID is not null then d.Disc2 else a.Disc2 end,
		PTope=case when d.ProductID is not null then d.PTope else a.PTope end,
		PBase=case when d.ProductID is not null then d.PBase else a.PBase end,
		Note=case when d.ProductID is not null then 'O' else 'X' end
		From [sal].[PricesListProducts] a
		Left Outer Join [sal].[PricesList] b On a.PListID=b.PListID
		Left Outer Join [sal].[PricesList] c On b.LOferID=c.PListID
		Left Outer Join [sal].[PricesListProducts] d On c.PListID=d.PListID
			and a.ProductID=d.ProductID and c.Active=1
GO

Create Or Alter Function [sal].[ufnGetProductPrice] 
(
	@DocTyp char(2),@DocID int,
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp varchar(2),@DesID int,
	@PBase bit,@PerUtiSug smallmoney
)
Returns Table
As
Return
(
--si el costo pertenece a una orden de compra o una cotizacion especial
--o estamos en una licitacion y el descuento es el definido en el cliente
--debido a que el producto no fue definido en la lista de precios
--se debe establecer como precio final el resultado de aplicarle al costo
--la rentabilidad definida en la lista
--reestablecido el precio final se vuelve a calcular Disc1 y Disc2=0
Select a.ProductID,a.CostType,a.PriceType,a.UnitPCost,a.UnitPrice,a.DecPrice,a.UnitPCostDate,
	Disc1=case when ((a.PListTypeID=2 and a.PriceType='C') or a.CostType In ('O','C') or @PerUtiSug>0) and PriceType Not In ('L','P','E')
		then round(((a.UnitPrice-a.PriceCost)/a.UnitPrice)*100,5)
		else a.Disc1 end,
	Disc2=case when ((a.PListTypeID=2 and a.PriceType='C') or a.CostType In ('O','C') or @PerUtiSug>0) and PriceType Not In ('L','P','E')
		then 0
		else a.Disc2 end
	From (
	Select a.ProductID,
		UnitPCostDate=case
			when t.ProductID is not null then t.DocDate
			when u.ProductID is not null then u.DocDate
			else a.ReplCostDate end,
		CostType=case 
			when t.ProductID is not null then 'O'
			when u.ProductID is not null then 'C'
			when v.ProductID is not null then 'L'
			when w.ProductID is not null then 'P'
			else 'R' end,
		PriceType=case 
			when v.ProductID is not null then 'L'
			when w.ProductID is not null then 'P'
			when x.ProductID is not null then 'E'
			when y.ProductID is not null then 'G'
			when z.ProductID is not null then z.Note
			else 'C' end,
		UnitPCost=case
			when t.ProductID is not null then t.UnitPCost
			when u.ProductID is not null then u.UnitPCost
			when v.ProductID is not null then v.UnitPCost
			when w.ProductID is not null and w.FixPrice=1 then w.UnitPCost
			else a.BaseCost end,
		a.BaseCost,a.HTypeID,e.PListTypeID,e.PerUtiSug,
		UnitPrice=case 
			when v.ProductID is not null then v.UnitPrice
			when w.ProductID is not null and w.FixPrice=1 then w.UnitPrice
			when f.ApplyPTope=1 and @PBase=0 and isnull(z.PTope,0)>0 and z.PTope<a.UPrice then z.PTope
			when f.ApplyPTope=1 and @PBase=1 and isnull(z.PBase,0)>0 and z.PBase<a.UPrice then z.PBase
			else a.UPrice end,
		Disc1=case 
			when v.ProductID is not null then v.Disc1
			when w.ProductID is not null then w.Disc1
			when x.ProductID is not null then x.Disc1
			when y.ProductID is not null then y.Disc1
			when z.ProductID is not null then z.Disc1
			else case when a.HTypeID>1 then d.Discount3 else d.Discount1 end
			end,
		Disc2=case 
			when v.ProductID is not null then v.Disc2
			when w.ProductID is not null then w.Disc2
			when x.ProductID is not null then x.Disc2
			when y.ProductID is not null then y.Disc2
			when z.ProductID is not null then z.Disc2
			else case when a.HTypeID>1 then d.Discount4 else d.Discount2 end
			end,
		DecPrice=isnull(c.DecPrice,2),
		PriceCost=case
			when t.ProductID is not null then t.UnitPCost
			when u.ProductID is not null then u.UnitPCost
			when v.ProductID is not null then v.UnitPCost
			when w.ProductID is not null and w.FixPrice=1 then w.UnitPCost
			else a.BaseCost end+round(
			case
			when t.ProductID is not null then t.UnitPCost
			when u.ProductID is not null then u.UnitPCost
			when v.ProductID is not null then v.UnitPCost
			when w.ProductID is not null and w.FixPrice=1 then w.UnitPCost
			else a.BaseCost end*case when @PerUtiSug>0 then @PerUtiSug else e.PerUtiSug end/100,isnull(c.DecPrice,2))
		From [pro].[Products] a
		Left Outer Join [sal].[FacTypesEnt] b On 
			b.EntityID=@EntityID and b.FacTypeID=@FacTypeID
				and b.FacItemID=@FacItemID
		Left Outer Join [sal].[FacTypes] c On b.FacTypeID=c.FacTypeID
		Left Outer Join [sal].[FacCommercials] d On b.FacComID=d.FacComID
		Left Outer Join [sal].[PricesList] e On d.PListID=e.PListID
		Left Outer Join [sal].[PriceListTypes] f On e.PListTypeID=f.PListTypeID
		--ordenes de compras de licitaciones o presupuestos
		Left Outer Join [pur].[vOrdersDocPrices] t On @DocTyp=t.DesTyp
			and @DocID=t.DesID and a.ProductID=t.ProductID
		--cotizaciones de licitaciones o presupuestos
		Left Outer Join [pur].[vQuoteRequestsDocPrices] u On @DocTyp=u.DesTyp
			and @DocID=u.DesID and a.ProductID=u.ProductID
		--licitaciones
		Left Outer Join [sal].[TendersDetail] v On @DesTyp='LI'
			and a.ProductID=v.ProductID	and v.DocID=@DesID 
		--presupuestos
		Left Outer Join [sal].[BudGetsDetail] w On @DesTyp='PR'
			and a.ProductID=w.ProductID	and w.DocID=@DesID 
		--precios especiales por cliente
		Left Outer Join [sal].[PricesCustProducts] x On a.ProductID=x.ProductID
			and x.InvTypeID=c.InvTypeID and x.CustomerID=@EntityID
		--precios especiales por tipo de venta
		Left Outer Join [sal].[PricesCustProducts] y On a.ProductID=y.ProductID
			and y.InvTypeID=c.InvTypeID and y.CustomerID=0
		--listas de precios
		Left Outer Join [sal].[vPricesListProducts] z On a.ProductID=z.ProductID
			and z.PListID=d.PListID
	) a
)
GO

Create Or Alter Procedure [sal].[uspGetProductsInf]
(
	@DocTyp char(2),@DocID int,
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp varchar(2),@DesID int,
	@PBase bit,@PerUtiSug smallmoney,
	@StockID int,@LaboratoryID int,@DrugID int,
	@SearchText varchar(100),@UserLog varchar(20)
)
As
--exec [sal].[uspGetProductsInf] '',0,111,1,1,'',0,0,0,1,0,0,'671','mc'
--exec [sal].[uspGetProductsInf] '',0,111,1,1,'',0,0,0,1,0,0,'7795338001227','mc'
--exec [sal].[uspGetProductsInf] '',0,111,1,1,'',0,0,0,1,0,0,'07795327060044','mc'
--exec [sal].[uspGetProductsInf] '',0,111,1,1,'',0,0,0,1,49,0,'L','mc'
--exec [sal].[uspGetProductsInf] '',0,111,1,1,'',0,0,0,1,0,0,'644068','mc'
--exec [sal].[uspGetProductsInf] '',0,111,1,1,'',0,0,0,1,0,4604,'','mc'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select a.*,
				y.UnitPCostDate,y.CostType,y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
				QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
				QtyDisp=isnull(z.QtyDisp,0)
				From [pro].[vProductsInf] a
				Left Outer Join [sal].[ufnGetProductPrice](@DocTyp,@DocID,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase,@PerUtiSug) y On a.ProductID=y.ProductID
				Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
					and z.StockID=@StockID
				Where (@SearchText='' OR Substring(a.ProductName,1,len(@SearchText))=@SearchText)
					and a.Enabled=1
					and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
					and (@DrugID=0 Or @DrugID=a.DrugID)
		Else
			Begin
				If Len(@SearchText)<6
					Select a.*,
						y.UnitPCostDate,y.CostType,y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
						QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
						QtyDisp=isnull(z.QtyDisp,0)
						From [pro].[vProductsInf] a
						Left Outer Join [sal].[ufnGetProductPrice](@DocTyp,@DocID,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase,@PerUtiSug) y On a.ProductID=y.ProductID
						Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
							and z.StockID=@StockID
						Where Convert(int,@SearchText)=a.ProductID
							and a.Enabled=1
							and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
				Else
					Select a.*,
						y.UnitPCostDate,y.CostType,y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
						QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
						QtyDisp=isnull(z.QtyDisp,0)
						From [pro].[vProductsInf] a
						Left Outer Join [sal].[ufnGetProductPrice](@DocTyp,@DocID,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase,@PerUtiSug) y On a.ProductID=y.ProductID
						Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
							and z.StockID=@StockID
						Where ((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
							or (Len(@SearchText)=13 and a.BarCode=@SearchText)
							or (Len(@SearchText)=14 and a.Gtin=@SearchText))
							and a.Enabled=1
							and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [sal].[uspGetProductsAlt] 
(
	@DocTyp char(2),@DocID int,
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,
	@PBase bit,@PerUtiSug smallmoney,
	@ProductID int,@StockID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetProductsAlt] '',0,111,1,1,'',0,0,0,3195,1,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.*,
			y.UnitPCostDate,y.CostType,y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From [pro].[vProductsInf] a
			Left Outer Join [sal].[ufnGetProductPrice](@DocTyp,@DocID,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase,@PerUtiSug) y On a.ProductID=y.ProductID
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=@StockID
			Where a.ProductID in (Select y.ProductID From [pro].[Products] x
				Left Outer Join [pro].[Products] y On x.DrugID=y.DrugID
					and x.Power=y.Power and x.MUnitID=y.MUnitID
				Where x.ProductID=@ProductID and y.ProductID<>@ProductID
					and y.Active=1)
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

Create Or Alter Procedure [sal].[uspGetProductsDrg]
(
	@DocTyp char(2),@DocID int,
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,
	@PBase bit,@PerUtiSug smallmoney,
	@StockID int,
	@DrugID int,@Power varchar(20),
	@MunitID int,@DosageID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.*,
			y.UnitPCostDate,y.CostType,y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From [pro].[vProductsInf] a
			Left Outer Join [sal].[ufnGetProductPrice](@DocTyp,@DocID,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase,@PerUtiSug) y On a.ProductID=y.ProductID
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=@StockID
		Where a.DrugID=@DrugID 
			and (a.DosageID=@DosageID or @DosageID=0)
			and (a.MUnitID=@MUnitID or @MUnitID=0)
			and (rtrim(a.Power)=rtrim(@Power) or @Power='')
			and a.Enabled=1 
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [sal].[uspGetProductsPdr]
(
	@DocTyp char(2),@DocID int,
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,
	@PBase bit,@PerUtiSug smallmoney,
	@StockID int,@LaboratoryID int,@PDrugID int,
	@UserLog varchar(20)
)
As
--Exec [sal].[uspGetProductsPdr] 111,1,1,'',0,0,0,1,0,12543,'MC'
Begin
	Begin Try
		Select a.*,
			y.UnitPCostDate,y.CostType,y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From [pro].[vProductsInf] a
			Left Outer Join [sal].[ufnGetProductPrice](@DocTyp,@DocID,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase,@PerUtiSug) y On a.ProductID=y.ProductID
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=@StockID
		Where a.PDrugID=@PDrugID 
			and a.Enabled=1 
			and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [sal].[uspGetProductsPro]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocTyp char(2),@DocID int,
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp varchar(2),@DesID int,
	@PBase bit,@PerUtiSug smallmoney,
	@StockID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @iDoc int,@XmlDoc varchar(max)	
		Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Select a.*,
			y.UnitPCostDate,y.CostType,y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From OpenXml (@iDoc,@XmlPath,2) 
			With (ProductID int) a
			Left Outer Join [sal].[ufnGetProductPrice](@DocTyp,@DocID,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase,@PerUtiSug) y On a.ProductID=y.ProductID
			Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
				and z.StockID=@StockID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter View [sal].[vProductsStt]
As
	Select ProductID=isnull(z.ProductID,a.ProductID),Units=isnull(d.Units,1),
		ProductName=isnull(d.Name,''),Detail=isnull(d.Detail,''),
		b.DocDate,b.Doc,b.DocLet,b.DocPto,b.DocNum,b.InvTypeID,
		EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
		a.UnitPrice,a.Disc1,a.Disc2,UnitPCost=a.AverageCost,
		a.AverageCost,a.DecPrice,UnitsInv=a.Units,
		a.ProdDesc,ProdCliID=a.ProductID,
		Quantity=sum(a.Quantity)
		From [sal].[InvDesProds] a
		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [pro].[ProductsErpHos] z On a.ProductID=z.ProdCliID
		Left Outer Join [pro].[Products] d On isnull(z.ProductID,a.ProductID)=d.ProductID
		Group By a.ProductID,d.Units,d.Name,d.Detail,
			b.DocDate,b.Doc,b.DocLet,b.DocPto,b.DocNum,b.InvTypeID,
			b.CustomerID,c.Name,a.UnitPrice,a.Disc1,a.Disc2,
			a.AverageCost,a.DecPrice,a.Units,d.Units,a.ProdDesc,
			z.ProductID,z.ProdCliID
GO


Create Or Alter Procedure [sal].[uspGetProductsStt] 
(
	@ProductID int,@CustSttID int,@Registros int,
	@EntityID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetProductsStt] 90359,0,20,11,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select Top (@Registros) *
			From [sal].[vProductsStt]
			Where ProductID=@ProductID 
				and Doc='FC' and InvTypeID=(Select InvTypeID
				From [sal].[vCustomersBase] Where CustomerID=@EntityID)
				and (@CustSttID=0 or @CustSttID=EntityID)
			Order By DocDate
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




