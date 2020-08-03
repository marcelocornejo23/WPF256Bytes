IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudAdmDocSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudAdmDocSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudAdmDocSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudAdmDocSupp]
GO

Create Procedure [pur].[uspGetCrudAdmDocSupp] 
	(
		@EntityID int,@EntityTypeID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.AdmDocID,AdmDocName=isnull(b.Name,''),
				Active=0,DueDate=null
				From [pur].[AdmDocTypes] a
				Left Outer Join [gen].[AdmDocs] b On a.AdmDocID=b.AdmDocID
				Group By a.AdmDocID,b.Name
		Else 
			Select a.SupplierID,b.AdmDocID,AdmDocName=isnull(c.Name,''),
				d.Active,d.DueDate
				From [pur].[Suppliers] a
				Left Outer Join [pur].[AdmDocTypes] b On b.SuppTypeID=@EntityTypeID
				Left Outer Join [gen].[AdmDocs] c On b.AdmDocID=c.AdmDocID
				Left Outer Join [pur].[AdmDocSupp] d On a.SupplierID=d.SupplierID
					and b.AdmDocID=d.AdmDocID
				Where a.SupplierID=@EntityID and b.AdmDocID is not null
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

Create Procedure [pur].[uspUpdCrudAdmDocSupp]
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
			Delete From [pur].[AdmDocSupp]
				Where SupplierID=@EntityID and AdmDocID Not In
					(Select AdmDocID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID int)) 
			Update [pur].[AdmDocSupp]
				Set Active=x.Active,DueDate=x.DueDate
				From [pur].[AdmDocSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						DueDate smalldatetime) x
				Where a.SupplierID=@EntityID and a.AdmDocID=x.AdmDocID
			Insert Into [pur].[AdmDocSupp]
				(SupplierID,AdmDocID,Active,DueDate)
				Select @EntityID,x.AdmDocID,x.Active,x.DueDate
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID int,Active bit,
						DueDate smalldatetime) x
					Left Outer Join [pur].[AdmDocSupp] y On 
						@EntityID=y.SupplierID and x.AdmDocID=y.AdmDocID
					Where y.SupplierID Is Null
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
