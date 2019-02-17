IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspAddDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspAddDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspDelDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspDelDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspActDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspActDocsEntries]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsEntriesDetails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsEntriesDetails]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetDocsEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetDocsEntries]
GO

Create Procedure [acc].[uspGetEntries]
As
Begin
	Select entryid,entdesc,entdate,docid,closed,
		subdiaid,subdianame,stdid
		From [acc].[vEntries] a
End	
GO

Create Procedure [acc].[uspAddDocsEntries]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [acc].[Entries]
				(EntDate,EntDesc,SubDiaID,DocID,StdID,Closed,CreUser)
				Select EntDate,EntDesc,SubDiaID,DocID,StdID,Closed,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntDate smalldatetime,EntDesc varchar(100),
						SubDiaID int,DocID int,StdID char(1),Closed bit)
			Declare @EntryID int=(Select Scope_Identity())
			Set @RetVal=Convert(char(12),(@EntryID))
			Insert Into [acc].[EntriesDetail]
				(EntryID,AccountID,IsDebit,Amount)
				Select @EntryID,AccountID,IsDebit,Amount
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (AccountID char(7),IsDebit bit,Amount money)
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

Create Procedure [acc].[uspUpdDocsEntries]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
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
			Declare @EntryID int=(Select EntryID From OpenXml 
				(@iDoc,@XmlPath,2) With (EntryID int))
			Update [acc].[Entries]
				Set EntDate=x.EntDate,EntDesc=x.EntDesc,
					SubDiaID=x.SubDiaID,StdID=x.StdID,Closed=x.Closed,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [acc].[Entries] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (EntryID int,EntDate smalldatetime,EntDesc varchar(100),
						SubDiaID int,DocID int,StdID char(1),Closed bit) x
				Where a.EntryID=x.EntryID	
			Set @Flag=@@Rowcount
			Delete From [acc].[EntriesDetail] Where EntryID=@EntryID
			Insert Into [acc].[EntriesDetail]
				(EntryID,AccountID,IsDebit,Amount)
				Select @EntryID,AccountID,IsDebit,Amount
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (AccountID char(7),IsDebit bit,Amount money)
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

Create Procedure [acc].[uspDelDocsEntries] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [acc].[Entries]
			Where EntryID In (Select EntryID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (EntryID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetDocsEntries] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[acc].[vEntries]'
		Set @Columns='entryid,entdate,entdesc,subdiaid,docid,
			stdid,closed,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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

Create Procedure [acc].[uspActDocsEntries] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [acc].[Entries] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [acc].[Entries]
			Where EntryID In (Select EntryID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (EntryID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [acc].[uspGetDocsEntriesDetails] 
	(
		@EntryID int
	)
As
Begin
	Select a.EntryID,b.AccountID,AccountName=isnull(c.Name,''),
		AmountDeb=case when b.IsDebit=1 then b.Amount else 0 end,
		AmountHab=case when b.IsDebit=1 then 0 else b.Amount end
		From [acc].[Entries] a
		Left Outer Join [acc].[EntriesDetail] b On a.EntryID=b.EntryID
		Left Outer Join [acc].[Accounts] c On b.AccountID=c.AccountID
		Where a.EntryID=@EntryID
End
GO
