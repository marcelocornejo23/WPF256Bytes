IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetParameters]
GO
Create Procedure [sto].[uspGetParameters]
(
	@Condition varchar(200)
)
As
Begin
	Select a.SRVFileName,a.SRVFilePath,a.SntDateIni,
		PrintFormName=isnull(z.PrintFormName,'GENERAL'),
		Copies=isnull(z.Copies,0),CopDif=isnull(z.CopDif,0),
		PDFPrinter=isnull(z.PDFPrinter,0),
		PrintAfterInsert=isnull(z.PrintAfterInsert,0),
		PrintAfterEdit=isnull(z.PrintAfterEdit,0),
		PrintPreview=isnull(z.PrintPreview,0)
		From [dbo].[Parameters] a
		Left Outer Join [gen].[AppDocs] z On z.DocTyp=@Condition
		Where a.ParameterID=1
End	
GO
