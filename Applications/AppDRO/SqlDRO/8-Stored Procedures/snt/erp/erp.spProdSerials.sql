IF EXISTS(SELECT 1 from sys.views where name='vProdSerials' and type='v')
	DROP VIEW [erp].[vProdSerials]
GO

Create Or Alter View [erp].[vProdSerials]
As
Select SerialID=a.ItemID,a.Active,Enabled=1,a.PackID,a.ProductID,
	ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
	a.BatchID,BatchName=isnull(c.Batch,''),a.VtoDate,
	SerieLength=0,BatchLength=len(Rtrim(c.Batch)),
	a.StockID,StockName=d.Name,WarehID=a.SDepID,WarehName=e.Name,
	a.TraceCode,a.LabelCode,SNTInf=a.Anmat,Labelled=0,
	b.Gtin,b.Troquel,b.BarCode,UnitItem=1,
	LaboratoryName=ISNULL(f.Name,''),DrugName=ISNULL(g.Name,'')
	From [ERPBosch].[Products].[ProdItems] a
	Left Outer Join [ERPBosch].[Products].[Products] b On a.ProductID=b.ProductID
	Left Outer Join [ERPBosch].[Products].[Batchs] c On a.BatchID=c.BatchID
	Left Outer Join [ERPBosch].[Products].[Stocks] d On a.StockID=d.StockID
	Left Outer Join [ERPBosch].[Products].[StockDep] e On a.SDepID=e.SDepID
	Left Outer Join [ERPBosch].[AlfaBeta].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
	Left Outer Join [ERPBosch].[AlfaBeta].[Drugs] g On b.DrugID=g.DrugID
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[erp].[uspGetProdSerials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [erp].[uspGetProdSerials]
GO

Create Or Alter Procedure [erp].[uspGetProdSerials]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec [erp].[uspGetProdSerials] '01080540830151562110000015900617201101101095838',0,'marcelo'
--Exec [erp].[uspGetProdSerials] '0107790375000097171807101116071110BPUK21BPUK001634',0,'marcelo'
--Exec [erp].[uspGetProdSerials] '0664172648',0,'marcelo'
--Exec [erp].[uspGetProdSerials] '100051045',1,'marcelo'
--Exec [pro].[uspGetProdSerials] '0107791848424044215153749751',0,'marcelo'
Begin
	If @SearchByID=1
		Select *
			From [erp].[vProdSerials]	
			Where SerialID=Convert(int,@SearchText)
	Else
		Begin
			If len(@SearchText)<21
				Select *
					From [erp].[vProdSerials]
					Where TraceCode<>'' and
						rtrim(substring(TraceCode,19,len(TraceCode)-18))=@SearchText
						and Enabled=1
			Else
				Select *
					From [erp].[vProdSerials]
					Where LabelCode=@SearchText	or TraceCode=@SearchText						
		End
End	
GO