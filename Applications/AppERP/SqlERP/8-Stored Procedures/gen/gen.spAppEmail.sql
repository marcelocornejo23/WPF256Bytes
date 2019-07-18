IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetDocsAppEmails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetDocsAppEmails]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdDocsAppEmails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdDocsAppEmails]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudAppEmails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudAppEmails]
GO
Create Procedure [gen].[uspGetDocsAppEmails] 
(
	@InfTyp char(1),@DocTyp char(2),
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
			Where a.InfTyp=@InfTyp
				and a.DocTyp=@DocTyp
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

Create Procedure [gen].[uspUpdDocsAppEmails]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete a From [gen].[AppEmails] a
			Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
				With (InfTyp char(1),DocTyp char(2),
					EntityID int,Email varchar(200)) b On a.InfTyp=b.InfTyp
					and a.DocTyp=b.DocTyp and a.EntityID=b.EntityID
					and a.Email=b.Email
				Where b.Email is null
			Update [gen].[AppEmails]
				Set Email=x.Email,Active=x.Active,
					UpdUser=@UserLog,UpdDate=getdate()
				From [gen].[AppEmails] a,
				(Select InfTyp,DocTyp,EntityID,Email,Active
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InfTyp char(1),DocTyp char(2),
						EntityID int,Email varchar(200),Active bit)) x
				Where a.InfTyp=x.InfTyp and a.DocTyp=x.DocTyp
					and a.EntityID=x.EntityID and a.Email=x.Email
			Insert Into [gen].[AppEmail]
				(InfTyp,DocTyp,EntityID,Email,Active)
				Select x.InfTyp,x.DocTyp,x.EntityID,x.Email,x.Active
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InfTyp char(1),DocTyp char(2),
						EntityID int,Email varchar(200),Active bit) x
					Left Outer Join [gen].[AppEmails] y On x.InfTyp=y.InfTyp
						and x.DocTyp=y.DocTyp and x.EntityID=y.EntityID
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
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspGetCrudAppEmails] 
(
	@EntityType char(1),@EntityID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select InfTyp='D',a.DocTyp,InfName=a.Name,
			EntityID=@EntityID,Email=isnull(b.Email,''),
			Active=isnull(b.Active,1)
			From [gen].[AppDocs] a
			Left Outer Join [gen].[AppEmails] b On InfTyp='D'
				and a.DocTyp=b.DocTyp and b.EntityID=@EntityID
			Where a.SendEmail=1 and case 
				when @EntityType='C' and a.DocType='DEUDORES' then 1
				when @EntityType='C' and a.DocType='VENTAS' then 1
				when @EntityType='P' and a.DocType='ACREEDORES' then 1
				when @EntityType='P' and a.DocType='COMPRAS' then 1
				else 0 end=1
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

