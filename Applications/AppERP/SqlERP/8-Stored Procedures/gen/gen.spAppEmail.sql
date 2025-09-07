IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetDocsAppEmails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetDocsAppEmails]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdDocsAppEmails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdDocsAppEmails]
GO

Create or Alter Procedure [gen].[uspGetDocsAppEmails] 
(
	@DocTyp char(2),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.InfTyp,a.DocTyp,a.EntityID,
			a.Email,a.Active
			From [gen].[AppEmails] a
			Where a.DocTyp=@DocTyp
				and a.EntityID=@EntityID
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

Create or Alter Procedure [gen].[uspUpdDocsAppEmails]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathEmails varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @InfTyp char(1),@DocTyp char(2),@EntityID int
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Select Top 1 @InfTyp=InfTyp,@DocTyp=DocTyp,@EntityID=EntityID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (InfTyp char(1),DocTyp char(2),EntityID int)
			Delete a From [gen].[AppEmails] a
			Left Outer Join OpenXml (@iDoc,@XmlPathEmails,2) 
				With (Email varchar(200)) b On a.InfTyp=@InfTyp
					and a.DocTyp=@DocTyp and a.EntityID=@EntityID
					and a.Email=b.Email
				Where b.Email is null
			Update [gen].[AppEmails]
				Set Email=x.Email,Active=x.Active,
					UpdUser=@UserLog,UpdDate=getdate()
				From [gen].[AppEmails] a,
				(Select Email=Email,Active=Active
					From OpenXml (@iDoc,@XmlPathEmails,2) 
					With (Email varchar(200),Active bit)) x
				Where a.InfTyp=@InfTyp and a.DocTyp=@DocTyp
					and a.EntityID=@EntityID and a.Email=x.Email
			Insert Into [gen].[AppEmails]
				(InfTyp,DocTyp,EntityID,Email,Active,UpdUser)
				Select @InfTyp,@DocTyp,@EntityID,x.Email,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPathEmails,2) 
					With (Email varchar(200),Active bit) x
					Left Outer Join [gen].[AppEmails] y On @InfTyp=y.InfTyp
						and @DocTyp=y.DocTyp and @EntityID=y.EntityID
						and x.Email=y.Email
					Where x.Email<>'' and y.Email Is Null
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

