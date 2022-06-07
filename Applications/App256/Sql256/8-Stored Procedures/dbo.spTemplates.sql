IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetTemplate]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetTemplateDetails]
GO

Create Procedure [dbo].[uspGetTemplateDetails]
	(@TemplateID int)
As
Begin
	Select a.TemplateID,b.PageNo,b.OrdNum,b.Field,b.Label,b.AssemblyName,
		b.ClassName,b.StyleName,b.CntAddRow,b.CntIsGridQuery,
		b.CntIsRequired,b.CntTipNote,b.CntIsReadOnly,
		b.CntVerticalOrientation,b.LblAlignment,b.LblBackGround,
		b.LblFontSize,b.LblFontStyle,b.LblForeGround,b.LblWidth,
		b.ValBinding,b.ValFontSize,b.ValWidth,
		b.TxtAlignment,b.TxtCharacterCasing,b.TxtDataType,b.TxtMask,
		b.TxtMaxLength,b.TxtStringFormatDisabled,b.TxtStringFormatEnabled,
		b.TxtValidationRule
		From [dbo].[Templates] a
		Left Outer Join [dbo].[TemplateDetails] b On a.TemplateID=b.TemplateID
		Where a.TemplateID=@TemplateID and Active=1
			and b.TemplateID is not null
End	
GO
