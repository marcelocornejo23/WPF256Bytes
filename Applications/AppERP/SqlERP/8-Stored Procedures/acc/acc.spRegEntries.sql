IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetRegSubialy]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetRegSubialy]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdRegSubialy]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdRegSubialy]
GO

Create Procedure [acc].[uspGetRegSubialy]
(
	@SubDiaID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.Doc,a.DocLet,a.DocPto,a.DocNum,a.Amount,
			EntDate=a.DocDate,EntityID=a.CustomerID,EntityName=isnull(b.Name,''),
			AccDeuID=b.accdeuid,b.AccDeuName,
			AccAcrID=case when h.AccountID is not null then h.AccountID else b.accacrid end,
			AccAcrName=case when h.Name is null then h.Name else b.AccAcrName end,
			TaxAccID=isnull(d.AccountID,''),TaxAccName=isnull(e.Name,''),
			AmountTax=isnull(c.AmountTax,0),f.SubDiaID,SubDiaName=f.Name
		From [sal].[Invoices] a
		Left Outer Join [sal].[vCustomers] b On a.CustomerID=b.CustomerID
		Left Outer Join [acc].[TaxBook] c On a.DocID=c.DocID
		Left Outer Join [acc].[Taxes] d On c.TaxID=d.TaxID
		Left Outer Join [acc].[Accounts] e On d.AccountID=e.AccountID
		Left Outer Join [acc].[SubDialy] f On f.SubDiaID=3
		--Left Outer Join [sal].[FacTypes] g On a.FacTypeID=g.FacTypeID
		Left Outer Join [acc].[Accounts] h On case when a.DocTypeID=2 then 
			(Select AccCheID From [dbo].[Parameters]) else b.AccAcrID end=h.AccountID
		Where (@SubDiaID=3 or @SubDiaID=0) and
			a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [acc].[uspUpdRegSubialy]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntries varchar(100),
		@XmlPathEntriesDetail varchar(100),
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
			Update [acc].[Entries]
				Set EntDate=x.EntDate,EntDesc=x.EntDesc,
					SubDiaID=x.SubDiaID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Entries] a,
				OpenXml (@iDoc,@XmlPathEntries,2) 
					With (EntDate smalldatetime,EntDesc varchar(100),
						SubDiaID int,DocID int) x
				Where a.DocID=x.DocID	
			Insert Into [acc].[Entries]
				(EntDate,EntDesc,SubDiaID,DocID,CreUser)
				Select x.EntDate,x.EntDesc,x.SubDiaID,x.DocID,@UserLog
					From OpenXml (@iDoc,@XmlPathEntries,2) 
					With (EntDate smalldatetime,EntDesc varchar(100),
						SubDiaID int,DocID int) x
					Left Outer Join [acc].[Entries] y On x.DocID=y.DocID
					Where y.DocID Is Null

			Delete From [acc].[EntriesDetail] 
				Where EntryID In (Select y.EntryID
					From OpenXml (@iDoc,@XmlPathEntriesDetail,2) 
					With (DocID int,AccountID char(7),IsDebit bit,Amount money) x
					Left Outer Join [acc].[Entries] y On x.DocID=y.DocID
					Group By y.EntryID)
			Insert Into [acc].[EntriesDetail]
				(EntryID,AccountID,IsDebit,Amount)
				Select y.EntryID,x.AccountID,x.IsDebit,x.Amount
					From OpenXml (@iDoc,@XmlPathEntriesDetail,2) 
					With (DocID int,AccountID char(7),IsDebit bit,Amount money) x
					Left Outer Join [acc].[Entries] y On x.DocID=y.DocID
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

