IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdCrudEmailsSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdCrudEmailsSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetCrudEmailsSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetCrudEmailsSupp]
GO

Create or Alter Procedure [gen].[uspGetCrudEmailsSupp] 
(
	@EntityID int,@UserLog varchar(20)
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
			Where a.EmailAfterInsert=1 and case 
				when a.DocType='ACREEDORES' then 1
				when a.DocType='COMPRAS' then 1
				else 0 end=1
		Union
		Select InfTyp='I',a.DocTyp,InfName=a.Name,
			EntityID=@EntityID,Email=isnull(b.Email,''),
			Active=isnull(b.Active,1)
			From [gen].[AppInfs] a
			Left Outer Join [gen].[AppEmails] b On InfTyp='I'
				and a.DocTyp=b.DocTyp and b.EntityID=@EntityID
			Where a.SendEmail=1 and case 
				when a.DocType='ACREEDORES' then 1
				when a.DocType='COMPRAS' then 1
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

Create Procedure [gen].[uspUpdCrudEmailsSupp]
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
			Delete a From [gen].[AppEmails] a,
				(Select y.EntityID,y.InfTyp,y.DocTyp,y.Email
					From [gen].[AppEmails] y
					Left Outer Join OpenXml (@iDoc,@XmlPath,2)
						With (InfTyp char(1),DocTyp char(2),
							Email varchar(200)) x
					On y.EntityID=@EntityID 
						and y.InfTyp=x.InfTyp
						and y.DocTyp=x.DocTyp
						and y.Email=x.Email
					Where y.EntityID=@EntityID
						and x.Email Is Null) b
				Where a.EntityID=b.EntityID
					and a.InfTyp=b.InfTyp
					and a.DocTyp=b.DocTyp
					and a.Email=b.Email

			Update [gen].[AppEmails] 
				Set Active=b.Active,UpdUser=@UserLog,UpdDate=getdate()
				From [gen].[AppEmails] a,
				(Select y.EntityID,y.InfTyp,y.DocTyp,y.Email,y.Active
					From [gen].[AppEmails] y
					Left Outer Join OpenXml (@iDoc,@XmlPath,2)
						With (InfTyp char(1),DocTyp char(2),
							Email varchar(200),Active bit) x
					On y.EntityID=@EntityID 
						and y.InfTyp=x.InfTyp
						and y.DocTyp=x.DocTyp
						and y.Email=x.Email
					Where y.EntityID=@EntityID
						and x.Email Is Null) b
				Where a.EntityID=b.EntityID
					and a.InfTyp=b.InfTyp
					and a.DocTyp=b.DocTyp
					and a.Email=b.Email

			Insert Into [gen].[AppEmails] 
				(InfTyp,DocTyp,EntityID,Email,Active,UpdUser)
				Select x.InfTyp,x.DocTyp,@EntityID,x.Email,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
						With (InfTyp char(1),DocTyp char(2),
							Email varchar(200),Active bit) x
					Left Outer Join [gen].[AppEmails] y On 
						y.EntityID=@EntityID
						and x.InfTyp=y.InfTyp
						and x.DocTyp=y.DocTyp
						and x.Email=y.Email
					Where y.Email Is Null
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
