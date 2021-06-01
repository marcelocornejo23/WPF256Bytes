Create Or Alter Procedure [sal].[uspUpdOrdersResI] 
(
	@DocID int,@ResID int,@ResDate datetime,
	@Global bit,@UserLog varchar(20),
	@Reservado bit output,@SisCauseID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Keys KeyTable
		Insert @Keys Values (@DocID)
		Exec [sal].[uspOrdersEvalResSto] @Keys,@UserLog,@SisCauseID Output

		If @SisCauseID=0
			Begin
				Set @Reservado=0
				Declare @StockID int
				Select @StockID=a.StockID
					From [sal].[Orders] a Where a.DocID=@DocID
				Declare @Pendiente bit=0
				Declare @ProductID int,@ExpOrd char(4),@QtyFal int
				Declare @ExpDate char(4),@QtyDis int,@QtyRes int
				Declare C_ORDERDETAIL Cursor Static For
					Select a.ProductID,a.ExpDate,QtyFal=a.QtyOrd-a.QtyRes-a.QtyInv
						From [sal].[OrdersDetail] a	
						Where a.DocID=@DocID and a.QtyOrd-a.QtyRes-a.QtyInv>0
				Open C_ORDERDETAIL
				Fetch Next From C_ORDERDETAIL Into @ProductID,@ExpOrd,@QtyFal
				While @@Fetch_Status<>-1
					Begin
						Set @Pendiente=1
						If @ExpOrd<>''
							Declare C_PRODEXPBATCHS Cursor Static For
								Select a.ExpDate,a.QtyDisp
									From [sto].[ProdExpBatchs] a
									Where a.StockID=@StockID and a.ProductID=@ProductID
										and a.ExpDate>=@ExpOrd
										and a.QtyDisp>0
									Order By a.StockID,a.ProductID,a.ExpDate
						Else
							Declare C_PRODEXPBATCHS Cursor Static For
								Select expdate='',a.QtyDisp
									From [sto].[ProductStock] a
									Where a.StockID=@StockID and a.ProductID=@ProductID
										and a.QtyDisp>0
						Open C_PRODEXPBATCHS
						Fetch Next From C_PRODEXPBATCHS Into @ExpDate,@QtyDis
						While @@Fetch_Status<>-1 and @QtyFal>0
							Begin
								If @QtyFal>@QtyDis
									Set @QtyRes=@QtyDis
								Else
									Set @QtyRes=@QtyFal
								Set @QtyFal=@QtyFal-@QtyRes
								Insert Into [sal].[OrdersReserve]
									(DocID,ProductID,ExpDate,Quantity)
									Values (@DocID,@ProductID,@ExpDate,@QtyRes)
								Set @Reservado=1
								Fetch Next From C_PRODEXPBATCHS Into @ExpDate,@QtyDis
							End
						Close C_PRODEXPBATCHS
						Deallocate C_PRODEXPBATCHS
						Fetch Next From C_ORDERDETAIL Into @ProductID,@ExpOrd,@QtyFal
					End
				Close C_ORDERDETAIL
				Deallocate C_ORDERDETAIL

				If @Reservado=1
					Update [sal].[Orders] Set ResID=@ResID,ResDate=@ResDate,
						ResUser=@UserLog,Reservar=1
						Where DocID=@DocID
				Else
					If @Pendiente=1
						Begin
							--PRODUCTOS STOCK INSUFICIENTE
							--en el primer control habia stock pero se agoto en el 
							--proceso de distribuir el stock en todos los pedidos pendientes
							Set @SisCauseID=31 
							Update [sal].[Orders] Set SisCauseID=@SisCauseID Where DocID=@DocID
						End
					Else
						--NO HABIA PRODUCTOS PENDIENTES
						--todos los productos del pedido ya estaban reservados
						Set @Reservado=1
			End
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
