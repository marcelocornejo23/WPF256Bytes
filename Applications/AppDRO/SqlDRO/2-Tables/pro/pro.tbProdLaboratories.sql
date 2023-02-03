IF EXISTS(SELECT 1 from sys.views where name='vProdLaboratories' and type='v')
	DROP VIEW [pro].[vProdLaboratories]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdLaboratories' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProdLaboratories]
GO

CREATE TABLE [pro].[ProdLaboratories](
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[Name] [Varchar](50) NOT NULL,
	[DrugID] [alf].[DrugID] NOT NULL,
	[DosageID] [alf].[DosageID] NOT NULL,
	[MUnitID] [alf].[MUnitID] NOT NULL,
	[Power] [alf].[Power] NOT NULL,
	[UpdUser] [dbo].[CreUser],
	[UpdDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_pro.ProdLaboratories] PRIMARY KEY CLUSTERED 
	([LaboratoryID] ASC, [DrugID] ASC, [DosageID] ASC, [MUnitID] ASC, [Power] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_pro.ProdLaboratories] UNIQUE NONCLUSTERED 
	([rowguid] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [pro].[ProdLaboratories] ADD CONSTRAINT [DF_ProdLaboratories_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

Create Or Alter View [pro].[vProdLaboratories]
As
Select LaboratoryName=isnull(b.Name,''),a.Name,
	DrugName=isnull(c.Name,''),DosageName=isnull(d.Name,''),
	DosageComp=case when isnull(d.DosageComp,'')='' then 
		Right('000'+Convert(varchar(3),a.DosageID),3) else d.DosageComp end,
	a.Power,MUnitName=isnull(e.Name,''),
	a.LaboratoryID,a.DrugID,a.DosageID,a.MUnitID
	From [pro].[ProdLaboratories] a
	Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
	Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
	Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
	Left Outer Join [alf].[UnitsOfMeasurement] e On a.MUnitID=e.MUnitID
	
GO
	