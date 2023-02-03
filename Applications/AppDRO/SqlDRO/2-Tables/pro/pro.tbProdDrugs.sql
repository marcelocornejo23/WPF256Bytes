IF EXISTS(SELECT 1 from sys.views where name='vProdDrugs' and type='v')
	DROP VIEW [pro].[vProdDrugs]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdDrugs' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProdDrugs]
GO

CREATE TABLE [pro].[ProdDrugs](
	[DrugID] [alf].[DrugID] NOT NULL,
	[DosageID] [alf].[DosageID] NOT NULL,
	[MUnitID] [alf].[MUnitID] NOT NULL,
	[Power] [alf].[Power] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProdDrugs] PRIMARY KEY CLUSTERED 
	([DrugID] ASC, [DosageID] ASC, [MUnitID] ASC, [Power] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProdDrugs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProdDrugs] ADD CONSTRAINT [DF_ProdDrugs_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO


Create Or Alter View [pro].[vProdDrugs]
As
Select DrugName=isnull(c.Name,''),DosageName=isnull(d.Name,''),
	DosageComp=case when isnull(d.DosageComp,'')='' then 
		Right('000'+Convert(varchar(3),a.DosageID),3) else d.DosageComp end,
	a.Power,MUnitName=isnull(e.Name,''),
	a.DrugID,a.DosageID,a.MUnitID
	From [pro].[ProdDrugs] a
	Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
	Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
	Left Outer Join [alf].[UnitsOfMeasurement] e On a.MUnitID=e.MUnitID
GO	
