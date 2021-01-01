Create Or Alter Procedure [pur].[uspGetProductPrice] 
(
	@ProductID int,
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp varchar(2),@DesID int,
	@UserLog varchar(20)
)
As
--Exec [pur].[uspGetProductPrice] 17800,111,1,1,'',0,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProductID,
			PriceType=case 
				when @DesTyp='OC' then case when v.ProductID is null then 'Z' else 'C' end
				when @DesTyp='PC' then case when v.ProductID is null then 'Z' else 'O' end
				else 'P' end,
			UnitPCost=a.LastCost,
			UnitPrice=case 
				when @DesTyp='OC' then isnull(v.UnitPrice,0)
				when @DesTyp='PC' then isnull(w.UnitPrice,0)
				else a.UPrice end,
			Disc1=case 
				when @DesTyp='OC' then isnull(v.Disc1,0)
				when @DesTyp='PC' then isnull(w.Disc1,0)
				else t.Discount1 end,
			Disc2=case 
				when @DesTyp='OC' then isnull(v.Disc2,0)
				when @DesTyp='PC' then isnull(w.Disc2,0)
				else t.Discount2 end
			From [pro].[Products] a
			Left Outer Join [pur].[FacTypesEnt] r On 
				r.EntityID=@EntityID and r.FacTypeID=@FacTypeID
					and r.FacItemID=@FacItemID
			Left Outer Join [pur].[FacTypes] s On r.FacTypeID=s.FacTypeID
			Left Outer Join [pur].[FacCommercials] t On r.FacComID=t.FacComID
			Left Outer Join [pur].[QuoteRequestsDetail] v On @DesTyp='OC'
				and a.ProductID=v.ProductID	and v.DocID=@DesID 
			Left Outer Join [pur].[OrdersDetail] w On @DesTyp='PC'
				and a.ProductID=w.ProductID	and w.DocID=@DesID
			Where a.ProductID=@ProductID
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

Create Or Alter Procedure [pur].[uspGetProductsAlt] 
(
	@ProductID int,
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,
	@StockID int,@UserLog varchar(20)
)
As
--Exec [pur].[uspGetProductpurt] 3195,111,1,1,'',0,1,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.*,
			QtySRes=isnull(q.QtySRes,0),QtySSeg=isnull(q.QtySSeg,0),
			QtyDisp=isnull(q.QtyDisp,0),
			PriceType=case 
				when @DesTyp='OC' then case when v.ProductID is null then 'Z' else 'C' end
				when @DesTyp='PC' then case when v.ProductID is null then 'Z' else 'O' end
				else 'P' end,
			UnitPCost=a.LastCost,
			UnitPrice=case 
				when @DesTyp='OC' then isnull(v.UnitPrice,0)
				when @DesTyp='PC' then isnull(w.UnitPrice,0)
				else a.UPrice end,
			Disc1=case 
				when @DesTyp='OC' then isnull(v.Disc1,0)
				when @DesTyp='PC' then isnull(w.Disc1,0)
				else t.Discount1 end,
			Disc2=case 
				when @DesTyp='OC' then isnull(v.Disc2,0)
				when @DesTyp='PC' then isnull(w.Disc2,0)
				else t.Discount2 end
			From [pro].[vProductsInf] a
			Left Outer Join [pur].[FacTypesEnt] r On 
				r.EntityID=@EntityID and r.FacTypeID=@FacTypeID
					and r.FacItemID=@FacItemID
			Left Outer Join [pur].[FacTypes] s On r.FacTypeID=s.FacTypeID
			Left Outer Join [pur].[FacCommercials] t On r.FacComID=t.FacComID
			Left Outer Join [pur].[QuoteRequestsDetail] v On @DesTyp='OC'
				and a.ProductID=v.ProductID	and v.DocID=@DesID 
			Left Outer Join [pur].[OrdersDetail] w On @DesTyp='PC'
				and a.ProductID=w.ProductID	and w.DocID=@DesID 
			Left Outer Join [sto].[ProductStock] q On a.ProductID=q.ProductID
				and q.StockID=@StockID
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

Create Or Alter Procedure [pur].[uspGetProductsStt] 
(
	@ProductID int,@SuppSttID int,@Registros int,
	@EntityID int,@UserLog varchar(20)
)
As
--Exec [pur].[uspGetProductsStt] 36834,0,20,11,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select Top (@Registros) a.ProductID,Units=isnull(d.Units,1),
			ProductName=isnull(d.Name,''),Detail=isnull(d.Detail,''),
			b.DocDate,b.Doc,b.DocLet,b.DocPto,b.DocNum,
			EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
			a.UnitPrice,a.Disc1,a.Disc2,UnitPCost=0,
			AverageCost=0,a.DecPrice,
			Quantity=sum(a.Quantity)
			From [pur].[InvoicesDetail] a
			Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
			Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
			Left Outer Join [pro].[Products] d On a.ProductID=d.ProductID
			Where a.ProductID=@ProductID
				and b.Doc='FC' and b.InvTypeID=(Select InvTypeID
				From [pur].[vSuppliersBase] Where SupplierID=@EntityID)
				and (@SuppSttID=0 or @SuppSttID=b.SupplierID)
			Group By a.ProductID,d.Units,d.Name,d.Detail,
				b.DocDate,b.Doc,b.DocLet,b.DocPto,b.DocNum,
				b.SupplierID,c.Name,a.UnitPrice,a.Disc1,a.Disc2,
				a.DecPrice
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

