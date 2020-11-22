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
Select Distinct a.LogAgentID,c.Name,c.Gln,c.AgentID,c.Cuit,e.gln_origen,f.SupplierID,f.gln,g.SupplierID,g.gln,g.AddressStreet
From [256DRO].[pur].[Receivings] a
Left Outer Join [256DRO].[pur].[vLogAgents] b On a.LogAgentID=b.LogAgentID
Left Outer Join [ERPBosch].[Purchasing].[Suppliers] c On a.LogAgentID=c.SupplierID
Left Outer Join [ERPBosch].[Purchasing].[Receivings] d On a.DocID=d.DocNo
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] e On e.Doc='IC' and d.DocID=e.DocID
	and e.state='' and e.ErrMsg=''
Left Outer Join [256DRO].[pur].[Suppliers] f On e.gln_origen=f.Gln
Left Outer Join [256DRO].[pur].[Suppliers] g On a.LogAgentID=g.SupplierID
Where a.LogAgentID<>10038 and b.LogAgentID is null 
	--and f.SupplierID is not null
Order By a.LogAgentID

Select Distinct a.LogAgentID,c.name,c.Gln,c.AgentID,c.Cuit,e.gln_destino,f.CustomerID,f.gln,g.CustomerID,g.Gln,g.AddressStreet
From [256DRO].[sal].[DispatchNotes] a
Left Outer Join [256DRO].[sal].[vLogAgents] b On a.LogAgentID=b.LogAgentID
Left Outer Join [ERPBosch].[Sales].[Customers] c On a.LogAgentID=c.CustomerID
Left Outer Join [ERPBosch].[Sales].[Remits] d On a.DocPto=d.SucNo and a.DocNum=d.DocNo
Left Outer Join [MTSBosch].[Trace].[AnmatTransc] e On e.Doc='RV' and d.DocID=e.DocID
	and e.state='' and e.ErrMsg=''
Left Outer Join [256DRO].[sal].[Customers] f On e.gln_destino=f.Gln
Left Outer Join [256DRO].[sal].[Customers] g On a.LogAgentID=g.CustomerID
Where a.LogAgentID>0 and b.LogAgentID is null
Order By a.LogAgentID


--VERIFICACION GLN COMPROBANTES INGRESOS
Select Distinct a.DocID,a.LogAgentID,b.cuit,b.Gln,b.LogAgentName,c.gln_origen,c.cuit_origen,
		d.LogAgentID,d.LogAgentName,d.gln
From [256DRO].[pur].[Receivings] a
Left Outer Join [256DRO].[pur].[vLogAgents] b On a.LogAgentID=b.LogAgentID
Left Outer Join [256DRO].[snt].[TransacInf] c On a.DocTyp=c.Doc
	and a.DocID=c.DocID and c.State='' and c.ErrMsg=''
Left Outer Join [256DRO].[pur].[vLogAgents] d On c.gln_origen=d.gln
Where c.DocID is not null and a.docid<>1662
	and b.gln<>c.gln_origen
Order By b.gln
GO

Update [256DRO].[pur].[Receivings] Set LogAgentID=884 Where LogAgentID<>884 
	and DocID in (1805,2183,1981,1963,1772,1803,1829,1860,1909,2128,1932,2265)
Update [256DRO].[pur].[Receivings] Set LogAgentID=882 Where LogAgentID<>882 
	and DocID in (2054,1138,1967,1267,1176,1907,2165,1959,2306,1425,2116,1820,2223,940,1974,2202,1747,1289,1423,1734,2201,2090,1906,827,345,1672)
Update [256DRO].[pur].[Receivings] Set LogAgentID=881 Where LogAgentID<>881 and DocID in (1718)
Update [256DRO].[pur].[Receivings] Set LogAgentID=883 Where LogAgentID<>883 and DocID in (2027,2041,2282,2091,1913,2237)
Update [256DRO].[pur].[Receivings] Set LogAgentID=805 Where LogAgentID<>805 and DocID in (2124)
Update [256DRO].[pur].[Receivings] Set LogAgentID=858 Where LogAgentID<>858 and DocID in (111,137,113,102)
GO

--VERIFICACION GLN COMPROBANTES REMITOS
Select Distinct a.DocID,a.LogAgentID,b.cuit,b.Gln,b.LogAgentName,c.gln_destino,c.cuit_destino,
		d.LogAgentID,d.LogAgentName,d.gln
From [256DRO].[sal].[DispatchNotes] a
Left Outer Join [256DRO].[sal].[vLogAgents] b On a.LogAgentID=b.LogAgentID
Left Outer Join [256DRO].[snt].[TransacInf] c On a.DocTyp=c.Doc
	and a.DocID=c.DocID and c.State='' and c.ErrMsg=''
Left Outer Join [256DRO].[sal].[vLogAgents] d On c.gln_destino=d.gln
Where c.DocID is not null 
	and b.gln<>c.gln_destino
Order By b.gln
GO

