Create or Alter View [pur].[vQuoteRequestsDocPrices]
As
	Select a.DocID,a.DesTyp,a.DesID,b.ProductID,b.Item,b.ExpDate,b.UnitPrice,b.Disc1,b.Disc2,b.DecPrice,b.PriceUnit,b.Note
	From [pur].[QuoteRequests] a
	Left Outer Join [pur].[QuoteRequestsDetail] b On a.DocID=b.DocID
	Where a.DesTyp<>''
GO

Create or Alter View [pur].[vOrdersDocPrices]
As
	Select a.DocID,a.DesTyp,a.DesID,b.ProductID,b.Item,b.ExpDate,b.UnitPrice,b.Disc1,b.Disc2,b.DecPrice,b.PriceUnit,b.Note
	From [pur].[Orders] a
	Left Outer Join [pur].[OrdersDetail] b On a.DocID=b.DocID
	Where a.DesTyp<>''
GO


Create Or Alter Function [sal].[ufnGetProductPrice] 
(
	@DocTyp char(2),
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp varchar(2),@DesID int,@PBase bit
)
Returns Table
As
Return
(
	Select a.ProductID,
		PriceType=case 
			when @DesTyp='LI' then case when v.ProductID is null then 'Z' else 'L' end
			when @DesTyp='PR' then case when w.ProductID is null then 'Z' else 'P' end
			when x.ProductID is not null then 'E'
			when y.ProductID is not null then 'G'
			when z.ProductID is not null then 'X'
			else 'C' end,
		UnitPCost=case
			when @DesTyp='LI' then isnull(v.UnitPCost,0)
			when @DesTyp='PR' and isnull(w.FixPrice,0)=1 then isnull(w.UnitPCost,0)				
			else a.LastCost end,
		UnitPrice=case 
			when @DesTyp='LI' then isnull(v.UnitPrice,0)
			when @DesTyp='PR' and isnull(w.FixPrice,0)=1 then isnull(w.UnitPrice,0)
			when l.ApplyPTope=1 and @PBase=0 and isnull(z.PTope,0)>0 and z.PTope<a.UPrice then z.PTope
			when l.ApplyPTope=1 and @PBase=1 and isnull(z.PBase,0)>0 and z.PBase<a.UPrice then z.PBase
			else a.UPrice end,
		Disc1=case 
			when @DesTyp='LI' then isnull(v.Disc1,0)
			when @DesTyp='PR' then isnull(w.Disc1,0)
			when x.ProductID is not null then x.Disc1
			when y.ProductID is not null then y.Disc1
			when z.ProductID is not null then z.Disc1
			else case when a.Discount1>0 then a.Discount1 
				when a.HTypeID>1 then t.Discount3 else t.Discount1 end
			end,
		Disc2=case 
			when @DesTyp='LI' then isnull(v.Disc2,0)
			when @DesTyp='PR' then isnull(w.Disc2,0)
			when x.ProductID is not null then x.Disc2
			when y.ProductID is not null then y.Disc2
			when z.ProductID is not null then z.Disc2
			else case when a.Discount2>0 then a.Discount2
				when a.HTypeID>1 then t.Discount4 else t.Discount2 end
			end,
		DecPrice=isnull(s.DecPrice,2)
		From [pro].[Products] a
		Left Outer Join [sal].[FacTypesEnt] r On 
			r.EntityID=@EntityID and r.FacTypeID=@FacTypeID
				and r.FacItemID=@FacItemID
		Left Outer Join [sal].[FacTypes] s On r.FacTypeID=s.FacTypeID
		Left Outer Join [sal].[FacCommercials] t On r.FacComID=t.FacComID
		Left Outer Join [sal].[PricesList] u On t.PListID=u.PListID
		Left Outer Join [sal].[PriceListTypes] l On u.PListTypeID=l.PListTypeID
		Left Outer Join [sal].[TendersDetail] v On @DesTyp='LI'
			and a.ProductID=v.ProductID	and v.DocID=@DesID 
		Left Outer Join [sal].[BudGetsDetail] w On @DesTyp='PR'
			and a.ProductID=w.ProductID	and w.DocID=@DesID 
		Left Outer Join [sal].[PricesCustProducts] x On a.ProductID=x.ProductID
			and x.InvTypeID=s.InvTypeID and x.CustomerID=@EntityID
		Left Outer Join [sal].[PricesCustProducts] y On a.ProductID=y.ProductID
			and y.InvTypeID=s.InvTypeID and y.CustomerID=0
		Left Outer Join [sal].[PricesListProducts] z On a.ProductID=z.ProductID
			and z.PListID=t.PListID
)
GO

Create Or Alter Procedure [sal].[uspGetProductsInf]
(
	@DocTyp char(2),
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp varchar(2),@DesID int,@PBase bit,
	@StockID int,@LaboratoryID int,@DrugID int,
	@SearchText varchar(100),@UserLog varchar(20)
)
As
--exec [sal].[uspGetProductsInf] '',111,1,1,'',0,0,1,0,0,'671','mc'
--exec [sal].[uspGetProductsInf] '',111,1,1,'',0,0,1,0,0,'7795338001227','mc'
--exec [sal].[uspGetProductsInf] '',111,1,1,'',0,0,1,0,0,'07795327060044','mc'
--exec [sal].[uspGetProductsInf] '',111,1,1,'',0,0,1,49,0,'L','mc'
--exec [sal].[uspGetProductsInf] '',111,1,1,'',0,0,1,0,0,'644068','mc'
--exec [sal].[uspGetProductsInf] '',111,1,1,'',0,0,1,0,4604,'','mc'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select a.*,
				y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
				QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
				QtyDisp=isnull(z.QtyDisp,0)
				From [pro].[vProductsInf] a
				Left Outer Join [sal].[ufnGetProductPrice](@DocTyp,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase) y On a.ProductID=y.ProductID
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
						y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
						QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
						QtyDisp=isnull(z.QtyDisp,0)
						From [pro].[vProductsInf] a
						Left Outer Join [sal].[ufnGetProductPrice](@DocTyp,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase) y On a.ProductID=y.ProductID
						Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
							and z.StockID=@StockID
						Where Convert(int,@SearchText)=a.ProductID
							and a.Enabled=1
							and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
				Else
					Select a.*,
						y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
						QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
						QtyDisp=isnull(z.QtyDisp,0)
						From [pro].[vProductsInf] a
						Left Outer Join [sal].[ufnGetProductPrice](@DocTyp,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase) y On a.ProductID=y.ProductID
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
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,@PBase bit,
	@ProductID int,@StockID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetProductsAlt] 111,1,1,'',0,0,3195,1,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.*,
			y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From [pro].[vProductsInf] a
			Left Outer Join [sal].[ufnGetProductPrice](@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase) y On a.ProductID=y.ProductID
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
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,@PBase bit,
	@StockID int,
	@DrugID int,@Power varchar(20),
	@MunitID int,@DosageID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.*,
			y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From [pro].[vProductsInf] a
			Left Outer Join [sal].[ufnGetProductPrice](@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase) y On a.ProductID=y.ProductID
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
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,@PBase bit,
	@StockID int,@LaboratoryID int,@PDrugID int,
	@UserLog varchar(20)
)
As
--Exec [sal].[uspGetProductsPdr] 111,1,1,'',0,0,1,0,12543,'MC'
Begin
	Begin Try
		Select a.*,
			y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From [pro].[vProductsInf] a
			Left Outer Join [sal].[ufnGetProductPrice](@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase) y On a.ProductID=y.ProductID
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

Create Or Alter Procedure [sal].[uspGetProductsStt] 
(
	@ProductID int,@CustSttID int,@Registros int,
	@EntityID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetProductsStt] 36834,0,20,11,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select Top (@Registros) a.ProductID,Units=isnull(d.Units,1),
			ProductName=isnull(d.Name,''),Detail=isnull(d.Detail,''),
			b.DocDate,b.Doc,b.DocLet,b.DocPto,b.DocNum,
			EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
			a.UnitPrice,a.Disc1,a.Disc2,UnitPCost=a.AverageCost,
			a.AverageCost,a.DecPrice,
			Quantity=sum(a.Quantity)
			From [sal].[InvDesProds] a
			Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
			Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
			Left Outer Join [pro].[Products] d On a.ProductID=d.ProductID
			Where a.ProductID=@ProductID
				and b.Doc='FC' and b.InvTypeID=(Select InvTypeID
				From [sal].[vCustomersBase] Where CustomerID=@EntityID)
				and (@CustSttID=0 or @CustSttID=b.CustomerID)
			Group By a.ProductID,d.Units,d.Name,d.Detail,
				b.DocDate,b.Doc,b.DocLet,b.DocPto,b.DocNum,
				b.CustomerID,c.Name,a.UnitPrice,a.Disc1,a.Disc2,
				a.AverageCost,a.DecPrice
			Order By b.DocDate Desc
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

Create Or Alter Procedure [sal].[uspGetProductsPro]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp varchar(2),@DesID int,@PBase bit,
	@StockID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @iDoc int,@XmlDoc varchar(max)	
		Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Select a.*,
			y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From OpenXml (@iDoc,@XmlPath,2) 
			With (ProductID int) a
			Left Outer Join [sal].[ufnGetProductPrice](@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID,@PBase) y On a.ProductID=y.ProductID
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

