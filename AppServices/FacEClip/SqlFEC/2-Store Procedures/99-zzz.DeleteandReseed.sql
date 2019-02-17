Delete From [gen].[DocStates]
Delete From [sal].[Invoices]
DBCC CHECKIDENT ('[gen].[Documents]', RESEED, 0)
Delete From [sal].[DispatchNotes]
DBCC CHECKIDENT ('[sal].[DispatchNotes]', RESEED, 0)
GO
