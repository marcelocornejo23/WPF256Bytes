Create Or Alter Function [pur].[ufnGetAlfaBetaPrice] 
(
	@ProductID int,@DocDate char(8)
)
Returns Money
AS
Begin
	Declare @RetVal Money
	Select Top 1 @RetVal=case 
		when b.PPrice is not null then b.PPrice else a.UPrice end
	From [pro].[Products] a
	Left Outer Join [alf].[UpdPrices] b On a.AlfaBetaID=b.AlfaBetaID
		and a.AlfaBetaID>0 and a.UpdUPrice=1
		and b.PPriceDate<@DocDate
	Where a.ProductID=@ProductID
	Order By b.PPriceDate Desc
	If @RetVal is null Set @RetVal=0
	Return (@RetVal)
End
GO

--Declare @RetVal Money
--Set @RetVal=[pur].[ufnGetAlfaBetaPrice](80001,'20241231')
--Select @RetVal
--Set @RetVal=[pur].[ufnGetAlfaBetaPrice](52463,'20241231')
--Select @RetVal
--GO


Create Or Alter Function [pur].[ufnGetProductPrice] 
(
	@DocDate char(8),
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp varchar(2),@DesID int
)
Returns Table
As
Return
(
	Select a.ProductID,
		PriceType=case 
			when v.ProductID is not null then 'O'
			when w.ProductID is not null then 'C'
			else 'P' end,
		UnitPCost=a.LastCost,
		UnitPrice=case 
			when v.ProductID is not null then v.UnitPrice
			when w.ProductID is not null then w.UnitPrice
			else [pur].[ufnGetAlfaBetaPrice](a.ProductID,@DocDate) end,
			--else a.UPrice end,
		Disc1=case 
			when v.ProductID is not null then v.Disc1
			when w.ProductID is not null then w.Disc1
			else a.PDisc1
			--else case when a.HTypeID>1 then t.Discount3 else t.Discount1 end
			end,
		Disc2=case 
			when v.ProductID is not null then v.Disc2
			when w.ProductID is not null then w.Disc2
			else a.PDisc2
			--else case when a.HTypeID>1 then t.Discount4 else t.Discount2 end
			end,
		DecPrice=isnull(s.DecPrice,2)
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
)
GO

Create Or Alter Procedure [pur].[uspGetProductsInf]
(
	@DocDate char(8),
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp varchar(2),@DesID int,
	@StockID int,@LaboratoryID int,@DrugID int,
	@SearchText varchar(100),@UserLog varchar(20)
)
As
--exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,0,0,'52463','mc'
--exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,0,0,'7795338001227','mc'
--exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,0,0,'07795327060044','mc'
--exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,49,0,'L','mc'
--exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,0,0,'644068','mc'
--exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,0,4604,'','mc'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select a.*,
				y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
				QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
				QtyDisp=isnull(z.QtyDisp,0)
				From [pro].[vProductsInf] a
				Left Outer Join [pur].[ufnGetProductPrice](@DocDate,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID) y On a.ProductID=y.ProductID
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
						Left Outer Join [pur].[ufnGetProductPrice](@DocDate,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID) y On a.ProductID=y.ProductID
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
						Left Outer Join [pur].[ufnGetProductPrice](@DocDate,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID) y On a.ProductID=y.ProductID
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


--Create Or Alter Function [pur].[ufnGetProductPrice] 
--(
--	@DocDate char(8),
--	@EntityID int,@FacTypeID int,@FacItemID int,
--	@DesTyp varchar(2),@DesID int
--)
--Returns Table
--As
--Return
--(
--	Select a.ProductID,
--		PriceType=case 
--			when v.ProductID is not null then 'O'
--			when w.ProductID is not null then 'C'
--			else 'P' end,
--		UnitPCost=a.LastCost,
--		UnitPrice=case 
--			when v.ProductID is not null then v.UnitPrice
--			when w.ProductID is not null then w.UnitPrice
--			else a.UPrice end,
--		Disc1=case 
--			when v.ProductID is not null then v.Disc1
--			when w.ProductID is not null then w.Disc1
--			else case when a.HTypeID>1 then t.Discount3 else t.Discount1 end
--			end,
--		Disc2=case 
--			when v.ProductID is not null then v.Disc2
--			when w.ProductID is not null then w.Disc2
--			else case when a.HTypeID>1 then t.Discount4 else t.Discount2 end
--			end,
--		DecPrice=isnull(s.DecPrice,2)
--		From [pro].[Products] a
--		Left Outer Join [pur].[FacTypesEnt] r On 
--			r.EntityID=@EntityID and r.FacTypeID=@FacTypeID
--				and r.FacItemID=@FacItemID
--		Left Outer Join [pur].[FacTypes] s On r.FacTypeID=s.FacTypeID
--		Left Outer Join [pur].[FacCommercials] t On r.FacComID=t.FacComID
--		Left Outer Join [pur].[QuoteRequestsDetail] v On @DesTyp='OC'
--			and a.ProductID=v.ProductID	and v.DocID=@DesID 
--		Left Outer Join [pur].[OrdersDetail] w On @DesTyp='PC'
--			and a.ProductID=w.ProductID	and w.DocID=@DesID
--)
--GO

--Create Or Alter Procedure [pur].[uspGetProductsInf]
--(
--	@DocDate char(8),
--	@EntityID int,@FacTypeID int,@FacItemID int,
--	@DesTyp varchar(2),@DesID int,
--	@StockID int,@LaboratoryID int,@DrugID int,
--	@SearchText varchar(100),@UserLog varchar(20)
--)
--As
----exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,0,0,'52463','mc'
----exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,0,0,'7795338001227','mc'
----exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,0,0,'07795327060044','mc'
----exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,49,0,'L','mc'
----exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,0,0,'644068','mc'
----exec [pur].[uspGetProductsInf] '20241231',232,1,1,'',0,1,0,4604,'','mc'
--Begin
--	Begin Try
--		If IsNumeric(@SearchText)=0
--			Select a.*,
--				y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
--				QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
--				QtyDisp=isnull(z.QtyDisp,0)
--				From [pro].[vProductsInf] a
--				Left Outer Join [pur].[ufnGetProductPrice](@DocDate,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID) y On a.ProductID=y.ProductID
--				Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
--					and z.StockID=@StockID
--				Where (@SearchText='' OR Substring(a.ProductName,1,len(@SearchText))=@SearchText)
--					and a.Enabled=1
--					and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
--					and (@DrugID=0 Or @DrugID=a.DrugID)
--		Else
--			Begin
--				If Len(@SearchText)<6
--					Select a.*,
--						y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
--						QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
--						QtyDisp=isnull(z.QtyDisp,0)
--						From [pro].[vProductsInf] a
--						Left Outer Join [pur].[ufnGetProductPrice](@DocDate,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID) y On a.ProductID=y.ProductID
--						Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
--							and z.StockID=@StockID
--						Where Convert(int,@SearchText)=a.ProductID
--							and a.Enabled=1
--							and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
--				Else
--					Select a.*,
--						y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
--						QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
--						QtyDisp=isnull(z.QtyDisp,0)
--						From [pro].[vProductsInf] a
--						Left Outer Join [pur].[ufnGetProductPrice](@DocDate,@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID) y On a.ProductID=y.ProductID
--						Left Outer Join [sto].[ProductStock] z On a.ProductID=z.ProductID
--							and z.StockID=@StockID
--						Where ((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
--							or (Len(@SearchText)=13 and a.BarCode=@SearchText)
--							or (Len(@SearchText)=14 and a.Gtin=@SearchText))
--							and a.Enabled=1
--							and (@LaboratoryID=0 Or @LaboratoryID=a.LaboratoryID)
--			End
--	End Try
--	Begin Catch
--		Declare @ErrorID int,@RaisError bit=1
--		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
--	End Catch
--End
--GO

Create Or Alter Procedure [pur].[uspGetProductsAlt] 
(
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,
	@ProductID int,@StockID int,
	@UserLog varchar(20)
)
As
--Exec [pur].[uspGetProductsAlt] 111,1,1,'',0,3195,1,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.*,
			y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From [pro].[vProductsInf] a
			Left Outer Join [pur].[ufnGetProductPrice](@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID) y On a.ProductID=y.ProductID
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

Create Or Alter Procedure [pur].[uspGetProductsDrg]
(
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,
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
			Left Outer Join [pur].[ufnGetProductPrice](@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID) y On a.ProductID=y.ProductID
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

Create Or Alter Procedure [pur].[uspGetProductsPdr]
(
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp char(2),@DesID int,
	@StockID int,@LaboratoryID int,@PDrugID int,
	@UserLog varchar(20)
)
As
--Exec [pur].[uspGetProductsPdr] 111,1,1,'',0,1,0,12543,'MC'
Begin
	Begin Try
		Select a.*,
			y.PriceType,y.UnitPrice,y.Disc1,y.Disc2,y.UnitPCost,y.DecPrice,
			QtySRes=isnull(z.QtySRes,0),QtySSeg=isnull(z.QtySSeg,0),
			QtyDisp=isnull(z.QtyDisp,0)
			From [pro].[vProductsInf] a
			Left Outer Join [pur].[ufnGetProductPrice](@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID) y On a.ProductID=y.ProductID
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

Create Or Alter Procedure [pur].[uspGetProductsPro]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@FacTypeID int,@FacItemID int,
	@DesTyp varchar(2),@DesID int,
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
			From OpenXml (@iDoc,@XmlPath,2) With (ProductID int) a
			Left Outer Join [pur].[ufnGetProductPrice](@EntityID,@FacTypeID,@FacItemID,@DesTyp,@DesID) y On a.ProductID=y.ProductID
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
