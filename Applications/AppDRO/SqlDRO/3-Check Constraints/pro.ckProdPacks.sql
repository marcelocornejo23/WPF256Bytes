IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.ProPacks_LabelCode]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[ProPacks]'))
	ALTER TABLE [pro].[ProPacks] DROP CONSTRAINT [CK_pro.ProPacks_LabelCode]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkProPacksLabelCode]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkProPacksLabelCode]
GO

Create Or Alter Function [pro].[ufnChkProdPacksLabelCode]
	(@LabelCode varchar(100),@PackID int)
Returns varchar(100)
AS
Begin
	Declare @RetVal varchar(100)
	Set @RetVal=(Select Top 1 LabelCode From [pro].[ProdPacks]
		Where LabelCode=@LabelCode and Active=1 and PackID<>@PackID)
	If @RetVal is null 
		Set @RetVal='XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX'
	Return (@RetVal)
End
GO
Alter Table [pro].[ProdPacks]
	With NoCheck Add Constraint [CK_pro.ProdPacks_LabelCode]
	Check ([LabelCode]='' Or 
		[LabelCode]<>[pro].[ufnChkProdPacksLabelCode]([LabelCode],[PackID]))
GO
ALTER TABLE [pro].[ProdPacks] CHECK CONSTRAINT [CK_pro.ProdPacks_LabelCode]
GO

