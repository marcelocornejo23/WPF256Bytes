IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspUpdCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspUpdCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetLaboratories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddCrudLaboratories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspUpdCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspUpdCrudLaboratories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspDelCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspDelCrudLaboratories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspActCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspActCrudLaboratories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetCrudLaboratories]
GO

Create Procedure [alf].[uspGetCrudPriceList] 
	(
		@EntityID int
	)
As
Begin
	Select a.PListID,a.Name,a.Active,a.ProcFile,
		a.LaboratoryID,LTypeName=isnull(b.Name,'')
		From [pur].[PriceList] a
		Left Outer Join [pur].[ListTypes] b On a.LTypeID=b.LTypeID
		Where a.LaboratoryID=@EntityID
End
GO

Create Procedure [alf].[uspUpdCrudPriceList]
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
			Update [pur].[PriceList]
				Set Active=x.Active
				From [pur].[PriceList] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PListID int,Active bit) x
				Where a.LaboratoryID=@EntityID and a.PListID=x.PListID
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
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


Create Procedure [alf].[uspGetLaboratories]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select LaboratoryID,Name,Active
			From [alf].[Laboratories]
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

Create Procedure [alf].[uspAddCrudLaboratories]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),@XmlPathPriceList varchar(50),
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
			Insert Into [alf].[Laboratories]
				(Name,Active,SupplierID,SuppInvID,CreUser)
				Select Name,Active,SupplierID,SuppInvID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,
					SupplierID int,SuppInvID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [alf].[uspUpdCrudPriceList] @XmlPathPriceList,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [alf].[uspUpdCrudLaboratories]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),@XmlPathPriceList varchar(50),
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
			Update [alf].[Laboratories]
				Set Name=x.Name,Active=x.Active,
					SupplierID=x.SupplierID,SuppInvID=x.SuppInvID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[Laboratories] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,Active bit,Name varchar(50),
					SupplierID int,SuppInvID int) x
				Where a.LaboratoryID=x.LaboratoryID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select LaboratoryID 
				From OpenXml (@iDoc,@XmlPath,2) With (LaboratoryID int))
			Exec sp_xml_removedocument @iDoc
			Exec [alf].[uspUpdCrudPriceList] @XmlPathPriceList,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [alf].[uspDelCrudLaboratories] 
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
		Delete From [alf].[Laboratories]
			Where LaboratoryID In (Select LaboratoryID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (LaboratoryID int))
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

Create Procedure [alf].[uspActCrudLaboratories] 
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
		Update [alf].[Laboratories]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [alf].[Laboratories]
			Where LaboratoryID In (Select LaboratoryID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (LaboratoryID int))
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

Create Procedure [alf].[uspGetCrudLaboratories] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[Laboratories]'
		Set @Columns='LaboratoryID,name,active,enabled,supplierid,suppinvid,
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

