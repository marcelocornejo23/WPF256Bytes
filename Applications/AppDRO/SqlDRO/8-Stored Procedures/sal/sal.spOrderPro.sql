Create or Alter Procedure [sal].[uspUpdWorkOrders]
(
	@CustomerID int,@AgentID int,@CarrierID int,
	@InvTypeID int,@FacTypeID int,@FacItemID int,
	@ColdType int,@PrepType int,@Priority int,
	@DeliveryPayment bit,
	@UserLog varchar(20),@WorkID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select @WorkID=WorkID,
			@PrepType=case when @PrepType<>PrepType then 3 else PrepType end,
			@ColdType=case when @ColdType<>ColdType then 3 else ColdType end,
			@Priority=case when @Priority<Priority then @Priority else Priority end,
			@DeliveryPayment=case when @DeliveryPayment=1 
				then @DeliveryPayment else DeliveryPayment end
			From [sal].[WorkOrders]
			Where CustomerID=@CustomerID and AgentID=@AgentID
				and InvTypeID=@InvTypeID
				and FacTypeID=@FacTypeID
				and FacItemID=@FacItemID
				and PrnUser='' and UpdUser=''
		If isnull(@WorkID,0)=0
			Begin
				Insert Into [sal].[WorkOrders]
					(CustomerID,AgentID,CarrierID,InvTypeID,FacTypeID,FacItemID,
						ColdType,PrepType,Priority,DeliveryPayment,CreUser) Values
					(@CustomerID,@AgentID,@CarrierID,@InvTypeID,@FacTypeID,@FacItemID,
						@ColdType,@PrepType,@Priority,@DeliveryPayment,@UserLog)
				Set @WorkID=(Select Scope_Identity())
			End
		Else
			Begin
				Update [sal].[WorkOrders]
					Set PrepType=@PrepType,ColdType=@ColdType,
						Priority=@Priority,CarrierID=@CarrierID
					Where WorkID=@WorkID
				Update [sal].[Orders]
					Set CarrierID=@CarrierID
					Where WorkID=@WorkID and CarrierID<>@CarrierID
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

Create Or Alter Procedure [sal].[uspUpdOrdersProI] 
(
	@DocID int,@ProDate datetime,
	@Global bit,@ShipDate datetime,
	@UserLog varchar(20),
	@WorkID int output,@SisCauseID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @CustomerID int,@StockID int,@PrepMan bit,
			@InvTypeID int,@FacTypeID int,@FacItemID int,
			@CurCarrierID int,@FixCarrier bit,@NotDispatch bit,
			@AgentID int,@CityID int,@CarrierID int,
			@ColdType int,@DeliveryPayment bit,@Priority int,
			@LargeVolumes bit,@HighValue bit,@Fragile bit
		Select @CustomerID=a.CustomerID,@StockID=a.StockID,
			@InvTypeID=a.InvTypeID,@FacTypeID=a.FacTypeID,
			@FacItemID=a.FacItemID,@PrepMan=PrepMan,
			@CurCarrierID=a.CarrierID,@FixCarrier=a.FixCarrier,
			@AgentID=a.AgentID,@CityID=isnull(b.CityID,0),
			@NotDispatch=a.NotDispatch,@ColdType=a.ColdType,
			@DeliveryPayment=a.DeliveryPayment,
			@LargeVolumes=a.LargeVolumes,@Priority=a.Priority,
			@HighValue=a.HighValue,@Fragile=a.Fragile,
			@SisCauseID=a.SisCauseID
			From [sal].[Orders] a 
			Left Outer Join [snt].[Agents] b On a.AgentID=b.AgentID
			Where a.DocID=@DocID
		If @SisCauseID=0 OR @SisCauseID>10
			Begin
				Set @SisCauseID=0
				Exec [log].[uspGetCarrierDest] @AgentID,@CityID,@ShipDate,
					@CurCarrierID,@FixCarrier,@NotDispatch,
					@ColdType,@DeliveryPayment,	
					@LargeVolumes,@HighValue,@Fragile,
					@UserLog,@CarrierID output,@SisCauseID output
				Update [sal].[Orders] 
					Set SisCauseID=@SisCauseID,CarrierID=@CarrierID 
					Where DocID=@DocID
						and (SisCauseID<>@SisCauseID or CarrierID<>@CarrierID)

				Declare @Keys KeyTable
				Insert @Keys Values (@DocID)
				If @SisCauseID=0 Exec [sal].[uspOrdersEvalResSto] @Keys,@UserLog,@SisCauseID Output
				If @SisCauseID=0 Exec [sal].[uspOrdersEvalFacCon] @Keys,@UserLog,@SisCauseID Output
				If @SisCauseID=0 Exec [sal].[uspOrdersEvalFacEti] @Keys,@UserLog,@SisCauseID Output
				If @SisCauseID=0 Exec [sal].[uspOrdersEvalFacSer] @Keys,@UserLog,@SisCauseID Output
				If @SisCauseID=0 Exec [sal].[uspOrdersEvalFacSnt] @Keys,@UserLog,@SisCauseID Output
				If @SisCauseID=0 Exec [sal].[uspOrdersEvalFacRep] @Keys,@UserLog,@SisCauseID Output

				If @SisCauseID=0
					Begin
						Declare @Pendiente bit=0,@Facturar bit=0,@PreMan int=0,@PreAut int=0

						Declare @ProductID int,@ExpOrd char(4),@QtyFal int
						Declare @ExpDate char(4),@QtyDis int,@QtyPro int,@Automated bit
						IF @PrepMan=1
							Begin
								Declare C_ORDERDETAIL Cursor Static For
									Select a.productid,a.expdate,Automated=0,
										qtyfal=case when (a.qtyord-a.qtypro-a.qtyinv)>(c.WStoMan-c.QtyPMan)
											then c.WStoMan-c.QtyPMan else a.qtyord-a.qtypro-a.qtyinv end
										From [sal].[OrdersDetail]	a
										Left Outer Join [sal].[Orders] b On a.docid=b.docid 	
										Left Outer Join [sto].[ProductStock] c 
											On b.stockid=c.stockid and a.productid=c.productid 							
										Where a.docid=@DocID and 
											case when (a.qtyord-a.qtypro-a.qtyinv)>(c.WStoMan-c.QtyPMan)
											then c.WStoMan-c.QtyPMan else a.qtyord-a.qtypro-a.qtyinv end>0
									Union
									Select a.productid,a.expdate,Automated=1,
										qtyfal=case when (a.qtyord-a.qtypro-a.qtyinv)>(c.WStoMan-c.QtyPMan)
											then (a.qtyord-a.qtypro-a.qtyinv)-(c.WStoMan-c.QtyPMan) end
										From [sal].[OrdersDetail]	a
										Left Outer Join [sal].[Orders] b On a.docid=b.docid 	
										Left Outer Join [sto].[ProductStock] c 
											On b.stockid=c.stockid and a.productid=c.productid
										Where a.docid=@DocID and 
											case when (a.qtyord-a.qtypro-a.qtyinv)>(c.WStoMan-c.QtyPMan)
											then (a.qtyord-a.qtypro-a.qtyinv)-(c.WStoMan-c.QtyPMan) end>0
								Open C_ORDERDETAIL
								Fetch Next From C_ORDERDETAIL 
									Into @ProductID,@ExpOrd,@Automated,@QtyFal		
							End						
						Else 
							Begin
								Declare C_ORDERDETAIL Cursor Static For
									Select a.productid,a.expdate,c.automated,
										qtyfal=a.qtyord-a.qtypro-a.qtyinv
										From [sal].[OrdersDetail]	a
										Left Outer Join [sal].[Orders] b On a.docid=b.docid 	
										Left Outer Join [sto].[ProductStock] c 
											On b.stockid=c.stockid and a.productid=c.productid
										Where a.docid=@DocID and a.qtyord-a.qtypro-a.qtyinv>0
								Open C_ORDERDETAIL
								Fetch Next From C_ORDERDETAIL 
									Into @ProductID,@ExpOrd,@Automated,@QtyFal
							End

						While @@Fetch_Status<>-1
							Begin
								Set @Pendiente=1
								If @Automated=0
									Declare C_PRODEXPBATCHS Cursor Static For
										Select expdate,qtydisp=WStoMan-QtyPMan
											From [sto].[ProdExpBatchs]
											Where stockid=@StockID and productid=@ProductID
												and WStoMan-QtyPMan>0 and ExpDate>=@ExpOrd
											Order By stockid,productid,expdate
								Else
									Declare C_PRODEXPBATCHS Cursor Static For
										Select expdate='',qtydisp=WStoAut-QtyPAut
											From [sto].[ProductStock]
											Where stockid=@StockID and productid=@ProductID
												and WStoAut-QtyPAut>0
								Open C_PRODEXPBATCHS
								Fetch Next From C_PRODEXPBATCHS Into @ExpDate,@QtyDis
								While @@Fetch_Status<>-1 and @QtyFal>0
									Begin
										If @QtyFal>@QtyDis
											Set @QtyPro=@QtyDis
										Else
											Set @QtyPro=@QtyFal
										Set @QtyFal=@QtyFal-@QtyPro
										Insert Into [sal].[OrdersProcess]
											(DocID,ProductID,Automated,ExpDate,Quantity)
											Values (@DocID,@ProductID,@Automated,@ExpDate,@QtyPro)
										Set @Facturar=1
										If @Automated=0
											Set @PreMan=@PreMan+1
										else
											Set @PreAut=@PreAut+1	
										Fetch Next From C_PRODEXPBATCHS Into @ExpDate,@QtyDis
									End
								Close C_PRODEXPBATCHS
								Deallocate C_PRODEXPBATCHS
								Fetch Next From C_ORDERDETAIL Into @ProductID,@ExpOrd,@Automated,@QtyFal
							End
						Close C_ORDERDETAIL
						Deallocate C_ORDERDETAIL

						If @Facturar=1
							Begin
								Declare @PrepType int
								Set @PrepType=case when @PreMan>0 and @PreAut=0 then 1
										when @PreMan>0 and @PreAut>0 then 3
										when @PreMan=0 and @PreAut>0 then 2 end
								Exec [sal].[uspUpdWorkOrders] @CustomerID,@AgentID,@CarrierID,
									@InvTypeID,@FacTypeID,@FacItemID,
									@ColdType,@PrepType,@Priority,@DeliveryPayment,
									@UserLog,@WorkID output
								Update [sal].[Orders] Set WorkID=@WorkID,
									ProUser=@UserLog,ProDate=@ProDate,
									CarrierID=@CarrierID,Facturar=1,SisCauseID=0
									From [sal].[Orders] a
									Left Outer Join [sal].[WorkOrders] b On b.WorkID=@WorkID
									Where a.DocID=@DocID									
							End	
						Else
							If @Pendiente=1
								Begin
									-- PROD PREPARADO PENDIENTE
									-- existen productos que no pudieron enviarse a facturar
									-- porque su stock no esta disponible, algun proceso de
									-- preparado no fue cumplimentado, si bien los controles
									-- iniciales habilitaban el pedido, el stock se agoto al
									-- ir distribuyendose en los pedidos que tambien se pueden
									-- estar procesando entre el momento del control y la
									-- reserva efectiva de las unidades
									Set @SisCauseID=37
									Update [sal].[Orders] Set SisCauseID=@SisCauseID Where DocID=@DocID
								End
					End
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
