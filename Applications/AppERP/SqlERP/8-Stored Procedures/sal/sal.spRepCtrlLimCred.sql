IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCtrlLimCre]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCtrlLimCred]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepCtrlLimCre]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepCtrlLimCred]
GO

Create Procedure [sal].[uspRepCtrlLimCred]
(
	@DateIni char(8),@DateEnd char(8),
	@CustomerID int,@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select *
			From [sal].[vLimCredDocs] a
			Where a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
				and (@CustomerID=0 or @CustomerID=a.CustomerID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [sal].[uspUpdCtrlLimCred]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[LimCredDocs]
				(DocDate,CustomerID,Doc,DocLet,DocPto,DocNum,AmountInv,
					AmountCre,AmountVal,AmountPen,AmountPev,PerTol,UpdUser)
				Select x.DocDate,x.CustomerID,x.Doc,x.DocLet,x.DocPto,x.DocNum,
					x.AmountInv,x.AmountCre,x.AmountVal,x.AmountPen,
					x.AmountPev,x.PerTol,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocDate datetime,CustomerID int,Doc char(2),
						DocLet char(1),DocPto int,DocNum int,
						AmountInv money,AmountCre money,AmountVal money,
						AmountPen money,AmountPev money,PerTol money) x
					Left Outer Join [sal].[LimCredDocs] y On x.CustomerID=y.CustomerID
						and x.Doc=y.Doc and x.DocLet=y.DocLet
						and x.DocPto=y.DocPto and x.DocNum=y.DocNum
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
