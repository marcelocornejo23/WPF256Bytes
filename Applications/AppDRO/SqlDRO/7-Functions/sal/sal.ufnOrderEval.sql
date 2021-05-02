Create or Alter Function [sal].[ufnOrderEvalResSto]
(
	@DocID int
)
--(31) PRODUCTOS STOCK INSUFICIENTE         
Returns Int
As
Begin
	Declare @RetVal int,@SisCauseID int=31
	Set @RetVal=(
		Select Top 1 case when count(a.DocID)>0 then @SisCauseID else 0 end
			From [sal].[OrdersDetail] a
			Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
			Left Outer Join [sto].[ProductStock] c On b.StockID=c.StockID
				and a.ProductID=c.ProductID
			Left Outer Join [sto].[ProdExpBatchs] d On b.StockID=d.StockID
				and a.ProductID=d.ProductID
				and d.ExpDate>=a.ExpDate and d.QtyDisp>0
			Where a.DocID=@DocID
			Group By a.DocID,b.StockID,a.ProductID,
				a.QtyOrd-a.QtyRes-a.QtyInv,c.QtyDisp
			Having a.QtyOrd-a.QtyRes-a.QtyInv>isnull(c.QtyDisp,0) 
				or a.QtyOrd-a.QtyRes-a.QtyInv>sum(isnull(d.QtyDisp,0))
		)
	Return isnull(@RetVal,0)
End
GO

Create or Alter Function [sal].[ufnOrderEvalFacCon]
(
	@DocID int
)
--(32) PRODUCTOS CONTROL PENDIENTE           
Returns Int
As
Begin
	Declare @RetVal int,@SisCauseID int=32
	Set @RetVal=(
		Select Top 1 case when count(a.DocID)>0 then @SisCauseID else 0 end
			From [sal].[OrdersDetail] a
			Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [sto].[ProductStock] d On b.StockID=d.StockID
				and a.ProductID=d.ProductID
			Where a.DocID=@DocID and (
				((b.PrePMan=1 or d.Automated=0) and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoCon>0)
				or (b.PrePMan=0 and d.Automated=1 and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoAut-d.QtyPAut
				and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoCon>0))
		)
	Return isnull(@RetVal,0)
End
GO

Create or Alter Function [sal].[ufnOrderEvalFacEti]
(
	@DocID int
)
--(33) PRODUCTOS ETIQUETADO PENDIENTE           
Returns Int
As
Begin
	Declare @RetVal int,@SisCauseID int=33
	Set @RetVal=(
		Select Top 1 case when count(a.DocID)>0 then @SisCauseID else 0 end
			From [sal].[OrdersDetail] a
			Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [sto].[ProductStock] d On b.StockID=d.StockID
				and a.ProductID=d.ProductID
			Where a.DocID=@DocID and (
				((b.PrePMan=1 or d.Automated=0) and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoEti>0)
				or (b.PrePMan=0 and d.Automated=1 and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoAut-d.QtyPAut
				and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoEti>0))
		)
	Return isnull(@RetVal,0)
End
GO

Create or Alter Function [sal].[ufnOrderEvalFacSer]
(
	@DocID int
)
--(34) PRODUCTOS SERIALIZADO PENDIENTE           
Returns Int
As
Begin
	Declare @RetVal int,@SisCauseID int=34
	Set @RetVal=(
		Select Top 1 case when count(a.DocID)>0 then @SisCauseID else 0 end
			From [sal].[OrdersDetail] a
			Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [sto].[ProductStock] d On b.StockID=d.StockID
				and a.ProductID=d.ProductID
			Where a.DocID=@DocID and (
				((b.PrePMan=1 or d.Automated=0) and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoSer>0)
				or (b.PrePMan=0 and d.Automated=1 and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoAut-d.QtyPAut
				and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoSer>0))
		)
	Return isnull(@RetVal,0)
End
GO

Create or Alter Function [sal].[ufnOrderEvalFacSnt]
(
	@DocID int
)
--(35) PRODUCTOS SNT PENDIENTE                      
Returns Int
As
Begin
	Declare @RetVal int,@SisCauseID int=35
	Set @RetVal=(
		Select Top 1 case when count(a.DocID)>0 then @SisCauseID else 0 end
			From [sal].[OrdersDetail] a
			Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [sto].[ProductStock] d On b.StockID=d.StockID
				and a.ProductID=d.ProductID
			Where a.DocID=@DocID and (
				((b.PrePMan=1 or d.Automated=0) and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoSnt>0)
				or (b.PrePMan=0 and d.Automated=1 and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoAut-d.QtyPAut
				and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoSnt>0))
		)
	Return isnull(@RetVal,0)
End
GO

Create or Alter Function [sal].[ufnOrderEvalFacRep]
(
	@DocID int
)
--(36) PRODUTOS REPOSICION PENDIENTE              
Returns Int
As
Begin
	Declare @RetVal int,@SisCauseID int=36
	Set @RetVal=(
		Select Top 1 case when count(a.DocID)>0 then @SisCauseID else 0 end
			From [sal].[OrdersDetail] a
			Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [sto].[ProductStock] d On b.StockID=d.StockID
				and a.ProductID=d.ProductID
			Where a.DocID=@DocID and a.QtyRes>0 and (
				((b.PrepMan=1 or d.Automated=0) and a.QtyRes-a.QtyPro>d.WStoMan-d.QtyPMan)
					or (b.PrepMan=0 and d.Automated=1 and a.QtyRes-a.QtyPro>d.WStoAut-d.QtyPAut))
				and (b.PrepMan=0 or (b.PrepMan=1 and a.QtyRes-a.QtyPro>(d.WStoMan-d.QtyPMan)+(d.WStoAut-d.QtyPAut)))
		)
	Return isnull(@RetVal,0)
End
GO
