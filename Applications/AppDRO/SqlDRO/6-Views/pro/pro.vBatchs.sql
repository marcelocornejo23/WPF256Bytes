IF EXISTS(SELECT 1 from sys.views where name='vBatchs' and type='v')
	DROP VIEW [pro].[vBatchs]
GO

Create View [pro].[vBatchs]
As
	Select a.BatchID,a.Batch,a.Active,a.Enabled,a.VtoDate,a.ProductID,
		ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
		a.Gtin,a.BarCode,a.Troquel,a.ExpDate,
		BatchLength=len(rtrim(a.Batch)),
		a.CreUser,a.CreDate,a.UpdUser,a.UpdDate
		From [pro].[Batchs] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
GO