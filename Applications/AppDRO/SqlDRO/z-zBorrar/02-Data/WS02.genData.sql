Delete From gen.StdCauses
GO
Set Identity_Insert gen.StdCauses On
Insert Into gen.StdCauses
	(StdCauseID,Name,Active)
	Select StdCauseID=case when CauseID>90 then CauseID-90 else CauseID end,
		Name,Active=1
		From WS02.ERPBosch.dbo.RegCauses
	Union
	Select StdCauseID=700+DelRetID,Name,Active=1
		From WS02.ERPBosch.Logistics.DeliveryRet
		
Set Identity_Insert gen.StdCauses Off
GO
