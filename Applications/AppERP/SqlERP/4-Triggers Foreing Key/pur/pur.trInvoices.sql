IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiInvoices]'))
	Drop Trigger [pur].[fiInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdInvoices]'))
	Drop Trigger [pur].[fdInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuInvoices]'))
	Drop Trigger [pur].[fuInvoices]
GO

Create Trigger [pur].[fiInvoices] On [pur].[Invoices] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[Accounts]
			(doc,docid,docdate,duedate,SupplierID,amountdoc)
			Select Doc+DocLet+Right('00000'+Convert(varchar(5),DocPto),5)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,docdate,duedate,SuppPayID,amount	
				From Inserted Where StdID<>'A'	
		If (Select sum(AmountDiscf) From Inserted)>0
			Begin
				Declare @DocID int
				Declare @ACDocID int,@ACDoc char(2)='AC',@ACDocLet char(1)='X',@ACDocPto int=1,@ACDocNum int,
					@CbteTipo int=0,@EntityID int=0
				Declare C_DISCF Cursor Static For
					Select DocID
						From Inserted 
						Where StdID<>'A' and AmountDiscf>0 and DocIDDiscf=0
				Open C_DISCF
				Fetch Next From C_DISCF Into @DocID
				While @@FETCH_STATUS<>-1
					Begin
						Set @ACDocNum=(Select Top 1 DocNum From [gen].[DocNums] Where DocTyp=@ACDoc and Active=1)
						Update [gen].[DocNums] Set DocNum=DocNum+1
							From [gen].[DocNums] Where DocTyp=@ACDoc and Active=1
						Exec [gen].[uspAddDocuments] @ACDoc,@ACDocLet,@ACDocPto,@ACDocNum,@CbteTipo,@EntityID,@ACDocID output
						Insert Into [pur].[AdjustmentsAcc]
							(DocID,InvTypeID,DocLet,Doc,DocPto,DocNum,DocDate,SupplierID,Amount,Note,CreUser)
							Select @ACDocID,i.InvTypeID,@ACDocLet,case when i.Doc='NC' then 'ND' else 'NC' end,
								 @ACDocPto,@ACDocNum,i.DocDate,i.SupplierID,i.AmountDiscf,
								Note='DESCUENTO SOBRE '+y.Doc+
									case when rtrim(i.Note)='' then '' else ' ('+rtrim(i.Note)+')' end,i.CreUser
							From Inserted i 
							Left Outer Join [pur].[Accounts] y On i.DocID=y.DocID
							Where i.DocID=@DocID
						Update [pur].[Invoices] Set DocIDDiscf=@ACDocID
							From [pur].[Invoices] Where DocID=@DocID
						Fetch Next From C_DISCF Into @DocID
					End
				Close C_DISCF
				Deallocate C_DISCF
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdInvoices] On [pur].[Invoices] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDC In 
			(Select docid From Deleted)		
		Delete From [acc].[TaxBook] Where DocID In 
			(Select docid From Deleted)		
		Delete From [acc].[Entries] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[InvDesDetail] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fuInvoices] On [pur].[Invoices] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(CbteTipo)
			OR Update(SupplierID) OR Update(DocDate) OR Update(DueDate) 
			Begin
				Update [gen].[Documents]
					Set Doc=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2),
						CbteTipo=i.CbteTipo
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [pur].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,DueDate=i.DueDate
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [pur].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [pur].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID		
				Update [acc].[Entries]
					Set EntDesc=i.Doc+i.DocLet+Right('00000'+Convert(varchar(5),i.DocPto),5)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)+
						' ('+Right('00000'+Convert(varchar(5),SupplierID),5)+') '+i.SupplierName,
						EntDate=i.DocDate
					From [acc].[Entries] a,(Select y.DocID,y.Doc,y.DocLet,y.DocPto,y.DocNum,
						y.DocDate,y.SupplierID,SupplierName=isnull(z.Name,'') From Inserted y
						Left Outer Join [pur].[Suppliers] z On y.SupplierID=z.SupplierID) i
					Where a.DocID=i.DocID																
			End
		If Update(SuppPayID)
			Begin
				Update [pur].[Accounts]
					Set SupplierID=i.SuppPayID
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(Amount)
			Begin
				Update [pur].[Accounts]
					Set AmountDoc=i.Amount
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(StdID) or Update(StdCauseID) or Update(StdNote) or Update(StdWFlowID)
			Begin
				Insert Into [gen].[DocStates]
					(DocTyp,DocID,StdID,StdCauseID,StdNote,StdWFlowID,UpdUser,UpdDate)
					Select i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
						From Inserted i
						Left Outer Join Deleted d On i.DocID<>d.DocID
						Where i.UpdDate<>d.UpdDate OR d.UpdDate is Null
						Group By i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
			End
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Begin
					Delete From [pur].[Accounts] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [pur].[AccRel] Where DocIDD In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [pur].[AccRel] Where DocIDC In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [acc].[TaxBook] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')	
					Update [acc].[Entries]
						Set StdID='A'
						From [acc].[Entries]
						Where DocID in 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
				End
		If Update(RegDate) or Update(DocDate) or Update(DueDate)
			Begin
				Update [pur].[Accounts] 
					Set DocDate=i.DocDate,DueDate=i.DueDate
					From [pur].[Accounts] a,
					(Select DocID,DocDate,DueDate From inserted) i
					Where a.DocID=i.DocID
				Update [acc].[Entries] 
					Set EntDate=i.RegDate,CreDate=i.RegDate
					From [acc].[Entries] a,
					(Select DocID,RegDate From inserted) i
					Where a.DocID=i.DocID
			End
		If Update(AmountDiscf)
			Begin
				If (Select sum(i.AmountDiscf) From Inserted i
						Left Outer Join Deleted d On i.DocID=d.DocID
						Where i.AmountDiscf<>d.AmountDiscf and i.DocIDDiscf<>0)>0
					Begin
						Update [pur].[AdjustmentsAcc]
							Set Amount=z.AmountDiscf,DocDate=z.DocDate
							From [pur].[AdjustmentsAcc] y,
							(Select i.DocIDDiscf,i.AmountDiscf,i.DocDate 
								From Inserted i
								Left Outer Join Deleted d On i.DocID=d.DocID
								Left Outer Join [pur].[Accounts] x On i.DocIDDiscf=x.DocID
								Where i.AmountDiscf<>d.AmountDiscf 
									and i.DocIDDiscf<>0 and substring(x.Doc,3,1)='X') z
							Where y.DocID=z.DocIDDiscf
					End
				If (Select sum(AmountDiscf) From Inserted
						Where AmountDiscf>0 and DocIDDiscf=0)>0
					Begin
						Declare @DocID int
						Declare @ACDocID int,@ACDoc char(2)='AC',@ACDocLet char(1)='X',@ACDocPto int=1,@ACDocNum int,
							@CbteTipo int=0,@EntityID int=0
						Declare C_DISCF Cursor Static For
							Select DocID
								From Inserted 
								Where StdID<>'A' and AmountDiscf>0 and DocIDDiscf=0
						Open C_DISCF
						Fetch Next From C_DISCF Into @DocID
						While @@FETCH_STATUS<>-1
							Begin
								Set @ACDocNum=(Select Top 1 DocNum From [gen].[DocNums] Where DocTyp=@ACDoc and Active=1)
								Update [gen].[DocNums] Set DocNum=DocNum+1
									From [gen].[DocNums] Where DocTyp=@ACDoc and Active=1
								Exec [gen].[uspAddDocuments] @ACDoc,@ACDocLet,@ACDocPto,@ACDocNum,@CbteTipo,@EntityID,@ACDocID output
								Insert Into [pur].[AdjustmentsAcc]
									(DocID,InvTypeID,DocLet,Doc,DocPto,DocNum,DocDate,SupplierID,Amount,Note,CreUser)
									Select @ACDocID,i.InvTypeID,@ACDocLet,case when i.Doc='NC' then 'ND' else 'NC' end,
										 @ACDocPto,@ACDocNum,i.DocDate,i.SupplierID,i.AmountDiscf,
										Note='DESCUENTO SOBRE '+y.Doc+
											case when rtrim(i.Note)='' then '' else ' ('+rtrim(i.Note)+')' end,i.CreUser
									From Inserted i 
									Left Outer Join [pur].[Accounts] y On i.DocID=y.DocID
									Where i.DocID=@DocID
								Update [pur].[Invoices] Set DocIDDiscf=@ACDocID
									From [pur].[Invoices] Where DocID=@DocID
								Fetch Next From C_DISCF Into @DocID
							End
						Close C_DISCF
						Deallocate C_DISCF
					End
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO