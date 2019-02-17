IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetParameters]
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
	[AccDeuID] [acc].[AccountID] NOT NULL,
	[AccAcrID] [acc].[AccountID] NOT NULL,
	[wsAfipFElect] [bit] NOT NULL DEFAULT(0),
 CONSTRAINT [PK_dbo.Parameters] PRIMARY KEY CLUSTERED 
(	[ParameterID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Create Procedure [gen].[uspGetParameters]
(
	@Condition varchar(200)
)
As
Begin
	Select a.SRVFileName,a.SRVFilePath,
		a.IvaTasaID,a.IvaTasa,a.AccDeuID,a.AccAcrID,a.wsAfipFElect,
		IvaTaxIDSal=b.TaxID,IvaTaxIDPur=c.TaxID
		From [dbo].[Parameters] a
		Left Outer Join [acc].[Taxes] b On b.Name='IVA DEBITO FISCAL'
		Left Outer Join [acc].[Taxes] c On c.Name='IVA CREDITO FISCAL'
		Where a.ParameterID=1
End	
GO
