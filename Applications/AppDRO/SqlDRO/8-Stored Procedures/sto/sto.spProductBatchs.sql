IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsProductBatchs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsProductBatchs]
GO

Create Or Alter Procedure [sto].[uspGetDocsProductBatchs]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Select a.ProductID,a.BatchID,a.Batch,a.ExpDate,a.VtoDate
			From [pro].[Batchs] a
			Where a.ProductID In (Select ProductID
				From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

