IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetProductPricePur]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetProductPricePur]
GO

Create Function [pur].[ufnGetProductPricePur]
(
	@PriceLis money,
	@Disc1 money,@Disc2 money,@Disc3 money,@Disc4 money,
	@QtyIng int,@QtyPay int,@PriceFix money
)
Returns Money
As
Begin
	Declare @RetVal money
	If isnull(@PriceFix,0)=0
		Begin
			Set @RetVal=@PriceLis-ROUND(@PriceLis*isnull(@Disc1,0)/100,2)
			Set @RetVal=@RetVal-ROUND(@RetVal*isnull(@Disc2,0)/100,2)
			Set @RetVal=@RetVal-ROUND(@RetVal*isnull(@Disc3,0)/100,2)
			Set @RetVal=@RetVal-ROUND(@RetVal*isnull(@Disc4,0)/100,2)
			If isnull(@QtyIng,0)>isnull(@QtyPay,0) and isnull(@QtyPay,0)>0
				Set @RetVal=ROUND(@RetVal*@QtyIng/@QtyPay,2)
		End
	Else
		Set @RetVal=@PriceFix
	Return @RetVal 
End
GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetProductPriceUni]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetProductPriceUni]
GO

Create Function [pur].[ufnGetProductPriceUni]
(
	@Units int,@PriceLis money,
	@Disc1 money,@Disc2 money,@Disc3 money,@Disc4 money,
	@QtyIng int,@QtyPay int,@PriceFix money
)
Returns Money
As
Begin
	Declare @RetVal money
	Set @Units=case when ISNULL(@Units,0)=0 Then 1 else @Units end
	If isnull(@PriceFix,0)=0
		Begin
			Set @RetVal=@PriceLis-ROUND(@PriceLis*isnull(@Disc1,0)/100,2)
			Set @RetVal=@RetVal-ROUND(@RetVal*isnull(@Disc2,0)/100,2)
			Set @RetVal=@RetVal-ROUND(@RetVal*isnull(@Disc3,0)/100,2)
			Set @RetVal=@RetVal-ROUND(@RetVal*isnull(@Disc4,0)/100,2)
			If isnull(@QtyIng,0)>isnull(@QtyPay,0) and isnull(@QtyPay,0)>0
				Set @RetVal=ROUND(@RetVal*@QtyIng/@QtyPay,2)
			Set @RetVal=ROUND(@RetVal/@Units,3)
		End
	Else
		Set @RetVal=ROUND(@PriceFix/@Units,3)
	Return @RetVal 
End
GO

IF EXISTS(SELECT 1 from sys.views where name='vProductCost' and type='v')
	DROP VIEW [pur].[vProductCost]
GO

Create View [pur].[vProductCost]
As
Select c.CostID,CostName=c.Name,a.ProductID,a.Units,PriceLis=case when isnull(b.PriceLis,0)=0 then a.PPrice else b.PriceLis end,
	Disc1=ISNULL(b.Disc1,0),Disc2=ISNULL(b.Disc2,0),Disc3=ISNULL(b.Disc3,0),Disc4=ISNULL(b.Disc4,0),
	QtyIng=ISNULL(b.QtyIng,0),QtyPay=ISNULL(b.QtyPay,0),PriceFix=ISNULL(b.PriceFix,0),
	PricePur=[pur].[ufnGetProductPricePur](case when isnull(b.PriceLis,0)=0 then a.PPrice else b.PriceLis end,
		b.Disc1,b.Disc2,b.Disc3,b.Disc4,b.QtyIng,b.QtyPay,b.PriceFix),
	PriceUni=[pur].[ufnGetProductPriceUni](a.Units,case when isnull(b.PriceLis,0)=0 then a.PPrice else b.PriceLis end,
		b.Disc1,b.Disc2,b.Disc3,b.Disc4,b.QtyIng,b.QtyPay,b.PriceFix)
	From [pro].[Products] a
	Left Outer Join [pur].[ProductCost] b On a.ProductID=b.ProductID and b.CostID=1
	Left Outer Join [pur].[Costs] c On c.CostID=1
Union
Select a.CostID,CostName=c.Name,a.ProductID,b.Units,PriceLis=case when isnull(a.PriceLis,0)=0 then b.PPrice else a.PriceLis end,
	a.Disc1,a.Disc2,a.Disc3,a.Disc4,a.QtyIng,a.QtyPay,a.PriceFix,
	PricePur=[pur].[ufnGetProductPricePur](case when isnull(a.PriceLis,0)=0 then b.PPrice else a.PriceLis end,
		a.Disc1,a.Disc2,a.Disc3,a.Disc4,a.QtyIng,a.QtyPay,a.PriceFix),
	PriceUni=[pur].[ufnGetProductPriceUni](b.Units,case when isnull(a.PriceLis,0)=0 then b.PPrice else a.PriceLis end,
		a.Disc1,a.Disc2,a.Disc3,a.Disc4,a.QtyIng,a.QtyPay,a.PriceFix)
	From [pur].[ProductCost] a
	Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
	Left Outer Join [pur].[Costs] c On a.CostID=c.CostID
	Where a.CostID>1
GO
