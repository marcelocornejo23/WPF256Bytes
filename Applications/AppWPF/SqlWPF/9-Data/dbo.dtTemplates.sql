--DBCC CHECKIDENT ('[Templates]', RESEED, 0)
--GO
Delete From dbo.TemplateDetails
Delete From dbo.Templates
GO
Set Identity_Insert dbo.Templates On
Insert Into dbo.Templates
	(templateid,name,menuid,active)
	values (1,'UserLevels',2,1)
Set Identity_Insert dbo.Templates Off	
GO

Insert Into dbo.TemplateDetails 
	(TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,StyleName,
		CntAddRow,CntIsGridQuery,CntIsRequired,CntTipNote,
		CntVerticalOrientation,CntIsReadOnly,LblAlignment,LblBackGround,LblFontSize,
		LblFontStyle,LblForeGround,LblWidth,ValBinding,ValFontSize,ValWidth,
		TxtAlignment,TxtCharacterCasing,TxtDataType,TxtMask,TxtMaxLength,
		TxtStringFormatDisabled,TxtStringFormatEnabled,TxtValidationRule)
	Values (1,0,1,'UserLevelID','ID','','CustomControls.ccLblTextBox',
		'wpfIDAutoIncrementalStyle',1,1,1,'',1,1,'Justify','Transparent',11,'Italic','Black',100,1,11,20,
		'Left','Normal','','',2,'00;;##','##','')
Insert Into dbo.TemplateDetails 
	(TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,StyleName,
		CntAddRow,CntIsGridQuery,CntIsRequired,CntTipNote,
		CntVerticalOrientation,CntIsReadOnly,LblAlignment,LblBackGround,LblFontSize,
		LblFontStyle,LblForeGround,LblWidth,ValBinding,ValFontSize,ValWidth,
		TxtAlignment,TxtCharacterCasing,TxtDataType,TxtMask,TxtMaxLength,
		TxtStringFormatDisabled,TxtStringFormatEnabled,TxtValidationRule)
	Values (1,0,2,'Name','Descripcion','','CustomControls.ccLblTextBox',
		'LbvTextBoxStyle',1,1,1,'',1,0,'Justify','Transparent',11,'Italic','Black',100,1,11,150,
		'Left','Normal','','',30,'00;;##','##','')
GO

Update dbo.Permissions Set TemplateID=1
	From dbo.Permissions 
	Where userid=1 and menuid=2
GO

--select * from dbo.Templates
--select * from dbo.TemplateDetails ORDER BY OrdNum 
--GO
