IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudLaboratoriesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudLaboratoriesSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudLaboratoriesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudLaboratoriesSupp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetLaboratoriesSupp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetLaboratoriesSupp]
GO

Create Or Alter Procedure [pur].[uspGetLaboratoriesSupp] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select SupplierID=0,a.LaboratoryID,a.Name,a.Active,SuppPayID=0
				From [alf].[Laboratories] a
		Else
			Select a.SupplierID,a.LaboratoryID,Name=isnull(b.Name,''),a.Active,a.SuppPayID
				From [pur].[LaboratoriesSupp] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Where a.SupplierID=@EntityID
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

Create Or Alter Procedure [pur].[uspGetCrudLaboratoriesSupp] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SupplierID,a.LaboratoryID,LaboratoryName=isnull(b.Name,''),
			a.Active,a.SuppPayID,SuppPayName=isnull(c.Name,'')
			From [pur].[LaboratoriesSupp] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [pur].[Suppliers] c On a.SuppPayID=c.SupplierID
			Where a.SupplierID=@EntityID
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

Create Or Alter Procedure [pur].[uspUpdCrudLaboratoriesSupp]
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
			Delete From [pur].[LaboratoriesSupp]
				Where SupplierID=@EntityID and LaboratoryID Not in
					(Select LaboratoryID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (LaboratoryID int)) 
			Update [pur].[LaboratoriesSupp]
				Set Active=x.Active,SuppPayID=x.SuppPayID,
					UpdUser=@UserLog,UpdDate=getdate()
				From [pur].[LaboratoriesSupp] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,Active bit,SuppPayID int) x
				Where a.SupplierID=@EntityID and a.LaboratoryID=x.LaboratoryID
			Insert Into [pur].[LaboratoriesSupp]
				(SupplierID,LaboratoryID,Active,SuppPayID,UpdUser)
				Select @EntityID,x.LaboratoryID,x.Active,x.SuppPayID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,LaboratoryID int,Active bit,SuppPayID int) x
					Left Outer Join [pur].[LaboratoriesSupp] y On 
						@EntityID=y.SupplierID and x.LaboratoryID=y.LaboratoryID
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
