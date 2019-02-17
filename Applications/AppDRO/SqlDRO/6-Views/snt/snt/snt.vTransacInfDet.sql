IF EXISTS(SELECT 1 from sys.views where name='vTransacErrSum' and type='v')
	DROP VIEW [snt].[vTransacErrSum]
IF EXISTS(SELECT 1 from sys.views where name='vTransacInfSum' and type='v')
	DROP VIEW [snt].[vTransacInfSum]
IF EXISTS(SELECT 1 from sys.views where name='vTransacPenDet' and type='v')
	DROP VIEW [snt].[vTransacPenDet]
IF EXISTS(SELECT 1 from sys.views where name='vTransacAnnDet' and type='v')
	DROP VIEW [snt].[vTransacAnnDet]
IF EXISTS(SELECT 1 from sys.views where name='vTransacInfDet' and type='v')
	DROP VIEW [snt].[vTransacInfDet]
GO
Create View [snt].[vTransacInfDet]
As
Select * From [erp].[vTransacInfDet]
GO
Create View [snt].[vTransacAnnDet]
As
Select * From [erp].[vTransacAnnDet]
GO
Create View [snt].[vTransacPenDet]
As
Select * From [erp].[vTransacPenDet]
GO
Create View [snt].[vTransacInfSum]
As
Select * From [erp].[vTransacInfSum]
GO
Create View [snt].[vTransacErrSum]
As
Select * From [erp].[vTransacErrSum]
GO