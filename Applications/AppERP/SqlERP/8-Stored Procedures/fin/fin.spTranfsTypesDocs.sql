Create or Alter Procedure [fin].[uspGetCrudTransfTypesDocs] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select TTypeID=0,a.DocTyp,DocTypName=a.Name,Active=0
				From [gen].[AppDocs] a
				Where a.DocTyp In ('CB','IV','OP','PG','RE','TB','TC')		
		Else
			Select TTypeID=@EntityID,a.DocTyp,DocTypName=a.Name,
				Active=case when b.TTypeID is null then 0 else 1 end
				From [gen].[AppDocs] a
				Left Outer Join [fin].[TransfTypesDocs] b On a.DocTyp=b.DocTyp
					and b.TTypeID=@EntityID
				Where a.DocTyp In ('CB','IV','OP','PG','RE','TB','TC')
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

Create or Alter Procedure [fin].[uspUpdCrudTransfTypesDocs]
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
			Delete a From [fin].[TransfTypesDocs] a
			Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
				With (TTypeID int,DocTyp char(2),Active bit) b On a.TTypeID=b.TTypeID
				Where b.Active=0
			Insert [fin].[TransfTypesDocs]
				(TTypeID,DocTyp)
				Select a.TTypeID,a.DocTyp
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TTypeID int,DocTyp char(2),Active bit) a
					Left Outer Join [fin].[TransfTypesDocs] b On a.TTypeID=b.TTypeID
						and a.DocTyp=b.DocTyp
					Where Active=1 and b.DocTyp is null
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
