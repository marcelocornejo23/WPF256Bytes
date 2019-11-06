IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsRetencionesAct]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsRetencionesAct]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdDocsRetencionesAct]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdDocsRetencionesAct]
GO

Create Procedure [acc].[uspGetDocsRetencionesAct] 
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.TaxID,a.Cuit,a.DocPto,a.DocNum,a.Amount
			From [acc].[RetencionesAct] a
			Where a.DocID=@DocID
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

Create Procedure [acc].[uspUpdDocsRetencionesAct]
(
	@DocID int,@XmlPath varchar(100),
	@XmlCollection nvarchar(max),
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
			Delete From [acc].[RetencionesAct] Where DocID=@DocID
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[RetencionesAct]
				(DocID,TaxID,Cuit,DocPto,DocNum,Amount,UpdUser)
				Select @DocID,TaxID,Cuit,DocPto,DocNum,Amount,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
						With (TaxID int,Cuit char(11),
							DocPto int,DocNum varchar(20),Amount money)
					Where Amount>0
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
