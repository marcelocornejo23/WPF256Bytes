IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsAccRel]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsAccRel]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsAccRel]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsAccRel]
GO

Create Procedure [pur].[uspUpdDocsAccRel]
(
	@DocAccount char(15),@DocID int,@DocDate date,
	@XmlPath varchar(100),@XmlEntity nvarchar(max),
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
			Delete From [pur].[AccRel] Where DocID=@DocID
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[AccRel]
				(DocID,DocD,DocIDD,Amount,DocC,DocIDC)
				Select @DocID,x.DocD,x.DocDID,x.Amount,
					case when x.DocIDC=0 then @DocAccount else x.DocC end,
					case when x.DocIDC=0 then @DocID else x.DocIDC end
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocD char(15),DocDID int,
						DocC char(15),DocIDC int,Amount money) x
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

Create Procedure [pur].[uspGetDocsAccRel] 
(
	@DocID int
)
As
Begin
	Select a.DocID,a.DocD,a.DocIDD,a.DocC,a.DocIDC,a.Amount
		From [pur].[AccRel] a
		Where a.DocID=@DocID
End
GO

