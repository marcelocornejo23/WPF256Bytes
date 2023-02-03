Create Or Alter Function [pro].[ufnGetDosageComps]
(
	@DosageID int
)
Returns @Query Table (DosageID int,DosageComp nvarchar(max))
As
Begin
	Declare @RetVal nvarchar(max)=''
	Select @RetVal=COALESCE(@RetVal + ',', '')+
		Right('000'+Convert(varchar(3),c.DosageID),3)
		From [pro].[DosageCompForms] a
		Left Outer Join [pro].[DosageComps] b On a.DosageCompID=b.DosageCompID
		Left Outer Join [pro].[DosageCompForms] c On b.DosageCompID=c.DosageCompID
		Where a.DosageID=@DosageID
	IF LEN(@RetVal)=0
		Set @RetVal=Right('000'+Convert(varchar(3),@DosageID),3)
	Else
		Set @RetVal=substring(@RetVal,2,len(@RetVal)-1)
	Insert Into @Query (DosageID,DosageComp) Values (@DosageID,@RetVal)
	Return
End
GO

Create Or Alter Procedure [pro].[uspGetDosageComps]
As
Begin
	Select *
		From [pro].[DosageComps]
		Where Enabled=1
End	
GO

Create Or Alter Procedure [pro].[uspGetDosageCompForms]
(
	@DosageCompID int,@UserLog varchar(20)
)
As
Begin
	Select a.DosageCompID,a.DosageID,
		DosageName=b.Name
		From [pro].[DosageCompForms] a
		Left Outer Join [alf].[DosageForms] b On a.DosageID=b.DosageID
		Where a.DosageCompID=@DosageCompID
End	
GO

Create Or Alter Procedure [pro].[uspGetDosageFormComps]
(
	@DosageID int,@UserLog varchar(20)
)
As
Begin
	Select c.DosageID,DosageName=d.Name
		From [pro].[DosageCompForms] a
		Left Outer Join [pro].[DosageComps] b On a.DosageCompID=b.DosageCompID
		Left Outer Join [pro].[DosageCompForms] c On b.DosageCompID=c.DosageCompID
		Left Outer Join [alf].[DosageForms] d On c.DosageID=d.DosageID
		Where a.DosageID=@DosageID and  c.DosageID<>@DosageID
End	
GO

Create Or Alter Procedure [pro].[uspUpdDosageCompForms]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DosageCompID int,@UserLog varchar(20)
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
			Delete y From [pro].[DosageCompForms] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (DosageID int) z
					On y.DosageCompID=@DosageCompID 
					and y.DosageID=z.DosageID
				Where DosageCompID=@DosageCompID and z.DosageID is null
			Insert Into [pro].[DosageCompForms]
				(DosageCompID,DosageID)
				Select @DosageCompID,x.DosageID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DosageID int) x
					Left Outer Join [pro].[DosageCompForms] y On @DosageCompID=y.DosageCompID
						and x.DosageID=y.DosageID 
					Where y.DosageID is null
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

Create Or Alter Procedure [pro].[uspActCrudDosageComps] 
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
		Update [pro].[DosageComps] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pro].[DosageComps]
			Where DosageCompID In (Select DosageCompID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DosageCompID int))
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

Create Or Alter Procedure [pro].[uspDelCrudDosageComps] 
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
		Delete From [pro].[DosageComps]
			Where DosageCompID In (Select DosageCompID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DosageCompID int))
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

Create Or Alter Procedure [pro].[uspGetCrudDosageComps] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[DosageComps]'
		Set @Columns='DosageCompID,name,active,enabled,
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

Create Or Alter Procedure [pro].[uspAddCrudDosageComps]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDosageForms varchar(100),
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
			Insert Into [pro].[DosageComps]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pro].[uspUpdDosageCompForms] @XmlPathDosageForms,@XmlEntity,@EntityID,@UserLog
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

Create Or Alter Procedure [pro].[uspUpdCrudDosageComps]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDosageForms varchar(100),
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
			Update [pro].[DosageComps]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[DosageComps] a,
					OpenXml (@iDoc,@XmlPath,2) 
					With (DosageCompID int,Name varchar(50),Active bit) x
				Where a.DosageCompID=x.DosageCompID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select DosageCompID
				From OpenXml (@iDoc,@XmlPath,2) With (DosageCompID int))
			Exec sp_xml_removedocument @iDoc
			Exec [pro].[uspUpdDosageCompForms] @XmlPathDosageForms,@XmlEntity,@EntityID,@UserLog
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
