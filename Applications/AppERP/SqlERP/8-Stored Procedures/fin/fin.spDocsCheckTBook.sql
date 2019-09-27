IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspUpdDocsCheckTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspUpdDocsCheckTBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetDocsCheckTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetDocsCheckTBook]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[fin].[uspGetCheckTBook]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [fin].[uspGetCheckTBook]
GO

Create Procedure [fin].[uspUpdDocsCheckTBook]
(
	@DocID int,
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
			Declare @DocAccount char(16)=(Select Doc From [gen].[Documents]
				Where DocID=@DocID)
			If substring(@DocAccount,1,2)='RE' or substring(@DocAccount,1,2)='IV'
				Begin
					Delete y From [fin].[CheckTBook] y,
						(Select a.TBankID From [fin].[CheckTBook] a
							Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
							With (TBankID int) b On a.TBankID=b.TBankID
							Where a.DocIDI=@DocID and b.TBankID Is Null) z
						Where y.TBankID=z.TBankID

					Update [fin].[CheckTBook]
						Set BankID=z.BankID,CityID=z.CityID,Own=z.Own,
							CurrencyID=case when z.CurrencyID=0 then 1 else z.CurrencyID end,
							CheckNum=z.CheckNum,
							CheckDate=z.CheckDate,DepoDate=z.CheckDate,
							Amount=z.Amount
						From [fin].[CheckTBook] y,
						OpenXml (@iDoc,@XmlPath,2) 
							With (BankID int,CityID int,CurrencyID int,
								CheckNum char(8),CheckDate date,
								Amount money,TBankID int,Own bit) z
						Where y.TBankID=z.TBankID

					Insert Into [fin].[CheckTBook]
						(BankID,CityID,CheckNum,Own,CurrencyID,
							CheckDate,DepoDate,Amount,CustomerID,DocIDI,CreUser)
						Select y.BankID,y.CityID,y.CheckNum,Own,
							case when y.CurrencyID=0 then 1 else y.CurrencyID end,
							y.CheckDate,y.CheckDate,y.Amount,
							case when z.CustomerID is null then 0 else z.CustomerID end,
							@DocID,@UserLog
							From OpenXml (@iDoc,@XmlPath,2) 
							With (BankID int,CityID int,CurrencyID int,
								CheckNum char(8),CheckDate date,
								Amount money,TBankID int,Own bit) y
							Left Outer Join [sal].[Payments] z On z.DocID=@DocID
							Where y.TBankID=0
				End
			Else
				Begin
					Update [fin].[CheckTBook]
						Set DocIDO=0,
							UpdUser='',UpdDate=null
						From [fin].[CheckTBook]
						Where DocIDO=@DocID and TBankID not in 
						(Select TBankID From OpenXml 
							(@iDoc,@XmlPath,2) With (TBankID int))
					Update [fin].[CheckTBook]
						Set DocIDO=@DocID,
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
	@DocTyp char(2),@DocID int,@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,a.CityID,BankName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			a.CheckNum,a.CheckDate,a.Amount,a.Hsa,a.Own,
			AccountID=isnull(d.AccountID,''),AccountName=isnull(e.Name,''),
			a.CurrencyID,Currency=isnull(d.Currency,''),
			CurrencyName=isnull(d.Name,''),
			IsLocked=case when @DocTyp in ('RE','IV') and a.DocIDO<>0 then 1 
				when a.DocIDB<>0 then 1 else 0 end,
			MsgLocked=case when @DocTyp in ('RE','IV') and a.DocIDO<>0 
				then isnull(z.Doc,'')+' '+Convert(nvarchar(MAX), a.UpdDate, 3)
				when a.DocIDB>0 then 'CBX'+
				Right('00000000'+Convert(varchar(8),a.DocIDB),8)+' '+
				Convert(nvarchar(MAX), a.BankDate, 3)
				else '' end
			From [fin].[CheckTBook] a
			Left Outer Join [fin].[Banks] b On a.BankID=b.BankID
			Left Outer Join [gen].[Cities] c On a.CityID=c.CityID
			Left Outer Join [fin].[Currencies] d On a.CurrencyID=d.CurrencyID
			Left Outer Join [acc].[Accounts] e On d.AccountID=e.AccountID
			Left Outer Join [gen].[Documents] z On a.DocIDO=z.DocID
			Where (a.DocIDI=@DocID and @DocTyp in ('RE','IV')) or 
				(a.DocIDO=@DocID and @DocTyp in ('OP','PG','DP'))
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

Create Procedure [fin].[uspGetCheckTBook] 
(
	@BankID int,@CityID int,
	@CheckNum char(8),@CurrencyID int,
	@UserLog varchar(20)
)	
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.TBankID,a.BankID,a.CityID,BankName=isnull(b.Name,''),
			CityName=isnull(c.Name,''),ProvCode=isnull(c.ProvCode,''),
			a.CheckNum,a.CheckDate,a.Amount,a.Hsa,a.Own,
			AccountID=isnull(d.AccountID,''),AccountName=isnull(e.Name,''),
			a.CurrencyID,Currency=isnull(d.Currency,''),
			CurrencyName=isnull(d.Name,''),MsgInvalid=isnull(z.Doc,''),
			CustomerID=case when isnull(f.CustomerID,0)=0 
				then a.CustomerID else f.CustomerID end
			From [fin].[CheckTBook] a
			Left Outer Join [fin].[Banks] b On a.BankID=b.BankID
			Left Outer Join [gen].[Cities] c On a.CityID=c.CityID
			Left Outer Join [fin].[Currencies] d On a.CurrencyID=d.CurrencyID
			Left Outer Join [acc].[Accounts] e On d.AccountID=e.AccountID
			Left Outer Join [sal].[Payments] f On a.DocIDI=f.DocID
			Left Outer Join [gen].[Documents] z On a.DocIDI=z.DocID
			Where a.BankID=@BankID and a.CityID=@CityID
				and a.CheckNum=@CheckNum
				and a.CurrencyID=@CurrencyID
				and a.StdID=''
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


