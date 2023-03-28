Create Or Alter Procedure [sal].[uspGetDocForms]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select DocFormID,Name,Active
			From [sal].[DocForms]
			Where Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacDocuments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacDocuments]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacDocuments]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacDocuments]
GO

Create Or Alter Procedure [sal].[uspGetCrudFacDocuments]
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1000),@Sql varchar(4000)
		Set @Source='[sal].[FacDocuments]'
		Set @Columns='FacDocID,name,doctypeid,notedoc,invcopies,invcopdif,
			upduser,upddate,creuser,credate,
			remcopies,remcopdif,finprice,docformid' 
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
GO

Create Or Alter Procedure [sal].[uspUpdCrudFacDocuments]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal int output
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
			Declare @EntityID int=(Select FacDocID
				From OpenXml (@iDoc,@XmlPath,2) With (FacDocID int))
			Select Top 1 @RetVal=y.FacDocID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (DocTypeID int,NoteDoc varchar(250),
					InvCopies tinyint,InvCopDif tinyint,
					RemCopies tinyint,RemCopDif tinyint,
					FinPrice bit,DocFormID int) x
				Left Outer Join [sal].[FacDocuments] y On x.DocTypeID=y.DocTypeID
					and x.NoteDoc=y.NoteDoc 
					and x.InvCopies=y.InvCopies	and x.InvCopDif=y.InvCopDif
					and x.RemCopies=y.RemCopies and x.RemCopDif=y.RemCopDif
					and x.FinPrice=y.FinPrice and x.DocFormID=y.DocFormID
			If @RetVal is null
				Begin
					If @EntityID>0 
						and (Select count(FacTypeID) From [sal].[FacTypes] Where FacDocID=@EntityID)<2
						and (Select count(FacTypeID) From [sal].[FacTypesEnt] Where FacDocID=@EntityID)<2
						Begin
							Update [sal].[FacDocuments]
								Set DocTypeID=x.DocTypeID,NoteDoc=x.NoteDoc,
									InvCopies=x.InvCopies,InvCopDif=x.InvCopDif,
									UpdUser=@UserLog,UpdDate=getdate(),
									RemCopies=x.RemCopies,RemCopDif=x.RemCopDif,
									FinPrice=x.FinPrice,DocFormID=x.DocFormID
								From [sal].[FacDocuments] y,
								(Select DocTypeID,NoteDoc,InvCopies,InvCopDif,
									RemCopies,RemCopDif,FinPrice,DocFormID
									From OpenXml (@iDoc,@XmlPath,2) 
									With (DocTypeID int,NoteDoc varchar(250),
											InvCopies tinyint,InvCopDif tinyint,
											RemCopies tinyint,RemCopDif tinyint,
											FinPrice bit,DocFormID int)) x
								Where y.FacDocID=@EntityID
							Set @RetVal=@EntityID
						End
					Else
						Begin
							Insert Into [sal].[FacDocuments]
								(DocTypeID,NoteDoc,InvCopies,InvCopDif,CreUser,
									RemCopies,RemCopDif,FinPrice,DocFormID)
								Select DocTypeID,NoteDoc,InvCopies,InvCopDif,@UserLog,
									RemCopies,RemCopDif,FinPrice,DocFormID
									From OpenXml (@iDoc,@XmlPath,2) 
									With (DocTypeID int,NoteDoc varchar(250),
										InvCopies tinyint,InvCopDif tinyint,
										RemCopies tinyint,RemCopDif tinyint,
										FinPrice bit,DocFormID int)	
							Set @RetVal=(Select Scope_Identity())
						End
				End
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
