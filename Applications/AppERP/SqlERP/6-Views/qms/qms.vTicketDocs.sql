IF EXISTS(SELECT 1 from sys.views where name='vTicketDocs' and type='v')
	DROP VIEW [qms].[vTicketDocs]
GO
-- esta vista muestra el ultimo desvio de cada comprobante
Create View [qms].[vTicketDocs]
As
Select DocTyp,DocID,TicketID,Ticket From
(
	Select a.DocTyp,a.DocID,a.TicketID,Ticket=b.StdID,
		ROW_NUMBER() Over (Partition by a.DocID order by a.TicketID Desc) y
		From [qms].[TicketDocs] a
		Left Outer Join [qms].[Tickets] b On a.TicketID=b.DocID
) z
Where y=1
GO