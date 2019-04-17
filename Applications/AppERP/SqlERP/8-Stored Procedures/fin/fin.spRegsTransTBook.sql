IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdRegsTransTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdRegsTransTBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetRegsTransTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetRegsTransTBook]
GO

Create Procedure [fin].[uspUpdRegsTransTBook]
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
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [fin].[TransTBook]
				Set Note=z.Note,Received=z.Received
				From [fin].[TransTBook] y,
				OpenXml (@iDoc,@XmlPath,2) 
				With (TBankID int,Note varchar(250),Received varchar(250)) z
				Where y.TBankID=z.TBankID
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

Create Procedure [fin].[uspGetRegsTransTBook] 
(
	@BankID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,BankName=isnull(b.Name,''),
			a.TTypeID,TTypeName=isnull(c.Name,''),
			a.BankDate,a.Amount,a.Note,a.Received
			From [fin].[TransTBook] a
			Left Outer Join [fin].[BankAccounts] b On a.BankID=b.BankID
			Left Outer Join [fin].[TransfTypes] c On a.TTypeID=c.TTypeID
			Where a.DocIDO=0
				and (a.BankID=@BankID or @BankID=0)
				and a.BankDate>=@DateIni and a.BankDate<dateadd(dd,1,@DateEnd)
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


