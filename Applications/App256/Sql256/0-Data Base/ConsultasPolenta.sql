-- 10 productos mas facturado por año

alter View sales.vFacturacionProductoAnual
As
       Select AÑO=year(a.DocDate),ID=b.ProductID,
             FACTURADO=sum((b.UnitPrice-round(b.UnitPrice*b.Disc1/100,2)-
                    round((b.UnitPrice-Round(b.UnitPrice*b.Disc1/100,2))*b.Disc2/100,2))*
                    case when a.Doc='CD' then b.Quantity*-1 else b.Quantity end),
             UNIDADES=sum(case when a.Doc='CD' then b.Quantity*-1 else b.Quantity end)
       From sales.Invoices a
       Left Outer Join sales.InvoiceDetails b On a.DocID=b.DocID
       Where b.ProductID is not null
       Group By year(a.DocDate),b.ProductID
GO

Select y.AÑO,y.ID,PRODUCTO=b.Name,PRESENTACION=b.Detail,
       FABRICANTE=isnull(c.name,''),
       NOMBREGENERICO=isnull(d.Name,''),
       CLASETERAPEUTICA=isnull(e.Name,''),
       y.UNIDADES,FACTURADO=convert(money,y.FACTURADO)
       From (
             Select AÑO,ID,UNIDADES,FACTURADO,
                    row_number() over (partition by AÑO order by FACTURADO desc) as rn
                    From sales.vFacturacionProductoAnual as z) 
       as y
Left Outer Join products.Products b On y.ID=b.ProductID
Left Outer Join alfabeta.Laboratories c On b.LaboratoryID=c.LaboratoryID
Left Outer Join alfabeta.Drugs d On b.DrugID=d.DrugID
Left Outer Join alfabeta.PharmacologicalAct e On b.PActID=e.PActID
Where y.AÑO>=2014  and y.AÑO<=2018
       and y.rn<10
Order By y.AÑO,y.FACTURADO desc
GO
