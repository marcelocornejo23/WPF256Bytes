IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetParameters]
GO

Create Or Alter Procedure [sto].[uspGetParameters]
(
	@Condition varchar(200)
)
As
--EXEC [sto].[uspGetParameters] 'ED'
Begin
	Select a.SRVFileName,a.SRVFilePath,a.SntDateIni,a.DaysBud,
		PrintFormName=isnull(z.PrintFormName,'GENERAL'),
		MaxCopies=isnull(z.MaxCopies,0),
		DefCopies=isnull(z.DefCopies,0),
		DifCopies=isnull(z.DifCopies,0),
		PosCopies=isnull(z.PosCopies,0),
		PDFPrinter=isnull(z.PDFPrinter,0),
		PrintAfterInsert=isnull(z.PrintAfterInsert,0),
		PrintAfterUpdate=isnull(z.PrintAfterUpdate,0),
		PrintPreview=isnull(z.PrintPreview,0),
		EmailAfterInsert=isnull(z.EmailAfterInsert,0),
		EmailAfterUpdate=isnull(z.EmailAfterUpdate,0),
		EmailSubject=isnull(z.EmailSubject,''),
		EmailBody=isnull(z.EmailBody,''),
		EmailSendAttachments=isnull(z.EmailAttachments,0),
		RevLet=x.DocLet,RevPto=x.DocPto,
		FavLet=y.DocLet,FavPto=y.DocPto,
		a.PerAvgCtrlProd,
		a.CtrlGlnPedidos,a.CtrlGlnEnvios,
		a.DaysDel,a.ExpMonth
		From [dbo].[Parameters] a
		Left Outer Join [gen].[DocNums] x On x.DocTyp='RV'
			and x.DocPto=2
		Left Outer Join [gen].[DocNums] y On y.DocTyp='FV'
			and y.DocLet='C' and y.DocPto=3 and y.Doc='FC'
		Left Outer Join [gen].[AppDocs] z On z.DocTyp=@Condition
		Where a.ParameterID=1
End	
GO
