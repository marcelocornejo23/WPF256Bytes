Create Or Alter Procedure [pur].[uspGetLabPriceListCols]
As
Begin
	Select ColID,Name,Descrip,ColWid,ColOrd
		From [pur].[LabPriceListCols]
End	
GO

Create Or Alter Procedure [pur].[uspGetLabListTypes]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select LTypeID,Name
			From [pur].[LabListTypes]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [pur].[uspGetLabPriceList]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select LListID,Name,Active,ProcFile,LTypeID,PListID
			From [pur].[LabPriceList]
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

Create Or Alter Procedure [pur].[uspGetCrudLabPriceListColumns] 
(
	@EntityID int
)
As
Begin
	Select LListID=isnull(b.LListID,0),a.ColID,a.Name,a.Descrip,
		ColNro=isnull(b.ColNro,0),ColOrd=isnull(b.ColOrd,0),
		LabName=isnull(b.LabName,''),Note=isnull(b.Note,'')
		From [pur].[LabPriceListCols] a
		Left Outer Join [pur].[LabPriceListColumns] b On a.ColID=b.ColID
			and b.LListID=@EntityID
End
GO

Create Or Alter Procedure [pur].[uspGetDocsLabPriceListLab]
(
	@LaboratoryID int,@LListID int
)
As
Begin
	Select a.LListID,a.Name,a.Active,a.ProcFile,a.LTypeID,
		a.Formula,LListNote=a.Note,a.PListID,b.ColID,
		ColNro=ISNULL(c.ColNro,0),ColOrd=ISNULL(c.ColOrd,0),
		LabName=isnull(c.LabName,''),Note=isnull(c.Note,'')
		From [pur].[LabPriceList] a
		Left Outer Join [pur].[LabPriceListCols] b On b.ColID<>0
		Left Outer Join [pur].[LabPriceListColumns] c On a.LListID=c.LListID
			and b.ColID=c.ColID
		Where a.LaboratoryID=@LaboratoryID 
			and (@LListID=0 or @LListID=a.LListID)
End	
GO

Create Or Alter Procedure [pur].[uspUpdCrudLabPriceListColumns]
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
			Delete From [pur].[LabPriceListColumns] Where LListID=@EntityID
			Insert Into [pur].[LabPriceListColumns]
				(LListID,ColID,ColNro,ColOrd,LabName,Note)
				Select @EntityID,ColID,ColNro,ColOrd,LabName,Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ColID int,ColNro int,ColOrd int,
						LabName varchar(50),Note varchar(250))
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

Create Or Alter Procedure [pur].[uspAddCrudLabPriceList]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathLabPriceListColumns varchar(50),@UserLog varchar(20),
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
			Insert Into [pur].[LabPriceList]
				(Name,Active,ProcFile,LaboratoryID,LTypeID,PListID,Formula,Note,CreUser)
				Select Name,Active,ProcFile,LaboratoryID,LTypeID,PListID,Formula,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,ProcFile bit,
						LaboratoryID int,LTypeID int,PListID int,
						Formula varchar(250),Note varchar(250))
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudLabPriceListColumns] @XmlPathLabPriceListColumns,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [pur].[uspUpdCrudLabPriceList]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathLabPriceListColumns varchar(50),@UserLog varchar(20)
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
			Update [pur].[LabPriceList]
				Set Name=x.Name,Active=x.Active,ProcFile=x.ProcFile,
					LaboratoryID=x.LaboratoryID,Formula=x.Formula,
					PListID=x.PListID,LTypeID=x.LTypeID,
					Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[LabPriceList] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LListID int,Name char(30),Active bit,
						ProcFile bit,LaboratoryID int,
						LTypeID int,PListID int,
						Formula varchar(250),Note varchar(250)) x
				Where a.LListID=x.LListID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select LListID 
				From OpenXml (@iDoc,@XmlPath,2) With (LListID int))
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdCrudLabPriceListColumns] @XmlPathLabPriceListColumns,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [pur].[uspGetCrudLabPriceList] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vLabPriceList]'
		Set @Columns='LListID,name,active,enabled,procfile,formula,note,
			laboratoryid,laboratoryname,ltypeid,ltypename,plistid,plistname,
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

Create Or Alter Procedure [pur].[uspDelCrudLabPriceList] 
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
		Delete From [pur].[LabPriceList]
			Where LListID In (Select LListID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (LListID int))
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

Create Or Alter Procedure [pur].[uspActCrudLabPriceList] 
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
		Update [pur].[LabPriceList] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[LabPriceList]
			Where LListID In (Select LListID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (LListID int))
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

