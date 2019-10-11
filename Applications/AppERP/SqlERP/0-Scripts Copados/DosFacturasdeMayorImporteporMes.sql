Declare     @DateIni Char(8)='20130101',@DateEnd Char(8)='20180101',@Cant int=2
Select FECHA,ID,CLIENTE,FACTURA,IMPORTE From
(
      Select FECHA=a.DocDate,ID=a.customerid,CLIENTE=b.Name,
            FACTURA=dbo.ufnStrZero(a.sucno,4)+'-'+dbo.ufnStrZero(a.docno,8),
            IMPORTE=a.Amount,
            ROW_NUMBER() Over (partition by dbo.ufnDtoYYYYMM(a.docdate) order by amount desc) y
            From Sales.Invoices a
            Left Outer Join Sales.Customers b On a.CustomerID=b.CustomerID
            Left Outer Join dbo.Cities c On b.CityID=c.CityID
            Where a.DocDate>=@DateIni and a.DocDate<DATEADD(dd,1,@DateEnd)
                  and a.Doc='FC' and a.State=' '
                  and c.StateID='CF'
) z
Where y<@Cant+1   
Order By dbo.ufnDtoYYYYMM(FECHA), IMPORTE DESC
GO

Select x.Doc,x.DocID,x.ProductID,x.BatchID,x.UpdDate,Quantity=COUNT(y.ItemID)
From 
(Select a.Doc,a.DocID,b.ProductID,b.BatchID,a.UpdDate,
      ROW_NUMBER() Over (partition by a.Doc,a.DocID,b.ProductID,b.BatchID order by UpdDate) RowNum
      From products.StockItems a
      left outer join products.ProdItems b on a.ItemID=b.ItemID
      Where a.Doc='IC' and a.DocID=11092 and b.ProductID=3927 and b.BatchID=22814
      Group By a.Doc,a.DocID,b.ProductID,b.BatchID,a.UpdDate) x
Left Outer Join products.vStockItems y On x.Doc=y.Doc and x.DocID=y.DocID
      and x.ProductID=y.productid and x.BatchID=y.batchid  
Where x.RowNum=1
Group By x.Doc,x.DocID,x.ProductID,x.BatchID,x.UpdDate
