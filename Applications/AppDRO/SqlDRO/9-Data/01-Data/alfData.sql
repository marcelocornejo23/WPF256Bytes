Delete From [alf].[ControlTypes]
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[alf].[ControlTypes]', RESEED, 0);
Set Identity_Insert [alf].[ControlTypes] On
Insert Into [alf].[ControlTypes]
	(CTypeID,Name) values (1,'NO CONTROLADO')
Insert Into [alf].[ControlTypes]
	(CTypeID,Name) values (2,'PSICOTROPICOS LISTA II')
Insert Into [alf].[ControlTypes]
	(CTypeID,Name) values (3,'PSICOTROPICOS LISTA III')
Insert Into [alf].[ControlTypes]
	(CTypeID,Name) values (4,'PSICOTROPICOS LISTA IV')
Insert Into [alf].[ControlTypes]
	(CTypeID,Name) values (5,'ESTUPEFACIENTES LISTA I')
Insert Into [alf].[ControlTypes]
	(CTypeID,Name) values (6,'ESTUPEFACIENTES LISTA II')
Insert Into [alf].[ControlTypes]
	(CTypeID,Name) values (7,'ESTUPEFACIENTES LISTA III')
Insert Into [alf].[ControlTypes]
	(CTypeID,Name) values (8,'SUCCINILCOLINA')
Insert Into [alf].[ControlTypes]
	(CTypeID,Name) values (9,'VENTA VIGILADA')
Set Identity_Insert [alf].[ControlTypes] Off
GO

Delete From [alf].[SaleTypes]
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[alf].[SaleTypes]', RESEED, 0);
Set Identity_Insert [alf].[SaleTypes] On
Insert Into [alf].[SaleTypes]
	(STypeID,Name) values (1,'VENTA LIBRE')
Insert Into [alf].[SaleTypes]
	(STypeID,Name) values (2,'VENTA BAJO RECETA')
Insert Into [alf].[SaleTypes]
	(STypeID,Name) values (3,'VENTA BAJO RECETA ARCHIVADA')
Insert Into [alf].[SaleTypes]
	(STypeID,Name) values (4,'VENTA BAJO RECETA OFICIAL')
Insert Into [alf].[SaleTypes]
	(STypeID,Name) values (5,'PENDIENTE')
Insert Into [alf].[SaleTypes]
	(STypeID,Name) values (6,'BAJO CONTROL MEDICO RECOMENDADO')
Insert Into [alf].[SaleTypes]
	(STypeID,Name) values (7,'NO CLASIFIADO')
Delete From [alf].[SizeTypes]
Set Identity_Insert [alf].[SaleTypes] Off
GO

Delete From [alf].[SizeTypes]
IF @@ROWCOUNT>0
	DBCC CHECKIDENT ('[alf].[SizeTypes]', RESEED, 0);
Set Identity_Insert [alf].[SizeTypes] On
Insert Into [alf].[SizeTypes]
	(ZTypeID,Name) values (1,'MENOR')
Insert Into [alf].[SizeTypes]
	(ZTypeID,Name) values (2,'SIGUIENTE')
Insert Into [alf].[SizeTypes]
	(ZTypeID,Name) values (3,'GRANDE (DOS PRESENTACIONES)')
Insert Into [alf].[SizeTypes]
	(ZTypeID,Name) values (4,'GIGANTE')
Insert Into [alf].[SizeTypes]
	(ZTypeID,Name) values (5,'GRANDE (DE MAS DE DOS PRESENTACIONES')
Insert Into [alf].[SizeTypes]
	(ZTypeID,Name) values (6,'ANTIBIOTICO MONODOSIS')
Insert Into [alf].[SizeTypes]
	(ZTypeID,Name) values (7,'ANTIBIOTICO MULTIDOSIS')
Insert Into [alf].[SizeTypes]
	(ZTypeID,Name) values (8,'SOLUCIONES PARENTERALES')
Insert Into [alf].[SizeTypes]
	(ZTypeID,Name) values (10,'NO CLASIFICADO')
Insert Into [alf].[SizeTypes]
	(ZTypeID,Name) values (11,'HOSPITALARIO')
Set Identity_Insert [alf].[SizeTypes] Off
GO
