Create Or Alter Procedure [sal].[uspGeOrdersStages]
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

Create Or Alter Procedure [sal].[uspGeOrdersSisCauses]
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
			b.DosageID,b.DosageName,b.DosageUnit,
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

Create Or Alter Procedure [sal].[uspUpdDocsOrdersDetail]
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
						UnitPrice money,Disc1 smallmoney,
						Disc2 smallmoney,DecPrice tinyint,PriceUnit bit,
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
						UnitPrice money,Disc1 smallmoney,
						Disc2 smallmoney,DecPrice tinyint,PriceUnit bit,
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

Create Or Alter Procedure [sal].[uspGeOrdersDisNum]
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
		If @DisPto>0 and (@DocID=0 OR @DocID>@DisOrd)
			Begin
				Select a.DocTyp,b.OrdID,DisOrd=@DisOrd,
					ErrMsg='ESTE REMITO YA FUE REGISTRADO '
					From [sal].[DispatchNotes] a
					Left Outer Join [sal].[DispatchNotesDetail] b On a.DocID=b.DocID
					Where a.DocPto=@DisPto and a.DocNum=@DisNum
						and b.OrdID<>@DocID
					Group By a.DocTyp,a.DocPto,a.DocNum,b.OrdID
				Union
				Select a.DocTyp,OrdID=a.DocID,DisOrd=@DisOrd,
					ErrMsg='ESTE REMITO YA FUE REGISTRADO'
					From [sal].[Orders] a
					Where a.DisNum=@DisNum and a.DocID<>@DocID
				If @@ROWCOUNT=0
					Begin
						If @DisNum<@DisIni or @DisNum>@DisEnd
							Select Doc='XX',OrdID=@DocID,DisOrd=@DisOrd,
								ErrMsg='LA NUMERACION ES INCORRECTA'
						Else
							Select Doc='XX',OrdID=@DocID,DisOrd=@DisOrd,
								ErrMsg=''
					End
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
