--IMPORTANTE VERIFICAR GLN DE CADA COMPROBANTE CON GLN INFORMADO A SNT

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


--AGENTES FALTANTES
Select Distinct a.LogAgentID,c.Name,c.Gln,c.AgentID,e.gln_origen,f.SupplierID,f.gln,g.SupplierID,g.gln
From [256DRO].[pur].[Receivings] a
Left Outer Join [256DRO].[pur].[vLogAgents] b On a.LogAgentID=b.LogAgentID
Left Outer Join [ERPBosch].[Purchasing].[Suppliers] c On a.LogAgentID=c.SupplierID
Left Outer Join [ERPBosch].[Purchasing].[Receivings] d On a.DocID=d.DocNo
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] e On e.Doc='IC' and d.DocID=e.DocID
	and e.state='' and e.ErrMsg=''
Left Outer Join [256DRO].[pur].[Suppliers] f On e.gln_origen=f.Gln
Left Outer Join [256DRO].[pur].[Suppliers] g On a.LogAgentID=g.SupplierID
Where b.LogAgentID is null 
	and f.SupplierID is not null
Order By a.LogAgentID

Select Distinct a.LogAgentID,c.name,c.Gln,c.AgentID,e.gln_destino,f.CustomerID,f.gln,g.CustomerID,g.Gln
From [256DRO].[sal].[DispatchNotes] a
Left Outer Join [256DRO].[sal].[vLogAgents] b On a.LogAgentID=b.LogAgentID
Left Outer Join [ERPBosch].[Sales].[Customers] c On a.LogAgentID=c.CustomerID
Left Outer Join [ERPBosch].[Sales].[Remits] d On a.DocPto=d.SucNo and a.DocNum=d.DocNo
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] e On e.Doc='RV' and d.DocID=e.DocID
	and e.state='' and e.ErrMsg=''
Left Outer Join [256DRO].[sal].[Customers] f On e.gln_destino=f.Gln
Left Outer Join [256DRO].[sal].[Customers] g On a.LogAgentID=g.CustomerID
Where b.LogAgentID is null
Order By a.LogAgentID