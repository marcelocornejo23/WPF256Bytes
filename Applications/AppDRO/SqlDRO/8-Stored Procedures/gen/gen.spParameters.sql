Create or Alter Procedure [gen].[uspGetParameters]
(
	@Condition varchar(200)
)
As
Begin
	Select a.SRVFileName,a.SRVFilePath,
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
		a.IvaTasaID,a.IvaTasa,a.AccDeuID,a.AccAcrID,a.wsAfipFElect,
		IvaTaxIDSal=b.TaxID,IvaTaxIDPur=c.TaxID,a.IdcTasa,a.SirTasa,
		a.AccCheID,AccCheName=isnull(d.Name,''),
		a.AccVarID,AccVarName=isnull(h.Name,''),
		a.AccIbaID,AccIbaName=isnull(e.Name,''),
		a.AccIdcID,AccIdcName=isnull(i.Name,''),
		a.AccCdtID,AccCdtName=isnull(j.Name,''),
		a.AccCdpID,AccCdpName=isnull(k.Name,''),
		a.AccChrID,AccChrName=isnull(l.Name,''),
		a.AccSirID,AccSirName=isnull(m.Name,''),
		a.AccCrgID,AccCrgName=isnull(n.Name,''),
		BExpCdpID,BExpCdtID,BExpIdcID,a.DaysTol,
		a.PercExp,a.ValDateMin,a.ValDateMax,
		a.ObsAdicionales1,a.ObsAdicionales2,a.ObsAdicionales3,
		a.ObsAdicionales4,a.ObsAdicionales5,a.ObsAdicionales6,
		a.StopFacturas,a.DaysBud,a.PerAvgCtrlProd,
		a.CtrlGlnPedidos,a.CtrlGlnEnvios,a.DaysDel,a.ExpMonth
		From [dbo].[Parameters] a
		Left Outer Join [acc].[Taxes] b On b.Name='IVA DEBITO FISCAL'
		Left Outer Join [acc].[Taxes] c On c.Name='IVA CREDITO FISCAL'
		Left Outer Join [acc].[Accounts] d On a.AccCheID=d.AccountID
		Left Outer Join [acc].[Accounts] e On a.AccIbaID=e.AccountID
		Left Outer Join [acc].[Accounts] h On a.AccVarID=h.AccountID
		Left Outer Join [acc].[Accounts] i On a.AccIdcID=i.AccountID
		Left Outer Join [acc].[Accounts] j On a.AccCdtID=j.AccountID
		Left Outer Join [acc].[Accounts] k On a.AccCdpID=k.AccountID
		Left Outer Join [acc].[Accounts] l On a.AccChrID=l.AccountID
		Left Outer Join [acc].[Accounts] m On a.AccSirID=m.AccountID
		Left Outer Join [acc].[Accounts] n On a.AccCrgID=n.AccountID
		Left Outer Join [gen].[AppDocs] z On z.DocTyp=@Condition
		Where a.ParameterID=1
End	
GO

Create or Alter Procedure [gen].[uspGetRegsParameters] 
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Select Top 1 a.SRVFileName,a.SRVFilePath,
			a.IvaTasaID,a.IvaTasa,a.wsAfipFElect,a.SirTasa,
			IvaTaxIDSal=b.TaxID,IvaTaxIDPur=c.TaxID,a.IdcTasa,
			a.DaysTol,a.PercExp,a.ValDateMin,a.ValDateMax,
			a.StopFacturas,a.DaysBud,a.PAdjPrec,
			a.PerVarPrice,a.DayVarPrice,a.PerAvgCtrlProd,
			a.DiscDrog,a.DaysUpdCostTroq,a.DaysUpdCostHosp,
			a.AccDeuID,AccDeuName=isnull(f.Name,''),
			a.AccAcrID,AccAcrName=isnull(g.Name,''),
			a.AccCheID,AccCheName=isnull(d.Name,''),
			a.AccVarID,AccVarName=isnull(h.Name,''),
			a.AccIbaID,AccIbaName=isnull(e.Name,''),
			a.AccIdcID,AccIdcName=isnull(i.Name,''),
			a.AccCdtID,AccCdtName=isnull(j.Name,''),
			a.AccCdpID,AccCdpName=isnull(k.Name,''),
			a.AccChrID,AccChrName=isnull(l.Name,''),
			a.AccSirID,AccSirName=isnull(m.Name,''),
			a.AccCrgID,AccCrgName=isnull(n.Name,''),
			a.BExpCdpID,a.BExpCdtID,a.BExpIdcID,
			a.CtrlGlnPedidos,a.CtrlGlnEnvios,a.DaysDel,a.ExpMonth
			From [dbo].[Parameters] a
			Left Outer Join [acc].[Taxes] b On b.Name='IVA DEBITO FISCAL'
			Left Outer Join [acc].[Taxes] c On c.Name='IVA CREDITO FISCAL'
			Left Outer Join [acc].[Accounts] d On a.AccCheID=d.AccountID
			Left Outer Join [acc].[Accounts] e On a.AccIbaID=e.AccountID
			Left Outer Join [acc].[Accounts] f On a.AccDeuID=f.AccountID
			Left Outer Join [acc].[Accounts] g On a.AccAcrID=g.AccountID
			Left Outer Join [acc].[Accounts] h On a.AccVarID=h.AccountID
			Left Outer Join [acc].[Accounts] i On a.AccIdcID=i.AccountID
			Left Outer Join [acc].[Accounts] j On a.AccCdtID=j.AccountID
			Left Outer Join [acc].[Accounts] k On a.AccCdpID=k.AccountID
			Left Outer Join [acc].[Accounts] l On a.AccChrID=l.AccountID
			Left Outer Join [acc].[Accounts] m On a.AccSirID=m.AccountID
			Left Outer Join [acc].[Accounts] n On a.AccCrgID=n.AccountID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [gen].[uspUpdRegsParameters]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[Parameters]
				Set AccDeuID=x.AccDeuID,AccAcrID=x.AccAcrID,
					AccCheID=x.AccCheID,AccVarID=x.AccVarID,
					AccCdtID=x.AccCdtID,AccCdpID=x.AccCdpID,
					AccIbaID=x.AccIbaID,AccIdcID=x.AccIdcID,
					AccChrID=x.AccChrID,AccSirID=x.AccSirID,
					IvaTasa=x.IvaTasa,IdcTasa=x.IdcTasa,
					SirTasa=x.SirTasa,AccCrgID=x.AccCrgID,
					BExpCdpID=x.BExpCdpID,BExpCdtID=x.BExpCdtID,
					BExpIdcID=x.BExpIdcID,PAdjPrec=x.PAdjPrec,
					DiscDrog=x.DiscDrog,PerVarPrice=x.PerVarPrice,
					DayVarPrice=x.DayVarPrice,
					DaysUpdCostTroq=x.DaysUpdCostTroq,
					DaysUpdCostHosp=x.DaysUpdCostHosp,
					DaysTol=x.DaysTol,PercExp=x.PercExp,
					ValDateMin=x.ValDateMin,ValDateMax=x.ValDateMax,
					StopFacturas=x.StopFacturas,DaysBud=x.DaysBud,
					PerAvgCtrlProd=x.PerAvgCtrlProd,
					CtrlGlnPedidos=X.CtrlGlnPedidos,
					CtrlGlnEnvios=x.CtrlGlnEnvios,
					DaysDel=x.DaysDel,ExpMonth=x.ExpMonth
				From [dbo].[Parameters] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AccDeuID char(7),AccAcrID char(7),
						AccCheID char(7),AccVarID char(7),
						AccCdtID char(7),AccCdpID char(7),
						AccIbaID char(7),AccIdcID char(7),
						AccChrID char(7),AccSirID char(7),
						IvaTasa smallmoney,IdcTasa smallmoney,
						SirTasa smallmoney,AccCrgID char(7),
						BExpCdpID int,BExpCdtID int,BExpIdcID int,
						DaysTol int,PercExp smallmoney,
						ValDateMin datetime,ValDateMax datetime,
						StopFacturas bit,DaysBud int,
						PerVarPrice int,DayVarPrice int,
						PAdjPrec smallmoney,DiscDrog smallmoney,
						DaysUpdCostTroq int,DaysUpdCostHosp int,
						PerAvgCtrlProd int,
						CtrlGlnPedidos bit,CtrlGlnEnvios bit,
						DaysDel int,ExpMonth int) x
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create or Alter Procedure [sal].[uspUpdSPricesProd]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Begin Transaction
			Declare @PAdjPrec smallmoney,@PUpdPrec smallmoney
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Select @PAdjPrec=PAdjPrec,@PUpdPrec=PUpdPrec 
				From OpenXml (@iDoc,@XmlPath,2) 
				With (PAdjPrec smallmoney,PUpdPrec smallmoney)
			Exec sp_xml_removedocument @iDoc
			Update [pro].[Products] Set PAdjPrec=@PUpdPrec,
				UPrice=BaseCost+round(BaseCost*@PUpdPrec/100,2),
				UPriceDate=getdate()
				Where UpdUPrice=0 and PAdjPrec=@PAdjPrec
			Update [dbo].[Parameters] Set PAdjPrec=@PUpdPrec
		Commit Transaction
	End Try
	Begin Catch
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
