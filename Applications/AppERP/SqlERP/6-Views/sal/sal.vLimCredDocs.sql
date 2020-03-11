IF EXISTS(SELECT 1 from sys.views where name='vLimCredDocs' and type='v')
	DROP VIEW [sal].[vLimCredDocs]
GO

Create View [sal].[vLimCredDocs]
As
	Select a.DocDate,a.CustomerID,CustomerName=b.Name,
		a.Doc,a.DocLet,a.DocPto,a.DocNum,
		a.AmountInv,a.AmountVal,a.AmountPen,a.AmountPev,
		a.AmountCre,a.PerTol,
		AmountExc=case when a.AmountInv+a.AmountVal+a.AmountPen>a.AmountCre
			then a.AmountInv+a.AmountVal+a.AmountPen-a.AmountCre else 0 end,
		AmountCreVen=round(a.AmountCre*a.PerTol/100,2),
		AmountExcVen=case when a.AmountPev>round(a.AmountCre*a.PerTol/100,2)
			then a.AmountPev-round(a.AmountCre*a.PerTol/100,2) else 0 end
		From [sal].[LimCredDocs] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
GO
