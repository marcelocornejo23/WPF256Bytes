Create Or Alter Procedure [sal].[uspGetOrdersStages]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.WorkID,a.SisCauseID,SisCauseName=isnull(e.Name,''),
			a.CreUser,a.CreDate,a.ResUser,a.ResDate,a.ProUser,a.ProDate,
			PrnUser=isnull(b.PrnUser,''),PrnDate=b.PrnDate,
			PreUser=isnull(b.PreUser,''),PreDate=b.PreDate,
			UpdUser=isnull(b.UpdUser,''),UpdDate=b.UpdDate,
			ShiUser=isnull(c.UpdUser,''),ShiDate=c.UpdDate,
			DelUser='',DelDate=[log].[ufnGetDeliveryDay](c.UpdDate,a.CarrierID,a.AgentID,d.CityID)
			From [sal].[Orders] a
			Left Outer Join [sal].[WorkOrders] b On a.WorkID=b.WorkID
			Left Outer Join [log].[Shipments] c On b.ShipID=c.ShipID
			Left Outer Join [snt].[Agents] d On a.AgentID=d.AgentID
			Left Outer Join [sal].[OrdersSisCauses] e On a.SisCauseID=e.SisCauseID
			Where a.DocID=@DocID
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspGetOrdersSisCauses]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select SisCauseID,Name,Active
			From [sal].[OrdersSisCauses]
			Where Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspGetOrdersDisNum]
(
	@DocID int,@DisNum int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @DisPto int,@DisIni int,@DisEnd int,@DisOrd int
		Select Top 1 @DisPto=DisPto,@DisIni=DisIni,
			@DisEnd=DisEnd,@DisOrd=DisOrd
			From [dbo].[Parameters]
		Declare @Doc char(2),@OrdID int,@Errmsg varchar(30)
		If @DisPto>0 and (@DocID=0 OR @DocID>@DisOrd)
			Begin
				Select @Doc=a.DocTyp,@OrdID=isnull(b.OrdID,0),
					@ErrMsg='ESTE REMITO YA FUE REGISTRADO '
					From [sal].[DispatchNotes] a
					Left Outer Join [sal].[DispatchNotesDetail] b On a.DocID=b.DocID
					Where a.DocPto=@DisPto and a.DocNum=@DisNum
						and (b.OrdID<>@DocID or @DocID=0)
						and a.WorkID<>0
					Group By a.DocTyp,a.DocPto,a.DocNum,b.OrdID
				If @Doc is null
					Begin
						Select @Doc=a.DocTyp,@OrdID=a.DocID,
							@ErrMsg='ESTE REMITO YA FUE REGISTRADO'
							From [sal].[Orders] a
							Where a.DisNum=@DisNum and a.DocID<>@DocID
						If @Doc is null
							Begin
								If @DisNum<@DisIni or @DisNum>@DisEnd
									Select @Doc='XX',@OrdID=@DocID,
										@ErrMsg='LA NUMERACION ES INCORRECTA'
								Else
									Select @Doc='XX',@OrdID=@DocID,
										@ErrMsg=''								
							End
					End
				Select Doc=@Doc,OrdID=@OrdID,DisOrd=@DisOrd,ErrMsg=@ErrMsg
			End
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspGetDocsOrdersDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,
			b.ProductName,b.Detail,
			b.CTempID,b.CTempName,b.CTempNote,
			b.Troquel,b.Certificate,b.BarCode,b.Gtin,
			b.Units,b.Power,b.ExpMinMonth,
			b.SNTInf,b.Serialized,b.Labelled,b.TempLack,
			b.Fragile,b.PDrugID,
			b.LaboratoryID,b.LaboratoryName,
			b.DrugID,b.DrugName,
			b.HTypeID,b.HTypeName,
			b.CTypeID,b.CTypeName,
			b.STypeID,b.STypeName,
			b.MUnitID,b.MUnitName,
			b.DosageID,b.DosageName,b.DosageComp,b.DosageUnit,
			b.UTypeID,b.UTypeName,b.AverageCost,
			a.ExpDate,a.UnitPrice,a.Disc1,a.Disc2,
			a.DecPrice,a.PriceUnit,a.FixPrice,
			a.AverageCost,a.UnitPCost,
			a.QtyOrd,a.QtyRes,a.QtyPro,a.QtyInv,a.Note
			From [sal].[OrdersDetail] a
			Left Outer Join [pro].[vProductsInf] b On a.ProductID=b.ProductID
			Where a.DocID=@DocID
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

Create or Alter Procedure [sal].[uspUpdDocsOrdersDetail]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete y From [sal].[OrdersDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (ProductID int) z
					On y.DocID=@DocID 
					and y.ProductID=z.ProductID
				Where DocID=@DocID and z.ProductID is null
			Update [sal].[OrdersDetail]
				Set Item=z.Item,Note=z.Note,ExpDate=z.ExpDate,
					UnitPrice=z.UnitPrice,Disc1=z.Disc1,Disc2=z.Disc2,
					DecPrice=z.DecPrice,PriceUnit=z.PriceUnit,FixPrice=z.FixPrice,
					AverageCost=z.AverageCost,UnitPCost=z.UnitPCost,
					QtyOrd=z.QtyOrd
				From [sal].[OrdersDetail] y,
				(Select DocID=@DocID,ProductID=x.ProductID,
					ExpDate=x.ExpDate,UnitPrice=x.UnitPrice,
					Disc1=x.Disc1,Disc2=x.Disc2,
					DecPrice=x.DecPrice,FixPrice=x.FixPrice,PriceUnit=x.PriceUnit,
					AverageCost=x.AverageCost,UnitPCost=x.UnitPCost,
					QtyOrd=x.QtyOrd,Item=x.Item,Note=x.Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,ExpDate char(4),
						UnitPrice money,DecPrice tinyint,
						Disc1 decimal(19,7),Disc2 decimal(9,2),
						PriceUnit bit,
						AverageCost money,UnitPCost money,
						QtyOrd int,FixPrice bit,Note varchar(250)) x) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
			Insert Into [sal].[OrdersDetail]
				(DocID,Item,ProductID,ExpDate,
					UnitPrice,Disc1,Disc2,
					DecPrice,PriceUnit,FixPrice,AverageCost,UnitPCost,
					QtyOrd,Note)
				Select @DocID,x.Item,x.ProductID,x.ExpDate,
					x.UnitPrice,x.Disc1,x.Disc2,
					x.DecPrice,x.PriceUnit,x.FixPrice,x.AverageCost,x.UnitPCost,
					x.QtyOrd,x.Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,ExpDate char(4),
						UnitPrice money,DecPrice tinyint,
						Disc1 decimal(19,7),Disc2 decimal(9,2),
						PriceUnit bit,
						AverageCost money,UnitPCost money,
						QtyOrd int,FixPrice bit,Note varchar(250)) x
					Left Outer Join [sal].[OrdersDetail] y On @DocID=y.DocID
						and x.ProductID=y.ProductID 
					Where y.DocID is null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sal].[uspGetDocsOrders] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000),@Index int=0
		Declare @Filter varchar(200)=' and CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions]('''+@UserLog+'''))'
		Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+
				'[sal].[vDopOrders] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sal].[vDocOrders]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition+@Filter
		Exec(@Sql)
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

Create Or Alter Procedure [sal].[uspDelDocsOrders] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[Orders]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sal].[uspActDocsOrders] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@StdID char(1),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[Orders] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Orders]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sal].[uspAddDocsOrders]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetail varchar(100),
	@UserLog varchar(20),@RetVal Varchar(12) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @DocID int
			Declare	@Reservar bit,@Facturar bit,
				@WorkID int,@SisCauseID int
			Select @SisCauseID=SisCauseID,
				@Reservar=Reservar,@Facturar=Facturar
				From OpenXml (@iDoc,@XmlPath,2) 
				With (Reservar bit,Facturar bit,SisCauseID int)
			Insert Into [sal].[Orders]
				(InvTypeID,FacTypeID,FacItemID,DocTypeID,
					CustomerID,CustInvID,CustPayID,
					SPersonID,StockID,AgentID,InvDate,
					PurchaseOrder,TemplateID,DesTyp,DesID,
					PayTypeID,PayMethID,DaysVal,DaysDue,
					FixPrice,DecPrice,FDiscount,DiscountG,
					Fragile,HighValue,DeliveryPayment,
					Priority,PerUtiMin,PerUtiSug,
					Reservar,Facturar,SisCauseID,ShipNote,
					NotDispatch,ColdType,LargeVolumes,FixCarrier,
					CarrierID,PrepType,PrepMan,Note,
					DisDate,DisNum,CreUser)
				Select InvTypeID,FacTypeID,FacItemID,DocTypeID,
					CustomerID,CustInvID,CustPayID,
					SPersonID,StockID,AgentID,InvDate,
					PurchaseOrder,TemplateID,DesTyp,DesID,
					PayTypeID,PayMethID,DaysVal,DaysDue,
					FixPrice,DecPrice,FDiscount,DiscountG,
					Fragile,HighValue,DeliveryPayment,
					Priority,PerUtiMin,PerUtiSug,
					Reservar,Facturar,SisCauseID,ShipNote,
					NotDispatch,ColdType,LargeVolumes,FixCarrier,
					CarrierID,PrepType,PrepMan,Note,
					DisDate,DisNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID tinyint,FacTypeID int,FacItemID tinyint,DocTypeID int,
						CustomerID int,CustInvID int,CustPayID int,InvDate date,
						SPersonID int,StockID int,AgentID int,Reservar bit,Facturar bit,
						PurchaseOrder varchar(20),TemplateID int,DesTyp char(2),DesID int,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysDue int,
						FixPrice int,DecPrice tinyint,FDiscount bit,DiscountG smallmoney,
						Fragile bit,HighValue bit,DeliveryPayment bit,
						Priority tinyint,PerUtiMin smallmoney,PerUtiSug smallmoney,
						NotDispatch bit,ShipNote varchar(250),
						ColdType int,LargeVolumes bit,FixCarrier bit,CarrierID int,
						PrepType int,PrepMan bit,POrdMan bit,ResNum int,WorkID int,
						SisCauseID int,FileName varchar(50),Note varchar(250),
						DisDate datetime,DisNum int)		
			Set @DocID=(Select Scope_Identity())	
			Set @RetVal=Convert(char(12),@DocID)
			Exec [sal].[uspUpdDocsOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
			Exec sp_xml_removedocument @iDoc

			If @Reservar=1
				Begin
					Declare @PrevSisCauseID int=@SisCauseID
					Declare @Keys KeyTable
					Insert @Keys Values (@DocID)
					Declare @ResNum int=100000000+@DocID,@Global bit=0,@Reservado bit=0
					Exec [sal].[uspOrdersEvalRes] @Keys,@Global,@UserLog,@SisCauseID output
					If @SisCauseID=0
						Begin
							Declare	@ResDate datetime=getdate()
							Exec [sal].[uspUpdOrdersRes] @DocID,@ResNum,@ResDate,@Global,@UserLog,
								@Reservado output,@SisCauseID output
							If @SisCauseID=0 and @PrevSisCauseID=13	--GLN INVALIDO
								Set @SisCauseID=@PrevSisCauseID
							If @Facturar=1 and @Reservado=1 and @SisCauseID=0
								Begin
									Declare @ShipDate date=getdate()
									Exec [sal].[uspOrdersEvalPro] @Keys,@Global,@ShipDate,@UserLog,@SisCauseID output
									If @SisCauseID=0
										Begin
											Declare @ProDate datetime=getdate()
											Exec [sal].[uspUpdOrdersPro] @DocID,@ProDate,@Global,@UserLog,
												@WorkID output,@SisCauseID output
										End
								End
						End
				End
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sal].[uspUpdDocsOrders]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int,@DocID int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare	@Reservar bit,@Facturar bit,
				@SisCauseID int,@WorkID int
			Select @SisCauseID=SisCauseID,@DocID=DocID,@WorkID=WorkID,
				@Reservar=Reservar,@Facturar=Facturar
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int,WorkID int,Reservar bit,Facturar bit,SisCauseID int)
			Update [sal].[Orders]
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,FacItemID=x.FacItemID,
					CustomerID=x.CustomerID,CustInvID=x.CustInvID,CustPayID=x.CustPayID,
					SPersonID=x.SPersonID,StockID=x.StockID,AgentID=x.AgentID,
					PurchaseOrder=x.PurchaseOrder,DocTypeID=x.DocTypeID,
					TemplateID=x.TemplateID,DesTyp=x.DesTyp,DesID=x.DesID,
					PayTypeID=x.PayTypeID,PayMethID=x.PayMethID,DaysVal=x.DaysVal,
					DaysDue=x.DaysDue,FixPrice=x.FixPrice,DecPrice=x.DecPrice,
					FDiscount=x.FDiscount,DiscountG=x.DiscountG,
					Fragile=x.Fragile,HighValue=x.HighValue,DeliveryPayment=x.DeliveryPayment,
					Reservar=x.Reservar,Facturar=x.Facturar,ShipNote=x.ShipNote,
					Priority=x.Priority,PerUtiMin=x.PerUtiMin,PerUtiSug=x.PerUtiSug,
					NotDispatch=x.NotDispatch,ColdType=x.ColdType,
					LargeVolumes=x.LargeVolumes,FixCarrier=x.FixCarrier,CarrierID=x.CarrierID,
					PrepType=x.PrepType,PrepMan=x.PrepMan,POrdMan=x.POrdMan,
					SisCauseID=x.SisCauseID,StdID=x.StdID,Note=x.Note,
					InvDate=x.InvDate,DisDate=x.DisDate,DisNum=x.DisNum,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Orders] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,FacItemID tinyint,DocTypeID int,
						CustomerID int,CustInvID int,CustPayID int,
						SPersonID int,StockID int,AgentID int,Reservar bit,Facturar bit,
						PurchaseOrder varchar(20),TemplateID int,DesTyp char(2),DesID int,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysDue int,
						FixPrice int,DecPrice tinyint,FDiscount bit,DiscountG smallmoney,
						Fragile bit,HighValue bit,DeliveryPayment bit,InvDate date,
						Priority tinyint,PerUtiMin smallmoney,PerUtiSug smallmoney,
						NotDispatch bit,ShipNote varchar(250),
						ColdType int,LargeVolumes bit,FixCarrier bit,CarrierID int,
						PrepType int,PrepMan bit,POrdMan bit,ResNum int,WorkID int,
						SisCauseID int,FileName varchar(50),Note varchar(250),
						DisDate datetime,DisNum int,StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdDocsOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog

			If @Reservar=1
				Begin
					Declare @PrevSisCauseID int=@SisCauseID
					Declare @Keys KeyTable
					Insert @Keys Values (@DocID)
					Declare @ResNum int=100000000+@DocID,@Global bit=0,@Reservado bit=0
					Exec [sal].[uspOrdersEvalRes] @Keys,@Global,@UserLog,@SisCauseID output
					If @SisCauseID=0
						Begin
							Declare	@ResDate datetime=getdate()
							Exec [sal].[uspUpdOrdersRes] @DocID,@ResNum,@ResDate,@Global,@UserLog,
								@Reservado output,@SisCauseID output
							If @SisCauseID=0 and @PrevSisCauseID=13	--GLN INVALIDO
								Set @SisCauseID=@PrevSisCauseID
							If @Facturar=1 and @Reservado=1 and @SisCauseID=0
								Begin
									Declare @ShipDate date=getdate()
									Exec [sal].[uspOrdersEvalPro] @Keys,@Global,@ShipDate,@UserLog,@SisCauseID output
									If @SisCauseID=0
										Begin
											Declare @ProDate datetime=getdate()
											Exec [sal].[uspUpdOrdersPro] @DocID,@ProDate,@Global,@UserLog,
												@WorkID output,@SisCauseID output
										End
								End
						End
				End
			Else
				Begin
					Set @WorkID=0
					Update [sal].[Orders] Set 
						ResDate=null,ResUser='',ResNum=0,
						ProDate=null,ProUser='',WorkID=0
						Where DocID=@DocID and StdID<>'X'
				End
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
