Select GLN=a.Gln,ID=a.CustomerID,RAZONSOCIAL=a.Name,HABILITADO=a.Enabled,
	ACTIVO=a.Active,DIRECCION=a.AddressStreet,LOCALIDAD=b.name,PROVINCIA=c.Name,
	REMITOS=case when d.CustomerID is null then 'NO' else 'SI' end
From sal.Customers a
Left Outer Join gen.Cities b On a.CityID=b.CityID
Left Outer Join gen.Provinces c On b.ProvinceID=c.ProvinceID
Left Outer Join (Select CustomerID From sal.DispatchNotes Group By CustomerID) d
	On a.CustomerID=d.CustomerID
Where gln in (
Select gln
From sal.Customers 
Where gln<>''
Group By gln
Having count(customerid)>1)
--and case when d.CustomerID is null then 'NO' else 'SI' end='NO'
Order By gln

Update sal.Customers Set Enabled=0,GLN=''
	Where CustomerID In (Select a.CustomerID
	From sal.Customers a
	Left Outer Join gen.Cities b On a.CityID=b.CityID
	Left Outer Join gen.Provinces c On b.ProvinceID=c.ProvinceID
	Left Outer Join (Select CustomerID From sal.DispatchNotes Group By CustomerID) d
		On a.CustomerID=d.CustomerID
	Where gln in (
	Select gln
	From sal.Customers 
	Where gln<>''
	Group By gln
	Having count(customerid)>1)
	and d.CustomerID is null 
	and a.active=0)
GO

Select * From sal.LogAgentCust where LogAgentID in (select customerid from sal.customers where gln='')
--Delete From sal.LogAgentCust where LogAgentID in (select customerid from sal.customers where gln='')
--GO
