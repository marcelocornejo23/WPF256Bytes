Create or Alter Procedure [sal].[uspOrdersEvalResSto]
(
	@Keys KeyTable ReadOnly,@UserLog varchar(20),
	@SisCauseID int Output
)
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Set @SisCauseID=31 --PRODUCTOS STOCK INSUFICIENTE  
		Update [sal].[Orders] Set SisCauseID=@SisCauseID
			Where DocID In (
				Select a.DocID 
					From [sal].[OrdersDetail] a
					Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
					Left Outer Join [sto].[ProductStock] c On b.StockID=c.StockID
						and a.ProductID=c.ProductID
					Left Outer Join [sto].[ProdExpBatchs] d On b.StockID=d.StockID
						and a.ProductID=d.ProductID
						and d.ExpDate>=a.ExpDate and d.QtyDisp>0
					Where a.DocID IN (Select [Key] From @Keys)
					Group By a.DocID,b.StockID,a.ProductID,
						a.QtyOrd-a.QtyRes-a.QtyInv,c.QtyDisp
					Having a.QtyOrd-a.QtyRes-a.QtyInv>isnull(c.QtyDisp,0) 
						or a.QtyOrd-a.QtyRes-a.QtyInv>sum(isnull(d.QtyDisp,0))
				)
		If @@Rowcount=0
			Set @SisCauseID=0
	End Try
	Begin Catch
		Set @SisCauseID=0
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [sal].[uspOrdersEvalFacCon]
(
	@Keys KeyTable ReadOnly,@UserLog varchar(20),
	@SisCauseID int Output
)
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Set @SisCauseID=32 --PRODUCTOS CONTROL PENDIENTE 
		Update [sal].[Orders] Set SisCauseID=@SisCauseID
			Where DocID In (
				Select a.DocID 
				From [sal].[OrdersDetail] a
				Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
				Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
				Left Outer Join [sto].[ProductStock] d On b.StockID=d.StockID
					and a.ProductID=d.ProductID
				Where a.DocID IN (Select [Key] From @Keys) and b.SisCauseID=0 and (
					((b.PrePMan=1 or d.Automated=0) and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoCon>0)
					or (b.PrePMan=0 and d.Automated=1 and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoAut-d.QtyPAut
					and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoCon>0))
				Group By a.DocID
				)
		If @@Rowcount=0
			Set @SisCauseID=0
	End Try
	Begin Catch
		Set @SisCauseID=0
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [sal].[uspOrdersEvalFacEti]
(
	@Keys KeyTable ReadOnly,@UserLog varchar(20),
	@SisCauseID int Output
)
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Set @SisCauseID=33 --PRODUCTOS ETIQUETADO PENDIENTE 
		Update [sal].[Orders] Set SisCauseID=@SisCauseID
			Where DocID In (
				Select a.DocID 
				From [sal].[OrdersDetail] a
				Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
				Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
				Left Outer Join [sto].[ProductStock] d On b.StockID=d.StockID
					and a.ProductID=d.ProductID
				Where a.DocID IN (Select [Key] From @Keys) and b.SisCauseID=0  and (
					((b.PrePMan=1 or d.Automated=0) and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoEti>0)
					or (b.PrePMan=0 and d.Automated=1 and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoAut-d.QtyPAut
					and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoEti>0))
				Group By a.DocID
				)
		If @@Rowcount=0
			Set @SisCauseID=0
	End Try
	Begin Catch
		Set @SisCauseID=0
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [sal].[uspOrdersEvalFacSer]
(
	@Keys KeyTable ReadOnly,@UserLog varchar(20),
	@SisCauseID int Output
)
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		
		Set @SisCauseID=34 --PRODUCTOS SERIALIZADO PENDIENTE 
		Update [sal].[Orders] Set SisCauseID=@SisCauseID
			Where DocID In (
				Select a.DocID 
				From [sal].[OrdersDetail] a
				Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
				Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
				Left Outer Join [sto].[ProductStock] d On b.StockID=d.StockID
					and a.ProductID=d.ProductID
				Where a.DocID IN (Select [Key] From @Keys) and b.SisCauseID=0  and (
					((b.PrePMan=1 or d.Automated=0) and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoSer>0)
					or (b.PrePMan=0 and d.Automated=1 and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoAut-d.QtyPAut
					and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoSer>0))
				Group By a.DocID
				)
		If @@Rowcount=0
			Set @SisCauseID=0
	End Try
	Begin Catch
		Set @SisCauseID=0
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [sal].[uspOrdersEvalFacSnt]
(
	@Keys KeyTable ReadOnly,@UserLog varchar(20),
	@SisCauseID int Output
)
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		
		Set @SisCauseID=35 --PRODUCTOS SNT PENDIENTE
		Update [sal].[Orders] Set SisCauseID=@SisCauseID
			Where DocID In (
				Select a.DocID 
				From [sal].[OrdersDetail] a
				Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
				Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
				Left Outer Join [sto].[ProductStock] d On b.StockID=d.StockID
					and a.ProductID=d.ProductID
				Where a.DocID IN (Select [Key] From @Keys) and b.SisCauseID=0 and (
					((b.PrePMan=1 or d.Automated=0) and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoSnt>0)
					or (b.PrePMan=0 and d.Automated=1 and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoAut-d.QtyPAut
					and a.QtyOrd-a.QtyInv-a.QtyPro>d.WStoMan-d.QtyPMan and d.WStoSnt>0))
				Group By a.DocID
				)
		If @@Rowcount=0
			Set @SisCauseID=0
	End Try
	Begin Catch
		Set @SisCauseID=0
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [sal].[uspOrdersEvalFacRep]
(
	@Keys KeyTable ReadOnly,@UserLog varchar(20),
	@SisCauseID int Output
)
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		
		Set @SisCauseID=36 --PRODUTOS REPOSICION PENDIENTE
		Update [sal].[Orders] Set SisCauseID=@SisCauseID
			Where DocID In (
				Select a.DocID 
				From [sal].[OrdersDetail] a
				Left Outer Join [sal].[Orders] b On a.DocID=b.DocID
				Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
				Left Outer Join [sto].[ProductStock] d On b.StockID=d.StockID
					and a.ProductID=d.ProductID
				Where a.DocID IN (Select [Key] From @Keys) and b.SisCauseID=0 and a.QtyRes>0 and (
					((b.PrepMan=1 or d.Automated=0) and a.QtyRes-a.QtyPro>d.WStoMan-d.QtyPMan)
						or (b.PrepMan=0 and d.Automated=1 and a.QtyRes-a.QtyPro>d.WStoAut-d.QtyPAut))
					and (b.PrepMan=0 or (b.PrepMan=1 and a.QtyRes-a.QtyPro>(d.WStoMan-d.QtyPMan)+(d.WStoAut-d.QtyPAut)))
				Group By a.DocID
				)
		If @@Rowcount=0
			Set @SisCauseID=0
	End Try
	Begin Catch
		Set @SisCauseID=0
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
