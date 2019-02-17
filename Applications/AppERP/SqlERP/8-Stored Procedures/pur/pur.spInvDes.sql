IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsInvDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsInvDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsInvDes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsInvDes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsInvDesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsInvDesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsInvDesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsInvDesDetail]
GO

Create Procedure [pur].[uspGetDocsInvDesDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.Description,a.IvaTasaID,a.IvaTasa,
			a.Price,a.Quantity,IvaTasaName=isnull(b.Name,'')
			From [pur].[InvDesDetail] a
			Left Outer Join [acc].[IvaTasas] b On a.IvaTasaID=b.IvaTasaID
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

Create Procedure [pur].[uspAddDocsInvDes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [pur].[uspAddDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@RetVal output
			Declare @DocID int=convert(int,substring(@RetVal,1,12))
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pur].[InvDesDetail]
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select @DocID,x.Item,x.Description,x.IvaTasaID,
					x.IvaTasa,x.Price,x.Quantity
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,Description varchar(200),IvaTasaID int,
						IvaTasa smallmoney,Price money,Quantity int) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [pur].[uspUpdDocsInvDes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@DocID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [pur].[uspUpdDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@DocID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pur].[InvDesDetail] 
				Where DocID=@DocID
			Insert Into [pur].[InvDesDetail]
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select @DocID,x.Item,x.Description,x.IvaTasaID,
					x.IvaTasa,x.Price,x.Quantity
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,Description varchar(200),IvaTasaID int,
						IvaTasa smallmoney,Price money,Quantity int) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO