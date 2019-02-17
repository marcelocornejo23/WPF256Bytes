IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[tmp].[fdDocs]'))
	Drop Trigger [tmp].[fdDocs]
GO
Create Trigger [tmp].[fdDocs] On [tmp].[Docs] For Delete As
Begin
	Update [tmp].[Prods]
		Set Stock=y.Stock+z.Quantity
		From [tmp].[Prods] y,
		(Select p.ProdID,p.Quantity
			From Deleted d
			Left Outer Join [tmp].[DocsDetail] p On d.DocID=p.DocID
			Where d.State<>'A') z
		Where y.ProdID=z.ProdID
	Delete From tmp.DocsDetail Where DocID In
		(Select DocID From deleted)
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[tmp].[fuDocs]'))
	Drop Trigger [tmp].[fuDocs]
GO
Create Trigger [tmp].[fuDocs] On [tmp].[Docs] For Update As
Begin
	If Update(State)
		Update [tmp].[Prods]
			Set Stock=y.Stock+z.Quantity
			From [tmp].[Prods] y,
			(Select p.ProdID,p.Quantity
				From Inserted i
				Left Outer Join Deleted d On i.DocID=d.DocID
				Left Outer Join [tmp].[DocsDetail] p On i.DocID=p.DocID
				Where i.State='A' and d.State<>'A') z
			Where y.ProdID=z.ProdID
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[tmp].[fiDocsDetails]'))
	Drop Trigger [tmp].[fiDocsDetail]
GO
Create Trigger [tmp].[fiDocsDetail] On [tmp].[DocsDetail] For Insert As
Begin
	Update [tmp].[Prods]
		Set Stock=y.Stock-z.Quantity
		From [tmp].[Prods] y,
		(Select ProdID,Quantity
			From Inserted) z
		Where y.ProdID=z.ProdID
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[tmp].[fdDocsDetails]'))
	Drop Trigger [tmp].[fdDocsDetail]
GO
Create Trigger [tmp].[fdDocsDetail] On [tmp].[DocsDetail] For Delete As
Begin
	Update [tmp].[Prods]
		Set Stock=y.Stock+z.Quantity
		From [tmp].[Prods] y,
		(Select d.ProdID,d.Quantity
			From Deleted d
			Left Outer Join [tmp].[Docs] a On d.DocID=a.DocID
			Where a.State is not null and a.State<>'A') z
		Where y.ProdID=z.ProdID
End
GO