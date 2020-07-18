-- REVISAR DROGAS QUE NO TIENEN PRODUCTOS
Select *
From alf.Drugs 
Where DrugID Not In (Select DrugID From alf.ProductDrugs)

-- PRODUCTOS SIN POTENCIA
Select * From alf.vProductDrugs
Where Power=''

-- PRODUCTOS SIN UNIDAD DE MEDIDA DE CONCENTRACION
Select * From alf.vProductDrugs
Where MUnitID=0