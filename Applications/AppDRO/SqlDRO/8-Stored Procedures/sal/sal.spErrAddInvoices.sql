IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspErrAddInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspErrAddInvoices]
GO

--exec [sal].[uspErrAddInvoices] 1801,'68519984411212','20181229',1840,'MARCELO.CORNEJO'

Create Procedure [sal].[uspErrAddInvoices]
(
	 @DocNum int,@Cai char(14),@CaiExp char(8),
	 @TmpNum int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @Doc char(15),@YDocDate char(2)
			Select Top 1 @Doc=Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),@DocNum),8),
				@YDocDate=substring(CONVERT(char(4),datepart(yyyy,DocDate)),3,2)
				From [sal].[Invoices] Where TmpNum=@TmpNum
			If @Doc Is Null Set @Flag=-1
			Else
				Begin
					Insert Into [gen].[Documents] (Doc,YDocDate,EntityID) Values (@Doc,@YDocDate,0)
					Insert Into [sal].[Invoices]
						(DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
							CustomerID,CustPayID,PayTypeID,DocDate,ExpDate,FinDate,
							Concepto,Amount,AmountPIBr,DiscFinc,Cai,CaiExp,
							Note,NoteHeader,NoteFooter,CreUser,CreDate,IvaTasas,
							AmountGrav,AmountIFac,AmountIInt,AmountIva,AmountNGra,
							AmountOTri,AmountPIva,AmountPMun,TmpPto,TmpNum,Printed)
							Select Top 1 z.DocID,x.InvTypeID,x.FacTypeID,DocTypeID=91,x.DocLet,x.Doc,x.DocPto,@DocNum,x.Trans,
								x.CustomerID,x.CustPayID,x.PayTypeID,x.DocDate,x.ExpDate,x.FinDate,
								x.Concepto,x.Amount,x.AmountPIBr,x.DiscFinc,@Cai,@CaiExp,
								x.Note,x.NoteHeader,x.NoteFooter,x.CreUser,CreDate=getdate(),
								IvaTasas=0,AmountGrav=x.Amount-x.AmountPIBr,AmountIFac=0,AmountIInt=0,
								AmountIva=0,AmountNGra=0,AmountOTri=0,AmountPIva=0,AmountPMun=0,
								x.TmpPto,x.TmpNum,
								Printed=case when x.DocPto=2 then 1 else 0 end
								From [256DRO].[sal].[Invoices] x
								Left Outer Join [256DRO].[gen].[Documents] z On  x.Doc+x.DocLet+
									Right('0000'+Convert(varchar(4),x.DocPto),4)+
									Right('00000000'+Convert(varchar(8),@DocNum),8)=z.Doc
									and substring(convert(char(4),datepart(year,DocDate)),3,2)=z.YDocDate
								Where x.TmpNum=@TmpNum
				End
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
