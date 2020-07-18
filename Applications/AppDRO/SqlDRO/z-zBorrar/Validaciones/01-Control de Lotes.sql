Select productid,batch,COUNT(lengthserie)
from (
Select a.productid,batch,lengthserie=len(rtrim(substring(tracecode,19,len(tracecode)-18)))
From products.ProdItems a
left outer join products.Batchs b on a.BatchID=b.BatchID
where substring(TraceCode,1,2)='01'	and a.PrintDate>'20160101'
Group By a.productid,batch,len(rtrim(substring(tracecode,19,len(tracecode)-18)))) x
group by productid,batch
having COUNT(lengthserie)>1

Select a.productid,batch,lengthserie=len(rtrim(substring(tracecode,19,len(tracecode)-18)))
From products.ProdItems a
left outer join products.Batchs b on a.BatchID=b.BatchID
where substring(TraceCode,1,2)='01'	
Group By a.productid,batch,len(rtrim(substring(tracecode,19,len(tracecode)-18)))
order by a.productid,batch

Select a.productid,batch,lengthserie=len(rtrim(substring(tracecode,19,len(tracecode)-18))),b.ExpDate,a.TraceCode,a.PrintDate
From products.ProdItems a
left outer join products.Batchs b on a.BatchID=b.BatchID
where a.ProductID=39887 and b.Batch='12K106'

select ProductID,Batch,COUNT(expdate)
from products.Batchs
group by ProductID,batch
having COUNT(expdate)>1

select * 
from products.Batchs 
where Batch='WBHW23AR1'