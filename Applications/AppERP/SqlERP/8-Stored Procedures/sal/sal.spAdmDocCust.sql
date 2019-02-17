IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudAdmDocCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudAdmDocCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudAdmDocCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudAdmDocCust]
GO

Create Procedure [sal].[uspGetCrudAdmDocCust] 
	(
		@EntityID int,@EntityTypeID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.AdmDocID,AdmDocName=isnull(b.Name,''),
				Active=0,ExpDate=null
				From [sal].[AdmDocTypes] a
				Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
				Group By a.AdmDocID,b.Name
		Else 
			Select CustomerID=@EntityID,b.AdmDocID,AdmDocName=isnull(c.Name,''),
				Active=isnull(d.Active,0),d.ExpDate
				From [sal].[Customers] a
				Left Join [sal].[AdmDocTypes] b On b.CustTypeID=@EntityTypeID
				Right Outer Join [gen].[AdmDocs] c On b.AdmDocID=c.AdmDocID
				Left Outer Join [sal].[AdmDocCust] d On a.CustomerID=d.CustomerID
					and b.AdmDocID=d.AdmDocID
				Where a.CustomerID=@EntityID and b.AdmDocID is not null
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

Create Procedure [sal].[uspUpdCrudAdmDocCust]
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
			Delete From [sal].[AdmDocCust]
				Where CustomerID=@EntityID and AdmDocID Not In
					(Select AdmDocID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID int)) 
			Update [sal].[AdmDocCust]
				Set Active=x.Active,ExpDate=x.ExpDate
				From [sal].[AdmDocCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						ExpDate smalldatetime) x
				Where a.CustomerID=@EntityID and a.AdmDocID=x.AdmDocID
			Insert Into [sal].[AdmDocCust]
				(CustomerID,AdmDocID,Active,ExpDate)
				Select @EntityID,x.AdmDocID,x.Active,x.ExpDate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						ExpDate smalldatetime) x
					Left Outer Join [sal].[AdmDocCust] y On 
						@EntityID=y.CustomerID and x.AdmDocID=y.AdmDocID
					Where y.CustomerID Is Null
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
