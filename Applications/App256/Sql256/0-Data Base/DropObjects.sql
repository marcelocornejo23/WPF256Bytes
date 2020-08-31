IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fdPermissions]'))
	Drop Trigger [dbo].[fdPermissions]
GO

IF EXISTS(SELECT 1 from sys.views where name='vProductDrugs' and type='v')
	DROP VIEW [alf].[vProductDrugs]
GO

IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pur].[ufnGetProductPricePur]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [pur].[ufnGetProductPricePur]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetCrudLaboratories]
GO
