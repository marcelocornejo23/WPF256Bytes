--VERIFICACION FINAL GLN REPETIDOS
Select GLN=a.Gln,ID=a.CustomerID,RAZONSOCIAL=a.Name,HABILITADO=a.Enabled,
	ACTIVO=a.Active,DIRECCION=a.AddressStreet,LOCALIDAD=b.name,PROVINCIA=c.Name,
	REMITOS=case when z.CustomerID is null then 'NO' else 'SI' end
From sal.Customers a
Left Outer Join gen.Cities b On a.CityID=b.CityID
Left Outer Join gen.Provinces c On b.ProvinceID=c.ProvinceID
Left Outer Join (Select CustomerID From sal.DispatchNotes Group By CustomerID) z
	On a.CustomerID=z.CustomerID
Where gln in (
Select gln
From sal.Customers 
Where gln<>''
Group By gln
Having count(customerid)>1) 
Order By gln

Select GLN=a.Gln,ID=a.SupplierID,RAZONSOCIAL=a.Name,HABILITADO=a.Enabled,
	ACTIVO=a.Active,DIRECCION=a.AddressStreet,LOCALIDAD=b.name,PROVINCIA=c.Name,
	REMITOS=case when z.SupplierID is null then 'NO' else 'SI' end
From pur.Suppliers a
Left Outer Join gen.Cities b On a.CityID=b.CityID
Left Outer Join gen.Provinces c On b.ProvinceID=c.ProvinceID
Left Outer Join (Select SupplierID From pur.Receivings Group By SupplierID) z
	On a.SupplierID=z.SupplierID
Where gln in (
Select gln
From pur.Suppliers 
Where gln<>''
Group By gln
Having count(SupplierID)>1) 
Order By gln