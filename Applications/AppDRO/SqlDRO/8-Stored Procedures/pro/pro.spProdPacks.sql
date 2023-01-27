IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProdPacks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProdPacks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudProdPacks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudProdPacks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudProdPacks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudProdPacks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProdPacks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProdPacks]
GO

Create Or Alter Procedure [pro].[uspGetProdPacks]
As
Begin
	Select *
		From [pro].[vProdPacks]
		Where Enabled=1
End	
GO

Create Or Alter Procedure [pro].[uspDelCrudProdPacks] 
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
		Delete From [pro].[ProdPacks]
			Where PackID In (Select PackID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PackID int))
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

Create Or Alter Procedure [pro].[uspGetProdPacksSeries]
(
	@PackID int,@UserLog varchar(20)
)
As
Begin
	Select a.PackID,a.SerialID,
		TraceCode=isnull(b.TraceCode,''),
		LabelCode=isnull(b.LabelCode,''),
		SerieLength=isnull(b.SerieLength,0),
		BatchLength=isnull(b.BatchLength,0),
		UnitItem=isnull(b.UnitItem,0)
		From [pro].[ProdPackSerials] a
		Left Outer Join [pro].[vProdSeriall] b On a.SerialID=b.SerialID
		Where a.PackID=@PackID
End	
GO

Create Or Alter Procedure [pro].[uspSpeCrudProdPacks] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@Cancel bit,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pro].[ProdPacks] 
			Set Cancel=@Cancel,
				Active=case when @Cancel=1 and Active=1 then 0 else Active end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pro].[ProdPacks]
			Where PackID In (Select PackID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PackID int))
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

Create Or Alter Procedure [pro].[uspGetCrudProdPacks] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[vProdPacks]'
		Set @Columns='PackID,productid,ProductName,Detail,laboratoryname,
			batchid,batchname,vtodate,active,enabled,cancel,
			labelcode,stockid,stockname,WarehID,warehname,unitpack,
			creuser,credate,upduser,upddate' 
		Declare @Index int=0
		Set @Index=CharIndex('labelcode',Lower(@Condition))
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'PackID In (Select PackID From '+
				'[pro].[vProdPackSerials] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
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
