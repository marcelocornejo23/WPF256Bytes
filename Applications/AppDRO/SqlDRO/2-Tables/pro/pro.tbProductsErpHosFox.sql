IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProductsErpHos' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[ProductsErpHos]
GO

CREATE TABLE [pro].[ProductsErpHos](
	[ProductID] [pro].[ProductID]  NOT NULL,
	[ProdCliID] [pro].[ProductID]  NOT NULL,
	[UnitsCli] [int] NOT NULL,
	[Description] [varchar](80) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
 CONSTRAINT [PK_pro.ProductsErpHos] PRIMARY KEY CLUSTERED 
([ProductID] ASC, [ProdCliID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [pro].[ProductsErpHos]
	(ProductID,ProdCliID,UnitsCli,UpdUser,UpdDate,Description)
	Select a.ProductID,a.ProdCliID,
		UnitsCli=case when a.UnitsCli=0 then 1 else a.UnitsCli end,
		a.UpdUser,a.UpdDate,
		Description=isnull(b.nom,'')
		From [pro].[Products] a
		Left Outer Join [256DBF].[dbf].[prdStoBOS] b On a.ProdCliID=b.COD
		Where a.ProdCliID>0 and rtrim(b.nom)<>'X.SIBLIX 15 mg comp.x 90'
GO

