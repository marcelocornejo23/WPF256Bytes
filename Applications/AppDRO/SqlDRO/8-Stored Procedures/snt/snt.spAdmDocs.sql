Create Or Alter Procedure [snt].[uspGetCrudAdmDocs] 
(
	@EntityID int,@EntityTypeID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select AgentID=0,a.AdmDocID,AdmDocName=isnull(b.Name,''),
				Active=0,DueDate=null
				From [snt].[AdmDocTypes] a
				Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
				Group By a.AdmDocID,b.Name
		Else 
			Select a.AgentID,b.AdmDocID,AdmDocName=isnull(c.Name,''),
				d.Active,d.DueDate
				From [snt].[Agents] a
				Left Outer Join [snt].[AdmDocTypes] b On b.ATypeID=@EntityTypeID
				Left Outer Join [gen].[AdmDocs] c On b.AdmDocID=c.AdmDocID
				Left Outer Join [snt].[AdmDocs] d On a.AgentID=d.AgentID
					and b.AdmDocID=d.AdmDocID
				Where a.AgentID=@EntityID and b.AdmDocID is not null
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

Create Or Alter Procedure [snt].[uspUpdCrudAdmDocs]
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
			Delete From [snt].[AdmDocs]
				Where AgentID=@EntityID and AdmDocID Not In
					(Select AdmDocID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID int)) 
			Update [snt].[AdmDocs]
				Set Active=x.Active,DueDate=x.DueDate
				From [snt].[AdmDocs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						DueDate smalldatetime) x
				Where a.AgentID=@EntityID and a.AdmDocID=x.AdmDocID
			Insert Into [snt].[AdmDocs]
				(AgentID,AdmDocID,Active,DueDate)
				Select @EntityID,x.AdmDocID,x.Active,x.DueDate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						DueDate smalldatetime) x
					Left Outer Join [snt].[AdmDocs] y On 
						@EntityID=y.AgentID and x.AdmDocID=y.AdmDocID
					Where y.AgentID Is Null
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
