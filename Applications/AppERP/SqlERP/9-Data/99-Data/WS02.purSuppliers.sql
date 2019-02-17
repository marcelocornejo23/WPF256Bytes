--Select a.CustomerID,a.Name,a.AccDeuID,b.Name,a.AccAcrID,c.Name
--From sal.Customers a
--Left Outer Join acc.Accounts b On a.AccDeuID=b.AccountID
--Left Outer Join acc.Accounts c On a.AccAcrID=c.AccountID

--Select a.SupplierID,a.Name,a.AccDeuID,b.Name,a.AccAcrID,c.Name,a.cuit,e.name
--From pur.Suppliers a
--Left Outer Join acc.Accounts b On a.AccDeuID=b.AccountID
--Left Outer Join acc.Accounts c On a.AccAcrID=c.AccountID
--Left Outer Join WS02.ERP256BYTES.PURCHASING.SUPPLIERS d On a.SupplierID=d.SupplierID
--Left Outer Join WS02.ERP256BYTES.ACCOUNTING.ACCOUNTS e on d.AccountAcrID=e.AccountID
--order by a.name

Update pur.Suppliers 
	Set AccDeuID='',AccAcrID=''
	From pur.Suppliers 
-- proveedores
Update pur.Suppliers 
	Set AccDeuID='2110000',AccAcrID='1410000'
	From pur.Suppliers 
	Where SupplierID In (1,2,7,12,13,14,15,18,20,22,23,25,63,116,10004,
		10007,10014,10019,10022,10023,10024,10029,10065,10121,10122,9,104,10062,
		10147,10163,10164,10165,82,128,10006,10009,10011,10012,10013,10057,10058)
-- muebles y utiles
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='1530000'
	From pur.Suppliers 
	Where SupplierID In (8,10,10154,10155)
-- combustible
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='5302700'
	From pur.Suppliers 
	Where SupplierID In (19,26,50,51,61,77,80,89,10085,10100,10105,10107,
		10108,10109,10110,10116,10118,10119,10123,10126,10127,10128,10129,
		10130,10131,10134,10135,10136,10137,10138,10139,10140,10141,10142,
		10143,10149,10150,10148,10151,10152,101,38,43,95,109,10102,10114,
		10000,10158,10097,37)

-- gastos de representacion
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='5340000'
	From pur.Suppliers 
	Where SupplierID In (31,33,34,35,74,75,76,78,83,84,87,114,132,
		10001,10016,10044,10045,10047,10052,10053,10076,10077,10078,
		10088,10089,10091,10010,53,135)
-- mantenimiento de vehiculos
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='5350000'
	From pur.Suppliers 
	Where SupplierID In (16,17,24,28,72,73,100,107,110,113,10072,10073,10111)
-- obra social
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='5280000'
	From pur.Suppliers 
	Where SupplierID In (10060)
-- indumentaria vestimenta
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='5250000'
	From pur.Suppliers 
	Where SupplierID In (29,60,65,79,90,94,98,99,108,117,133,10026,10027,134,10106,112,
		10028,10030,10031,10032,10033,10034,10035,10037,10038,10040,10079,71,91,39,
		10041,10042,10043,10086,10087,10090,10092,10093,10094,10099,10101,10117,10159,10160)
-- telefonia celular
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='5230000'
	From pur.Suppliers 
	Where SupplierID In (44)
-- internet
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='5240000'
	From pur.Suppliers 
	Where SupplierID In (118,41,48)
-- imprenta
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='5270000'
	From pur.Suppliers 
	Where SupplierID In (4,96)
-- alquileres
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='5210000'
	From pur.Suppliers 
	Where SupplierID In (10153)
-- gastos varios
Update pur.Suppliers 
	Set AccDeuID='2120000',AccAcrID='5390000'
	From pur.Suppliers
	Where AccAcrID=''
GO

