IF EXISTS(SELECT 1 from sys.views where name='vDetourDocs' and type='v')
	DROP VIEW [qms].[vDetourDocs]
GO
-- esta vista muestra el ultimo desvio de cada comprobante
Create View [qms].[vDetourDocs]
As
Select DocTyp,DocID,DetourID,Detour From
(
	Select a.DocTyp,a.DocID,a.DetourID,Detour=b.StdID,
		ROW_NUMBER() Over (Partition by a.DocID order by a.DetourID Desc) y
		From [qms].[DetourDocs] a
		Left Outer Join [qms].[Detours] b On a.DetourID=b.DocID
) z
Where y=1
GO