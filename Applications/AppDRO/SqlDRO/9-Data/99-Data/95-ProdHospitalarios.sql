Select a.ProductID,a.Name,a.Detail,
	PRODUCTO='',PRESENTACION='',
	a.LaboratoryID,LaboratoryName=ISNULL(d.name,''),
	a.DrugID,DrugName=ISNULL(e.Name,''),
	Power=case when rtrim(a.Power)='' then case
		when a.Name+a.Detail LIKE '%1000 mg%' then '1000'
		when a.Name+a.Detail LIKE '%100 mg%' then '100'
		when a.Name+a.Detail LIKE '%125 mg%' then '125'
		when a.Name+a.Detail LIKE '%125mg%' then '125'
		when a.Name+a.Detail LIKE '%150 mg%' then '150'
		when a.Name+a.Detail LIKE '%200 mg%' then '200'
		when a.Name+a.Detail LIKE '%240 mg%' then '240'
		when a.Name+a.Detail LIKE '%250 mg%' then '250'
		when a.Name+a.Detail LIKE '%300 mg%' then '300'
		when a.Name+a.Detail LIKE '%400 mg%' then '400'
		when a.Name+a.Detail LIKE '%500 mg%' then '500'
		when a.Name+a.Detail LIKE '%500mg%' then '500'
		when a.Name+a.Detail LIKE '%600 mg%' then '600'
		when a.Name+a.Detail LIKE '%800 mg%' then '800'
		when a.Name+a.Detail LIKE '%10 mg%' then '10'
		when a.Name+a.Detail LIKE '%14 mg%' then '14'
		when a.Name+a.Detail LIKE '%15 mg%' then '15'
		when a.Name+a.Detail LIKE '%20 mg%' then '20'
		when a.Name+a.Detail LIKE '%25 mg%' then '25'
		when a.Name+a.Detail LIKE '%30 mg%' then '30'
		when a.Name+a.Detail LIKE '%50 mg%' then '50'
		when a.Name+a.Detail LIKE '%75 mg%' then '75'
		when a.Name+a.Detail LIKE '%25gr%' then '25'
		when a.Name+a.Detail LIKE '%1 g%' then '1'
		when a.Name+a.Detail LIKE '%2 g%' then '2'
		when a.Name+a.Detail LIKE '%0,5 mg%' then '0.5'
		when a.Name+a.Detail LIKE '%0.5 mg%' then '0.5'
		when a.Name+a.Detail LIKE '%1  mg%' then '1'
		when a.Name+a.Detail LIKE '%1 mg%' then '1'
		when a.Name+a.Detail LIKE '%2 mg%' then '2'
		when a.Name+a.Detail LIKE '%2  mg%' then '2'
		when a.Name+a.Detail LIKE '%3 mg%' then '3'
		when a.Name+a.Detail LIKE '%4 mg%' then '4'
		when a.Name+a.Detail LIKE '%5 mg%' then '5'
		when a.Name+a.Detail LIKE '%5  mg%' then '5'
		else '' end else a.Power end,
	Units=case 
		when a.Name+a.Detail LIKE '%25gr%' then a.Units
		when a.Name+a.Detail LIKE '%50 gr%' then a.Units
		when a.Name+a.Detail LIKE '%X 5000cc%' then a.Units
		when a.Name+a.Detail LIKE '%X 5000 cc%' then a.Units
		when a.Name+a.Detail LIKE '%X 1000 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 1000%' then 1000
		when a.Name+a.Detail LIKE '%X 512 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 512%' then 512
		when a.Name+a.Detail LIKE '%X 500 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 500%' then 500
		when a.Name+a.Detail LIKE '%X 400 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 400%' then 400
		when a.Name+a.Detail LIKE '%X 300 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 300%' then 300
		when a.Name+a.Detail LIKE '%X 200 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 200%' then 200
		when a.Name+a.Detail LIKE '%X 120 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 120%' then 120
		when a.Name+a.Detail LIKE '%X 100 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 100%' then 100
		when a.Name+a.Detail LIKE '%X 90 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 90%' then 90
		when a.Name+a.Detail LIKE '%X 50 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 50%' then 50
		when a.Name+a.Detail LIKE '%X 30 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 30%' then 30
		when a.Name+a.Detail LIKE '%X 25 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 25%' then 25
		when a.Name+a.Detail LIKE '%X 20 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 20%' then 20
		when a.Name+a.Detail LIKE '%X 10 ml%' then a.Units
		when a.Name+a.Detail LIKE '%X 10%' then 10
		else a.Units end,
	MUnitID=case when a.MUnitID=0 then case 
		when a.Name+a.Detail LIKE '%mg%' then 3
		else 0 end else a.MUnitID end,
	MUnitName=ISNULL(b.name,''),
	DosageID=case when a.DosageID=0 then case 
		when a.Name+a.Detail LIKE '%comp%' then 201 
		when a.Name+a.Detail LIKE '%f.a%' then 213
		when a.Name+a.Detail LIKE '%frasco-amp%' then 213
		when a.Name+a.Detail LIKE '%frasco amp%' then 213
		when a.Name+a.Detail LIKE '%frascos-amp%' then 213
		when a.Name+a.Detail LIKE '%fr.amp.%' then 213
		when a.Name+a.Detail LIKE '%amp.%' then 211
		when a.Name+a.Detail LIKE '%polvo%' then 206
		when a.Name+a.Detail LIKE '%jbe%' then 205
		when a.Name+a.Detail LIKE '%sachet%' then 222
		when a.Name+a.Detail LIKE '%bidon%' then 223
		when a.Name+a.Detail LIKE '%gel%' then 224
		when a.Name+a.Detail LIKE '%sus%' then 207
		when a.Name+a.Detail LIKE '%gts%' then 16
		when a.Name+a.Detail LIKE '%caps%' then 208
		else 0 end else a.DosageID end,
	DosageName=ISNULL(c.name,''),
	a.BarCode,a.Troquel,a.Gtin,a.Certificate
From pro.Products a
Left Outer Join alf.UnitsOfMeasurement b On 
	case when a.MUnitID=0 then case 
		when a.Name+a.Detail LIKE '%mg%' then 3
		else 0 end else a.MUnitID end=b.MUnitID
Left Outer Join alf.DosageForms c On 
	case when a.DosageID=0 then case 
		when a.Name+a.Detail LIKE '%comp%' then 201 
		when a.Name+a.Detail LIKE '%f.a%' then 213
		when a.Name+a.Detail LIKE '%frasco-amp%' then 213
		when a.Name+a.Detail LIKE '%frasco amp%' then 213
		when a.Name+a.Detail LIKE '%frascos-amp%' then 213
		when a.Name+a.Detail LIKE '%fr.amp.%' then 213
		when a.Name+a.Detail LIKE '%amp.%' then 211
		when a.Name+a.Detail LIKE '%polvo%' then 206
		when a.Name+a.Detail LIKE '%jbe%' then 205
		when a.Name+a.Detail LIKE '%sachet%' then 222
		when a.Name+a.Detail LIKE '%bidon%' then 223
		when a.Name+a.Detail LIKE '%gel%' then 224
		when a.Name+a.Detail LIKE '%sus%' then 207
		when a.Name+a.Detail LIKE '%gts%' then 16
		when a.Name+a.Detail LIKE '%caps%' then 208
		else 0 end else a.DosageID end=c.DosageID
Left Outer Join alf.Laboratories d On a.LaboratoryID=d.LaboratoryID
Left Outer Join alf.Drugs e On a.DrugID=e.DrugID
Where a.ProductID>80000 
Order By a.Name 
