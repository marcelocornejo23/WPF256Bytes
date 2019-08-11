IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudStdCausesDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudStdCausesDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudStdCausesDocs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudStdCausesDocs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspAddCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspAddCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspDelCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspDelCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspActCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspActCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudStdCauses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetStdCauses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetStdCauses]
GO

Create Procedure [gen].[uspGetCrudStdCausesDocs] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select StdCauseID=0,a.DocTyp,a.Name,a.DocType,
				StdD=null,StdR=null,StdP=null,StdC=null,StdA=null
				From [gen].[AppDocs] a
		Else
			Select StdCauseID=@EntityID,a.DocTyp,a.Name,a.DocType,
				b.StdD,b.StdR,b.StdP,b.StdC,b.StdA
				From [gen].[AppDocs] a
				Left Outer Join [gen].[StdCauseDocs] b On a.DocTyp=b.DocTyp
					and b.StdCauseID=@EntityID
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

Create Procedure [gen].[uspUpdCrudStdCausesDocs]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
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
			Update [gen].[StdCauseDocs]
				Set StdD=x.StdD,StdR=x.StdR,StdP=x.StdP,StdC=x.StdC,StdA=x.StdA,
					UpdUser=@UserLog,UpdDate=getdate()
				From [gen].[StdCauseDocs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),StdD bit,StdR bit,StdP bit,StdC bit,StdA bit) x
				Where a.StdCauseID=@EntityID and a.DocTyp=x.DocTyp
			Insert Into [gen].[StdCauseDocs]
				(StdCauseID,DocTyp,StdD,StdR,StdP,StdC,StdA,UpdUser)
				Select @EntityID,x.DocTyp,x.StdD,x.StdR,x.StdP,x.StdC,x.StdA,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),StdD bit,StdR bit,StdP bit,StdC bit,StdA bit) x
					Left Outer Join[gen].[StdCauseDocs]y On 
						@EntityID=y.StdCauseID and x.DocTyp=y.DocTyp
					Where y.DocTyp Is Null and
						(x.StdD is not null
							or x.StdR is not null or x.StdP is not null
							or x.StdC is not null or x.StdA is not null)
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


Create Procedure [gen].[uspGetStdCauses]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select StdCauseID,Name,Active
			From [gen].[StdCauses]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [gen].[uspAddCrudStdCauses]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathStdCauseDocs varchar(100),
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
			Insert Into [gen].[StdCauses]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(40),Active bit)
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

Create Procedure [gen].[uspUpdCrudStdCauses]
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
			Update [gen].[StdCauses]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[StdCauses] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (StdCauseID int,Name char(40),Active bit) x
				Where a.StdCauseID=x.StdCauseID	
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

Create Procedure [gen].[uspDelCrudStdCauses] 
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
		Delete From [gen].[StdCauses]
			Where StdCauseID In (Select StdCauseID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (StdCauseID int))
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

Create Procedure [gen].[uspActCrudStdCauses] 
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
		Update [gen].[StdCauses] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [gen].[StdCauses]
			Where StdCauseID In (Select StdCauseID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (StdCauseID int))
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

Create Procedure [gen].[uspGetCrudStdCauses] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[gen].[StdCauses]'
		Set @Columns='StdCauseID,name,active,enabled,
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
