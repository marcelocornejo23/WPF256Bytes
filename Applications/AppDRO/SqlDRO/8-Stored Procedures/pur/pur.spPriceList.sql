IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetPriceListCols]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetPriceListCols]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetListTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetListTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudPriceListColumns]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudPriceListColumns]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsPriceListLab]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsPriceListLab]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudPriceListColumns]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudPriceListColumns]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudPriceList]
GO

Create Or Alter Procedure [pur].[uspGetPriceListCols]
As
Begin
	Select ColID,Name,Descrip,ColWid,ColOrd
		From [pur].[PriceListCols]
End	
GO

Create Or Alter Procedure [pur].[uspGetListTypes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select LTypeID,Name
			From [pur].[ListTypes]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [pur].[uspGetPriceList]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PListID,Name,Active,ProcFile,LTypeID,CostID
			From [pur].[PriceList]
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

Create Or Alter Procedure [pur].[uspGetCrudPriceListColumns] 
	(
		@EntityID int
	)
As
Begin
	Select PListID=isnull(b.PListID,0),a.ColID,a.Name,a.Descrip,
		ColNro=isnull(b.ColNro,0),ColOrd=isnull(b.ColOrd,0)
		From [pur].[PriceListCols] a
		Left Outer Join [pur].[PriceListColumns] b On a.ColID=b.ColID
			and b.PListID=@EntityID
End
GO

Create Or Alter Procedure [pur].[uspGetDocsPriceListLab]
	(
		@LaboratoryID int
	)
As
Begin
	Select a.PListID,a.Name,a.Active,a.ProcFile,a.LTypeID,a.CostID,b.ColID,
		ColNro=ISNULL(c.ColNro,0),ColOrd=ISNULL(c.ColOrd,0)
		From [pur].[PriceList] a
		Left Outer Join [pur].[PriceListCols] b On b.ColID<>0
		Left Outer Join [pur].[PriceListColumns] c On a.PListID=c.PListID
			and b.ColID=c.ColID
		Where a.LaboratoryID=@LaboratoryID 
End	
GO

Create Or Alter Procedure [pur].[uspUpdCrudPriceListColumns]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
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
			Delete From [pur].[PriceListColumns] Where PListID=@EntityID
			Insert Into [pur].[PriceListColumns]
				(PListID,ColID,ColNro,ColOrd)
				Select @EntityID,ColID,ColNro,ColOrd
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ColID int,ColNro int,ColOrd int)
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [pur].[uspAddCrudPriceList]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPriceListColumns varchar(50),@UserLog varchar(20),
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
			Insert Into [pur].[PriceList]
				(Name,Active,ProcFile,LaboratoryID,LTypeID,CostID,Formula,CreUser)
				Select Name,Active,ProcFile,LaboratoryID,LTypeID,CostID,Formula,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,ProcFile bit,
						LaboratoryID int,LTypeID int,CostID int,Formula varchar(250))
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudPriceListColumns] @XmlPathPriceListColumns,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [pur].[uspUpdCrudPriceList]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPriceListColumns varchar(50),@UserLog varchar(20)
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
			Update [pur].[PriceList]
				Set Name=x.Name,Active=x.Active,ProcFile=x.ProcFile,
					LaboratoryID=x.LaboratoryID,Formula=x.Formula,
					CostID=x.CostID,LTypeID=x.LTypeID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[PriceList] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PListID int,Name char(30),Active bit,
						ProcFile bit,LaboratoryID int,
						LTypeID int,CostID int,Formula varchar(250)) x
				Where a.PListID=x.PListID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select PListID 
				From OpenXml (@iDoc,@XmlPath,2) With (PListID int))
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudPriceListColumns] @XmlPathPriceListColumns,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [pur].[uspDelCrudPriceList] 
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
		Delete From [pur].[PriceList]
			Where PListID In (Select PListID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PListID int))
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

Create Or Alter Procedure [pur].[uspActCrudPriceList] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pur].[PriceList] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[PriceList]
			Where PListID In (Select PListID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PListID int))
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

Create Or Alter Procedure [pur].[uspGetCrudPriceList] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vPriceList]'
		Set @Columns='PListID,name,active,enabled,procfile,formula,
			laboratoryid,laboratoryname,ltypeid,ltypename,costid,costname,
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