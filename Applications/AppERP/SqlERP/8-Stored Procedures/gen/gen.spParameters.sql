IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Parameters' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Parameters]
GO

CREATE TABLE [dbo].[Parameters](
	[ParameterID] [tinyint] IDENTITY(1,1) NOT NULL,
	[SRVFileName] [varchar](100) NOT NULL DEFAULT(''),
	[SRVFilePath] [varchar](100) NOT NULL DEFAULT(''),
	[IvaTasaID] [acc].[IvaTasaID] NOT NULL,
	[IvaTasa] [smallmoney] NOT NULL,
	[IdcTasa] [smallmoney] NOT NULL,
	[SirTasa] [smallmoney] NOT NULL,
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[AccVarID] [acc].[AccountID] NOT NULL,
	[AccIbaID] [acc].[AccountID] NOT NULL,
	[AccCheID] [acc].[AccountID] NOT NULL,
	[AccSirID] [acc].[AccountID] NOT NULL,
	[AccChrID] [acc].[AccountID] NOT NULL,
	[BExpCdpID] [int] Default(0),
	[BExpCdtID] [int] Default(0),
	[BExpIdcID] [int] Default(0),
	[DaysTol] [int] Default(0),
	[PercExp] [smallmoney] NOT NULL,
	[wsAfipFElect] [bit] NOT NULL DEFAULT(0),
 CONSTRAINT [PK_dbo.Parameters] PRIMARY KEY CLUSTERED 
(	[ParameterID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetParameters]
GO
Create Procedure [gen].[uspGetParameters]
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
		SendEMail=isnull(z.SendEMail,0),
		a.IvaTasaID,a.IvaTasa,a.AccDeuID,a.AccAcrID,a.wsAfipFElect,
		IvaTaxIDSal=b.TaxID,IvaTaxIDPur=c.TaxID,a.IdcTasa,a.SirTasa,
		a.AccCheID,AccCheName=isnull(d.Name,''),
		a.AccIbaID,AccIbaName=isnull(e.Name,''),
		a.AccChrID,AccChrName=isnull(f.Name,''),
		a.AccSirID,AccSirName=isnull(g.Name,''),
		BExpCdpID,BExpCdtID,BExpIdcID,a.DaysTol,a.PercExp
		From [dbo].[Parameters] a
		Left Outer Join [acc].[Taxes] b On b.Name='IVA DEBITO FISCAL'
		Left Outer Join [acc].[Taxes] c On c.Name='IVA CREDITO FISCAL'
		Left Outer Join [acc].[Accounts] d On a.AccCheID=d.AccountID
		Left Outer Join [acc].[Accounts] e On a.AccIbaID=e.AccountID
		Left Outer Join [acc].[Accounts] f On a.AccChrID=f.AccountID
		Left Outer Join [acc].[Accounts] g On a.AccSirID=g.AccountID
		Left Outer Join [gen].[AppDocs] z On z.DocTyp=@Condition
		Where a.ParameterID=1
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetRegsParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetRegsParameters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdRegsParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdRegsParameters]
GO

Create Procedure [gen].[uspGetRegsParameters] 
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
			a.DaysTol,a.PercExp,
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
			a.BExpCdpID,a.BExpCdtID,a.BExpIdcID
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
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [gen].[uspUpdRegsParameters]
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
					SirTasa=x.SirTasa,
					BExpCdpID=x.BExpCdpID,BExpCdtID=x.BExpCdtID,
					BExpIdcID=x.BExpIdcID,
					DaysTol=x.DaysTol,PercExp=x.PercExp
				From [dbo].[Parameters] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AccDeuID char(7),AccAcrID char(7),
						AccCheID char(7),AccVarID char(7),
						AccCdtID char(7),AccCdpID char(7),
						AccIbaID char(7),AccIdcID char(7),
						AccChrID char(7),AccSirID char(7),
						IvaTasa smallmoney,IdcTasa smallmoney,
						SirTasa smallmoney,
						BExpCdpID int,BExpCdtID int,BExpIdcID int,
						DaysTol int,PercExp smallmoney) x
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

