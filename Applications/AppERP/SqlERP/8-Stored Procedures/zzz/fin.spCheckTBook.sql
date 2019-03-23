IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsCheckTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdDocsCheckTBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsCheckTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsCheckTBook]
GO

Create Procedure [fin].[uspUpdDocsCheckTBook]
(
	@DocAccount char(15),@DocID int,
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			If substring(@DocAccount,1,2)='RE' or substring(@DocAccount,1,2)='IV'
				Begin
					Delete From [fin].[CheckTBook] Where DocIDI=@DocID
					Insert Into [fin].[CheckTBook]
						(BankID,CityID,CurrencyID,CheckNum,
							CheckDate,Amount,DocI,DocIDI,CreUser)
						Select BankID,CityID,CurrencyID,CheckNum,
							CheckDate,Amount,@DocAccount,@DocID,@UserLog
							From OpenXml (@iDoc,@XmlPath,2) 
							With (BankID int,CityID int,CurrencyID int,
								CheckNum char(8),CheckDate date,
								Amount money)
				End
			Else
				Begin
					Update [fin].[CheckTBook]
						Set DocO='',DocIDO=0,
							UpdUser='',UpdDate=null
						From [fin].[CheckTBook]
						Where DocIDO=@DocID
					Update [fin].[CheckTBook]
						Set DocO=@DocAccount,DocIDO=@DocID,
							UpdUser=@UserLog,UpdDate=getdate()
						From [fin].[CheckTBook] y,
						OpenXml (@iDoc,@XmlPath,2) With (TBankID int) z
						Where y.TBankID=z.TBankID
				End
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

Create Procedure [fin].[uspGetDocsCheckTBook] 
(
	@Doc char(2),@DocID int
)
As
Begin
	Select a.TBankID,a.BankID,a.CityID,BankName=isnull(b.Name,''),
		CityName=isnull(c.Name,''),ProvinceID=isnull(c.ProvinceID,''),
		a.CheckNum,a.CheckDate,a.Amount,
		AccountID=isnull(d.AccountID,''),AccountName=isnull(e.Name,''),
		a.CurrencyID,Currency=isnull(d.Currency,''),
		CurrencyName=isnull(d.Name,'')
		From [fin].[CheckTBook] a
		Left Outer Join [fin].[Banks] b On a.BankID=b.BankID
		Left Outer Join [gen].[Cities] c On a.CityID=c.CityID
		Left Outer Join [fin].[Currencies] d On a.CurrencyID=d.CurrencyID
		Left Outer Join [acc].[Accounts] e On d.AccountID=e.AccountID
		Where (a.DocIDI=@DocID and @Doc in ('RE','IV')) or 
			(a.DocIDO=@DocID and @Doc in ('OP','PG','DP'))
End
GO

