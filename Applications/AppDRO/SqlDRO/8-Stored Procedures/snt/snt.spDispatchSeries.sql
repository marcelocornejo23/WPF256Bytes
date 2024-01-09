Create Or Alter Procedure [snt].[uspUpdDispatchSeries]
(
	@SerialID int,@CustomerID int,
	@DocPto int,@DocNum int,
	@UserLog varchar(20),
	@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Declare @DocID int,@Active bit,@ItemID int,@Quantity int,
			@ProductID int,@BatchID int,@WarehID int,@SntInf bit,
			@UnitItem int
		Set @RetVal=''
		Select Top 1 @DocID=DocID 
			From [sal].[DispatchNotes]
			Where DocPto=@DocPto and DocNum=@DocNum
				and CustomerID=@CustomerID
		If @DocID is null
			Set @RetVal='ESTE REMITO NO PERTENECE A ESTE CLIENTE'
		Else
			Begin
				Select @Active=Active,@SntInf=SntInf,
					@WarehID=WarehID,@UnitItem=UnitItem,
					@ProductID=ProductID,@BatchID=batchid 
					From [pro].[ProdSerials] Where SerialID=@SerialID
				If @Active=0
					Set @RetVal='ESTA SERIE NO SE ENCUENTRA INACTIVA'
				Else
					Begin
						Select @ItemID=b.SerialID,@Quantity=Quantity
							From [sal].[DispatchNotes] a
							Left Outer Join [sal].[DispatchNotesDetail] b On a.DocID=b.DocID
							Where a.DocPto=@DocPto and a.DocNum=@DocNum and b.Quantity>1
						If @ItemID is not null
							Begin
								Begin Transaction
									Update [sal].[DispatchNotesDetail] Set Quantity=@Quantity-@UnitItem
										Where DocID=@DocID and SerialID=@ItemID
									Update [sto].[Transactions] Set Quantity=(@Quantity-@UnitItem)*-1
										Where DocID=@DocID and SerialID=@ItemID
									Insert Into [sal].[DispatchNotesDetail]
										(DocID,OrdID,DesTyp,DesID,Item,PackID,ProductID,BatchID,SerialID,WarehID,
											UnitPrice,Disc1,Disc2,DecPrice,PriceUnit,FixPrice,UnitPCost,
											AverageCost,Quantity,SNTInf,Note)
										Select a.DocID,a.OrdID,a.DesTyp,a.DesID,a.Item,z.PackID,z.ProductID,z.BatchID,
											z.SerialID,z.WarehID,a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
											a.FixPrice,a.UnitPCost,a.AverageCost,z.UnitItem,z.SNTInf,a.Note
											From [sal].[DispatchNotesDetail] a
											Left Outer Join [pro].[ProdSerials] z On z.SerialID=@SerialID
											Where a.DocID=@DocID and a.SerialID=@ItemID
								Commit Transaction
							End
						Else
							Begin
								Begin Transaction
									Insert Into [sal].[DispatchNotesDetail]
										(DocID,OrdID,DesTyp,DesID,Item,PackID,ProductID,BatchID,SerialID,WarehID,
											UnitPrice,Disc1,Disc2,DecPrice,PriceUnit,FixPrice,UnitPCost,
											AverageCost,Quantity,SNTInf,Note)
										Values (@DocID,0,'',0,1,0,@ProductID,@BatchID,@SerialID,@WarehID,
											0,0,0,0,0,0,0,0,@UnitItem,@SntInf,'')
								Commit Transaction
							End
					End
			End
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

