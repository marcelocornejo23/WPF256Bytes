Update [alf].[Laboratories] Set Name='DOMINGUEZ'
	From [alf].[Laboratories] Where LaboratoryID=67

Update [alf].[DosageForms]
	Set Name='CAPSULAS/SOFTGELS',Singular='CAPSULA/SOFTGEL' From [alf].[DosageForms] Where DosageID=2
Update [alf].[DosageForms]
	Set Name='CAPSULAS PARA INHALAR',Singular='CAPSULA PARA INHALAR' From [alf].[DosageForms] Where DosageID=61
Update [alf].[DosageForms]
	Set Name='CAPSULAS PARA INHALAR+APLICADOR',Singular='CAPSULA P/INHALAR+APLICADOR' From [alf].[DosageForms] Where DosageID=62
Update [alf].[DosageForms]
	Set Name='COSMETICOS',Singular='COSMETICO' From [alf].[DosageForms] Where DosageID=65
Update [alf].[DosageForms]
	Set Name='GELES OFTALMICOS',Singular='GEL OFTALMICO' From [alf].[DosageForms] Where DosageID=19
Update [alf].[DosageForms]
	Set Name='GOTAS OPTICAS',Singular='GOTA OPTICA' From [alf].[DosageForms] Where DosageID=20
Update [alf].[DosageForms]
	Set Name='GOTAS OFTALMICAS/COLIRIOS',Singular='GOTA OFTALMICA/COLIRIO' From [alf].[DosageForms] Where DosageID=8				
Update [alf].[DosageForms]
	Set Name='JABON',Singular='' From [alf].[DosageForms] Where DosageID=23
Update [alf].[DosageForms]
	Set Name='LAPICES LABIALES',Singular='LAPIZ LABIAL' From [alf].[DosageForms] Where DosageID=46
Update [alf].[DosageForms]
	Set Name='PROFILACTICOS',Singular='PROFILACTICO' From [alf].[DosageForms] Where DosageID=50
Update [alf].[DosageForms]
	Set Name='SOLUCION DE USO EXTERNO/LOCION' From [alf].[DosageForms] Where DosageID=27
Update [alf].[DosageForms]
	Set Name='APOSITOS/CURITAS/ADHESIVOS' 
	From [alf].[DosageForms] Where DosageID=45
Update [alf].[DosageForms]
	Set Name='BATIDOS/PURE/JUGOS/OTROS ALIMENTOS' 
	From [alf].[DosageForms] Where DosageID=44
Update [alf].[DosageForms]
	Set Name='CREMAS/GELES/POMADAS/UNGUENTOS' 
	From [alf].[DosageForms] Where DosageID=4
Update [alf].[DosageForms]
	Set Name='JARABE/SUSPENSION ORAL/POLVO PARA USO ORAL' 
	From [alf].[DosageForms] Where DosageID=10
Update [alf].[DosageForms]
	Set Name='SHAMPOO/JABON LIQUIDO' 
	From [alf].[DosageForms] Where DosageID=12
Update [alf].[DosageForms]
	Set Name='SOBRES CON LAMINA DISPERSABLE DE USO BUCAL' 
	From [alf].[DosageForms] Where DosageID=67
Update [alf].[DosageForms]
	Set Name='SOLUC.P/LAVADO Y CONSERVACION DE ORGANOS' 
	From [alf].[DosageForms] Where DosageID=72
Update [alf].[DosageForms] 
	Set Active=case when 
	DosageID IN (16,9,23,51,18,40,8,6,5,13,27,14,30,46,29,19,7,35,52,39,26,48,
                  33,56,36,34,58,45,50,37,57,32,22,20,41,38,17,15,63,21,
                  61,62,55,47,31,44,64,65,66,67,68,69,70,71,72) then 1 else 0 end
    From [alf].[DosageForms]          
GO
Delete From [alf].[DosageForms] Where DosageID>200
Set Identity_Insert [alf].[DosageForms] On
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (201,'COMPRIMIDOS','X 1 COMPRIMIDO',1)
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (202,'CREMA','',1)	
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (203,'GEL','',1)	
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (204,'POMADA','',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (205,'JARABE','',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (206,'POLVO','',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (207,'SUSPENSION ORAL','',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (208,'CAPSULAS','CAPSULA',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (209,'SHAMPOO','',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (210,'LIOFILIZADOS','LIOFILIZADO',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (211,'AMPOLLAS','X 1 AMPOLLA',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (212,'UNGENTO','',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (213,'FRASCO AMPOLLA','X 1 FRASCO AMPOLLA',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (214,'AEROSOLES','AEROSOL',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (215,'SPRAY','',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (216,'AGUJAS','AGUJA',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (217,'PASTILLAS','PASTILLA',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (218,'GRAGEAS','GRAGEA',1)		
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (219,'TABLETAS','TABLETA',1)	
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (220,'LANCETAS','LANCETA',1)
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (221,'SOFTGELS','SOFTGEL',1)
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (222,'SACHET','',1)
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (223,'BIDON','',1)
Insert Into [alf].[DosageForms]
	(DosageID,Name,Singular,Active) Values (224,'GELES','GEL',1)
Set Identity_Insert [alf].[DosageForms] Off
GO

Update [pro].[Products]
	Set DosageID=case when DosageID in (1,54) and UPPER(detail) like '%COMP%' then 201
            when DosageID=4 and UPPER(detail) like '%CR%' then 202
            when DosageID=4 and UPPER(detail) like '%GEL%' then 203
            when DosageID=4 and UPPER(detail) like '%POM%' then 204
            when DosageID=4 and UPPER(detail) like '%PDA%' then 204
            when DosageID=4 and UPPER(name) like '%GEL%' then 203
            when DosageID in(1,10) and UPPER(detail) like '%JBE%' then 205
            when DosageID in(1,10) and UPPER(detail) like '%PVO%' then 206
            when DosageID IN (1,10) and UPPER(detail) like '%SUSP%' then 207
            when DosageID=2 and UPPER(detail) like '%CAP%' then 208
            when DosageID=2 and UPPER(detail) like '%PS.%' then 208
            when DosageID IN (1,12) and UPPER(detail) like '%SHAMP%' then 209
            when DosageID IN (1,12) and UPPER(detail) like '%JAB%' then 23
            when DosageID IN (1,3) and UPPER(detail) like '%INY%' then 211
            when DosageID=4 and UPPER(detail) like '%UNG%' then 212
            when DosageID=3 and UPPER(detail) like '%F.A%' then 213
            when DosageID=24 and UPPER(detail) like '%AER%' then 214
            when DosageID=24 and UPPER(detail) like '%SPRAY%' then 215
            when DosageID=42 and UPPER(detail) like '%LANCE%' then 220
            when DosageID=42 and UPPER(detail) like '%AGUJA%' then 216
            when DosageID in (1,54) and UPPER(detail) like '%PAST%' then 217
            when DosageID in (1,54) and UPPER(detail) like '%GRAG%' then 218
            when DosageID in (1,54) and UPPER(detail) like '%TAB%' then 219
            when DosageID in (1,54) and UPPER(detail) like '%CAP%' then 208
            when DosageID=3 and UPPER(detail) like '%FCO%' and (UPPER(detail) like '%AMP%' OR UPPER(detail) like '%A.X') then 213
            when DosageID=3 and UPPER(detail) like '%LIOF%' then 210
            when DosageID=3 and UPPER(detail) like '%FCO.A.X%' then 213
            when DosageID=2	and UPPER(detail) like '%SOFT%' then 221
            when DosageID=2	and UPPER(detail) like '%PSULAS%' then 208
            when DosageID=2	and UPPER(detail) like '%COMP%' then 201
            when DosageID=2 then 208
            when DosageID=1 and UPPER(detail) like '%F.A.X%' then 213
            when DosageID=1 and UPPER(detail) like '%PDA%' then 204
	else DosageID end
	From [pro].[Products]
GO	
		
		