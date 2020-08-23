IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'WareHouses' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[WareHouses]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Warehouses' AND TABLE_SCHEMA = 'sto')
    DROP TABLE  [sto].[Warehouses]
GO

CREATE TABLE [sto].[Warehouses](
	[WarehID] [sto].[WarehID] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[ColName] [char] (7) NOT NULL,
	[OrdNum] [tinyint] NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_sto.Warehouses] PRIMARY KEY CLUSTERED 
([WareHID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Warehouses_ColName] UNIQUE NONCLUSTERED 
(	[ColName] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_sto.Warehouses] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [sto].[Warehouses] ADD CONSTRAINT [DF_Warehouses_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetWareHousesStock]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetWareHousesStock]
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetWarehousesStock]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetWarehousesStock]
GO

Create Procedure [sto].[uspGetWarehousesStock]
	(
		@SearchText varchar(100),@SearchByID bit,
		@StockID int,@ProductID int,@BatchID int,
		@UserLog varchar(20)
	)
As
-- Exec [sto].[uspGetWarehousesStock] '4',1,0,0,0,'marcelo'
-- Exec [sto].[uspGetWarehousesStock] '',0,1,3195,2010,'marcelo'
Begin
	Begin Try
		If @SearchByID=1
			Select a.WarehID,a.Name,a.OrdNum,QtyDisp=case 
				when a.WarehID=01 then b.WStoCon
				when a.WarehID=02 then b.WStoEti
				when a.WarehID=03 then b.WStoSer
				when a.WarehID=04 then b.WStoSnt
				when a.WarehID=05 then b.WStoRep
				when a.WarehID=06 then b.WStoRev
				when a.WarehID=07 then b.WStoMan
				when a.WarehID=08 then b.WStoAut
				when a.WarehID=09 then b.WRetDev
				when a.WarehID=10 then b.WRetSnv
				when a.WarehID=11 then b.WRetDec
				when a.WarehID=12 then b.WRetDes
				when a.WarehID=13 then b.WRetFal
				when a.WarehID=14 then b.WRetIng
				when a.WarehID=15 then b.WRetRdv
				when a.WarehID=16 then b.WRetSnt
				end
				From [sto].[Warehouses] a
				Left Outer Join [sto].[ProductBatchs] b
					On b.StockID=@StockID and b.ProductID=@ProductID
						and b.BatchID=@BatchID
				Where WarehID=Convert(int,@SearchText)
		Else
			Select a.WarehID,a.Name,a.OrdNum,QtyDisp=case 
				when a.WarehID=01 then b.WStoCon
				when a.WarehID=02 then b.WStoEti
				when a.WarehID=03 then b.WStoSer
				when a.WarehID=04 then b.WStoSnt
				when a.WarehID=05 then b.WStoRep
				when a.WarehID=06 then b.WStoRev
				when a.WarehID=07 then b.WStoMan
				when a.WarehID=08 then b.WStoAut
				when a.WarehID=09 then b.WRetDev
				when a.WarehID=10 then b.WRetSnv
				when a.WarehID=11 then b.WRetDec
				when a.WarehID=12 then b.WRetDes
				when a.WarehID=13 then b.WRetFal
				when a.WarehID=14 then b.WRetIng
				when a.WarehID=15 then b.WRetRdv
				when a.WarehID=16 then b.WRetSnt
				end
				From [sto].[Warehouses] a
				Left Outer Join [sto].[ProductBatchs] b
					On b.StockID=@StockID and b.ProductID=@ProductID
						and b.BatchID=@BatchID
				Where case 
					when a.WarehID=01 then b.WStoCon
					when a.WarehID=02 then b.WStoEti
					when a.WarehID=03 then b.WStoSer
					when a.WarehID=04 then b.WStoSnt
					when a.WarehID=05 then b.WStoRep
					when a.WarehID=06 then b.WStoRev
					when a.WarehID=07 then b.WStoMan
					when a.WarehID=08 then b.WStoAut
					when a.WarehID=09 then b.WRetDev
					when a.WarehID=10 then b.WRetSnv
					when a.WarehID=11 then b.WRetDec
					when a.WarehID=12 then b.WRetDes
					when a.WarehID=13 then b.WRetFal
					when a.WarehID=14 then b.WRetIng
					when a.WarehID=15 then b.WRetRdv
					when a.WarehID=16 then b.WRetSnt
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
	OBJECT_ID(N'[sto].[uspGetWarehouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetWarehouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddCrudWarehouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddCrudWarehouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdCrudWarehouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdCrudWarehouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelCrudWarehouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelCrudWarehouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActCrudWarehouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActCrudWarehouses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetCrudWarehouses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetCrudWarehouses]
GO

Create Procedure [sto].[uspGetWarehouses]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select WarehID,Name,OrdNum
			From [sto].[Warehouses]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sto].[uspAddCrudWarehouses]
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
			Insert Into [sto].[Warehouses]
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

Create Procedure [sto].[uspUpdCrudWarehouses]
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
			Update [sto].[Warehouses]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[Warehouses] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (WarehID int,Name varchar(50)) x
				Where a.WarehID=x.WarehID	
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

Create Procedure [sto].[uspDelCrudWarehouses] 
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
		Delete From [sto].[Warehouses]
			Where WarehID In (Select WarehID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (WarehID int))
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

Create Procedure [sto].[uspGetCrudWarehouses] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sto].[Warehouses]'
		Set @Columns='WarehID,name,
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


Delete From [sto].[WareHouses]
If @@ROWCOUNT>0
	DBCC CHECKIDENT ('[sto].[WareHouses]', RESEED, 0);
Set Identity_Insert [sto].[WareHouses] On
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (01,'CONTROL INGRESOS','WStoCon',12)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (02,'ETIQUETADO','WStoEti',13)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (03,'SERIALIZACION','WStoSer',14)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (04,'SNT INGRESOS','WStoSnt',3)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (05,'REPOSICION','WStoRep',6)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (06,'REVISION','WStoRev',7)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (07,'DISTRIBUCION','WStoMan',1)
--Insert Into [sto].[WareHouses]
--	(WareHID,Name,ColName,OrdNum) values (08,'AUTOMATICO','WStoAut',2)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (09,'DEV.VENTAS','WRetDev',5)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (10,'SNT.DEV.VTAS','WRetSnv',10)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (11,'DEV.COMPRAS','WRetDec',4)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (12,'DESTRUCCION','WRetDes',8)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (13,'FALTANTES','WRetFal',9)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (14,'INGRESOS RETENIDOS','WRetIng',15)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (15,'DEV.VTA. RECHAZADOS','WRetRdv',16)
Insert Into [sto].[WareHouses]
	(WareHID,Name,ColName,OrdNum) values (16,'SNT RECHAZADOS','WRetSnt',11)
Set Identity_Insert [sto].[WareHouses] Off
GO
