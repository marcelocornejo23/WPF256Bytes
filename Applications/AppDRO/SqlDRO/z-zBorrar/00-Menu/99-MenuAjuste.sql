delete FROM dbo.PadMenu 
where PadID in (11,12)

delete from dbo.Menu where Header='Tablero de Control'

Update dbo.Menu set SubMenu='Varios'
from dbo.Menu 
where Header in ('Ofertas Especiales','Administracion de Cuentas','Reportes de Cuentas',
	'Tipos Insc. Iva','Tipos Insc. Ganancias','Tipos Insc. Ing.Brutos',
	'Formas de Pago','Tasas de Iva','Transferencias Recibidas','Control de Stock',
	'Reportes de Control','Reportes de Faltantes')