IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetRegEntriesHeader]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetRegEntriesHeader]
GO

Create Procedure [acc].[uspGetRegEntriesHeader]
(
	@SubDiaID int,@DocTyp char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select DocID,DocTyp,EntDate,EntDesc,SubDiaID,SubDiaName,Amount
			From [acc].[ufnGetEntriesHeaderFC](@DateIni,@DateEnd)
			Where (@SubDiaID=1 or @SubDiaID=0) 
		Union
		Select DocID,DocTyp,EntDate,EntDesc,SubDiaID,SubDiaName,Amount
			From [acc].[ufnGetEntriesHeaderFV](@DateIni,@DateEnd)
			Where (@SubDiaID=3 or @SubDiaID=0) 
		Union
		Select DocID,DocTyp,EntDate,EntDesc,SubDiaID,SubDiaName,Amount
			From [acc].[ufnGetEntriesHeaderRE](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='RE' or @DocTyp='  ')
		Union
		Select DocID,DocTyp,EntDate,EntDesc,SubDiaID,SubDiaName,Amount
			From [acc].[ufnGetEntriesHeaderOP](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='OP' or @DocTyp='  ')
		Union
		Select DocID,DocTyp,EntDate,EntDesc,SubDiaID,SubDiaName,Amount
			From [acc].[ufnGetEntriesHeaderPG](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='PG' or @DocTyp='  ')
		Union
		Select DocID,DocTyp,EntDate,EntDesc,SubDiaID,SubDiaName,Amount
			From [acc].[ufnGetEntriesHeaderIV](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='IV' or @DocTyp='  ')
		Union
		Select DocID,DocTyp,EntDate,EntDesc,SubDiaID,SubDiaName,Amount
			From [acc].[ufnGetEntriesHeaderDP](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='DP' or @DocTyp='  ')
		Union
		Select DocID,DocTyp,EntDate,EntDesc,SubDiaID,SubDiaName,Amount
			From [acc].[ufnGetEntriesHeaderTB](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='TB' or @DocTyp='  ')
		Union
		Select DocID,DocTyp,EntDate,EntDesc,SubDiaID,SubDiaName,Amount
			From [acc].[ufnGetEntriesHeaderTC](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='TC' or @DocTyp='  ')
		Union
		Select DocID,DocTyp,EntDate,EntDesc,SubDiaID,SubDiaName,Amount
			From [acc].[ufnGetEntriesHeaderCB](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='CB' or @DocTyp='  ')
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetRegEntriesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetRegEntriesDetail]
GO

Create Procedure [acc].[uspGetRegEntriesDetail]
(
	@SubDiaID int,@DocTyp char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select DocID,AccountID,AccountName,IsDebit,Amount
			From [acc].[ufnGetEntriesDetailFC](@DateIni,@DateEnd)
			Where (@SubDiaID=1 or @SubDiaID=0) 
		Union
		Select DocID,AccountID,AccountName,IsDebit,Amount
			From [acc].[ufnGetEntriesDetailFV](@DateIni,@DateEnd)
			Where (@SubDiaID=3 or @SubDiaID=0) 
		Union
		Select DocID,AccountID,AccountName,IsDebit,Amount
			From [acc].[ufnGetEntriesDetailRE](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='RE' or @DocTyp='  ')
		Union
		Select DocID,AccountID,AccountName,IsDebit,Amount
			From [acc].[ufnGetEntriesDetailOP](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='OP' or @DocTyp='  ')
		Union
		Select DocID,AccountID,AccountName,IsDebit,Amount
			From [acc].[ufnGetEntriesDetailPG](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='PG' or @DocTyp='  ')
		Union
		Select DocID,AccountID,AccountName,IsDebit,Amount
			From [acc].[ufnGetEntriesDetailIV](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='IV' or @DocTyp='  ')
		Union
		Select DocID,AccountID,AccountName,IsDebit,Amount
			From [acc].[ufnGetEntriesDetailDP](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='DP' or @DocTyp='  ')
		Union
		Select DocID,AccountID,AccountName,IsDebit,Amount
			From [acc].[ufnGetEntriesDetailTB](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='TB' or @DocTyp='  ')
		Union
		Select DocID,AccountID,AccountName,IsDebit,Amount
			From [acc].[ufnGetEntriesDetailTC](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='TC' or @DocTyp='  ')
		Union
		Select DocID,AccountID,AccountName,IsDebit,Amount
			From [acc].[ufnGetEntriesDetailCB](@DateIni,@DateEnd)
			Where (@SubDiaID=2 or @SubDiaID=0) 
				and (@DocTyp='CB' or @DocTyp='  ')
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdRegEntries]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdRegEntries]
GO

Create Procedure [acc].[uspUpdRegEntries]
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

