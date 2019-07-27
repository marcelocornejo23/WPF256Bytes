IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsInvDesCheck]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsInvDesCheck]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvDesCheck]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvDesCheck]
GO

Create Procedure [sal].[uspGetDocsInvDesCheck]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.TBankID,a.AmountExp,a.IvaTasa,a.IvaTasaID,
			a.BankID,a.BankName,a.CityID,a.CityName,a.ProvinceID,
			a.CurrencyID,a.Currency,a.CheckNum,a.CheckDate,
			a.Amount,IvaTasaName=isnull(b.Name,''),
			CustomerID=isnull(f.CustomerID,0)
		From [sal].[vInvDesCheck] a
		Left Outer Join [acc].[IvaTasas] b On a.IvaTasaID=b.IvaTasaID
		Left Outer Join [sal].[Payments] f On a.DocIDI=f.DocID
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

Create Procedure [sal].[uspAddDocsInvDesCheck]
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
			Exec [sal].[uspAddDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@RetVal output
			Declare @DocID int=convert(int,substring(@RetVal,1,12))
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[InvDesCheck]
				(DocID,Item,TBankID,IvaTasaID,IvaTasa,AmountExp)
				Select @DocID,x.Item,x.TBankID,x.IvaTasaID,
					x.IvaTasa,x.AmountExp
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,TBankID int,IvaTasaID int,
						IvaTasa smallmoney,AmountExp money) x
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

Create Procedure [sal].[uspUpdDocsInvDesCheck]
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
			Exec [sal].[uspUpdDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@DocID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[InvDesCheck] 
				Where DocID=@DocID
			Insert Into [sal].[InvDesCheck]
				(DocID,Item,TBankID,IvaTasaID,IvaTasa,AmountExp)
				Select @DocID,x.Item,x.TBankID,x.IvaTasaID,
					x.IvaTasa,x.AmountExp
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (Item int,TBankID int,IvaTasaID int,
						IvaTasa smallmoney,AmountExp money) x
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
