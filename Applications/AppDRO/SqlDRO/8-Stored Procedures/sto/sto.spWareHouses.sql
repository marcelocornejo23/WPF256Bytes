IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetWareHousesStock]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetWareHousesStock]
GO

Create Procedure [sto].[uspGetWareHousesStock]
	(
		@SearchText varchar(100),@SearchByID bit,
		@StockID int,@ProductID int,@BatchID int,
		@UserLog varchar(20)
	)
As
-- Exec [sto].[uspGetWareHousesStock] '4',1,0,0,0,'marcelo'
-- Exec [sto].[uspGetWareHousesStock] '',0,1,3195,2010,'marcelo'
Begin
	Begin Try
		If @SearchByID=1
			Select a.WareHID,a.Name,a.OrdNum,QtyDisp=case 
				when a.WareHID=01 then b.WStoCon
				when a.WareHID=02 then b.WStoEti
				when a.WareHID=03 then b.WStoSer
				when a.WareHID=04 then b.WStoSnt
				when a.WareHID=05 then b.WStoRep
				when a.WareHID=06 then b.WStoRev
				when a.WareHID=07 then b.WStoMan
				when a.WareHID=08 then b.WStoAut
				when a.WareHID=09 then b.WRetDev
				when a.WareHID=10 then b.WRetSnv
				when a.WareHID=11 then b.WRetDec
				when a.WareHID=12 then b.WRetDes
				when a.WareHID=13 then b.WRetFal
				when a.WareHID=14 then b.WRetIng
				when a.WareHID=15 then b.WRetRdv
				when a.WareHID=16 then b.WRetSnt
				end
				From [sto].[WareHouses] a
				Left Outer Join [sto].[ProductBatchs] b
					On b.StockID=@StockID and b.ProductID=@ProductID
						and b.BatchID=@BatchID
				Where WareHID=Convert(int,@SearchText)
		Else
			Select a.WareHID,a.Name,a.OrdNum,QtyDisp=case 
				when a.WareHID=01 then b.WStoCon
				when a.WareHID=02 then b.WStoEti
				when a.WareHID=03 then b.WStoSer
				when a.WareHID=04 then b.WStoSnt
				when a.WareHID=05 then b.WStoRep
				when a.WareHID=06 then b.WStoRev
				when a.WareHID=07 then b.WStoMan
				when a.WareHID=08 then b.WStoAut
				when a.WareHID=09 then b.WRetDev
				when a.WareHID=10 then b.WRetSnv
				when a.WareHID=11 then b.WRetDec
				when a.WareHID=12 then b.WRetDes
				when a.WareHID=13 then b.WRetFal
				when a.WareHID=14 then b.WRetIng
				when a.WareHID=15 then b.WRetRdv
				when a.WareHID=16 then b.WRetSnt
				end
				From [sto].[WareHouses] a
				Left Outer Join [sto].[ProductBatchs] b
					On b.StockID=@StockID and b.ProductID=@ProductID
						and b.BatchID=@BatchID
				Where case 
					when a.WareHID=01 then b.WStoCon
					when a.WareHID=02 then b.WStoEti
					when a.WareHID=03 then b.WStoSer
					when a.WareHID=04 then b.WStoSnt
					when a.WareHID=05 then b.WStoRep
					when a.WareHID=06 then b.WStoRev
					when a.WareHID=07 then b.WStoMan
					when a.WareHID=08 then b.WStoAut
					when a.WareHID=09 then b.WRetDev
					when a.WareHID=10 then b.WRetSnv
					when a.WareHID=11 then b.WRetDec
					when a.WareHID=12 then b.WRetDes
					when a.WareHID=13 then b.WRetFal
					when a.WareHID=14 then b.WRetIng
					when a.WareHID=15 then b.WRetRdv
					when a.WareHID=16 then b.WRetSnt
					end>0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetWareHouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddCrudWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddCrudWareHouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdCrudWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdCrudWareHouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelCrudWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelCrudWareHouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActCrudWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActCrudWareHouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetCrudWareHouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetCrudWareHouses]
GO

Create Procedure [sto].[uspGetWareHouses]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select WareHID,Name,OrdNum
			From [sto].[WareHouses]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sto].[uspAddCrudWareHouses]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sto].[WareHouses]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sto].[uspUpdCrudWareHouses]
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
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sto].[WareHouses]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[WareHouses] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (WareHID int,Name varchar(50)) x
				Where a.WareHID=x.WareHID	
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

Create Procedure [sto].[uspDelCrudWareHouses] 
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
		Delete From [sto].[WareHouses]
			Where WareHID In (Select WareHID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (WareHID int))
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

Create Procedure [sto].[uspGetCrudWareHouses] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sto].[WareHouses]'
		Set @Columns='WareHID,name,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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