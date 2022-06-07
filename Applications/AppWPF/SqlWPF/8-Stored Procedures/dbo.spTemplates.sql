IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspAddCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspAddCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspUpdCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspUpdCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspDelCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspDelCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspActCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspActCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetCrudTemplateDetails]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetCrudTemplateDetails]
GO

Create Procedure [dbo].[uspGetTemplates]
(
	@MenuID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select TemplateID,Name
			From [dbo].[Templates]
			Where MenuID=@MenuID and Enabled=1 and Active=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [dbo].[uspAddCrudTemplates]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetails varchar(50),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@EntityID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [dbo].[Templates]
				(Name,Active,MenuID,UserControl,CreUser)
				Select Name,Active,MenuID,UserControl,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,MenuID int,UserControl varchar(50))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Set @EntityID=(Select Scope_Identity())

			Insert Into [dbo].[TemplateDetails]
				(TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule)
					Select @EntityID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule
					From OpenXml (@iDoc,@XmlPathDetails,2) 
					With (PageNo tinyint,OrdNum tinyint,
					Field varchar(30),Label varchar(30),AssemblyName varchar(60),
					ClassName varchar(60),StyleName varchar(60),CntAddRow bit,
					CntVerticalOrientation bit,CntIsRequired bit,
					CntIsGridQuery bit,CntTipNote varchar(200),CntIsReadOnly bit,
					LblWidth int,LblFontSize tinyint,LblAlignment varchar(6),
					LblFontStyle varchar(50),LblForeGround varchar(20),
					LblBackGround varchar(20),ValWidth int,ValFontSize tinyint,
					ValBinding bit,TxtAlignment varchar(6),
					TxtCharacterCasing varchar(6),TxtDataType varchar(20),
					TxtMask varchar(20),TxtStringFormatEnabled varchar(20),
					TxtStringFormatDisabled varchar(20),TxtValidationRule varchar(50))
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspUpdCrudTemplates]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetails varchar(50),@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[Templates]
				Set Name=x.Name,Active=x.Active,
					MenuID=x.MenuID,UserControl=x.UserControl,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [dbo].[Templates] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TemplateID int,Name char(30),Active bit,
						MenuID int,UserControl varchar(50)) x
				Where a.TemplateID=x.TemplateID	
			Set @Flag=@@Rowcount

			Delete From [dbo].[TemplateDetails]
				Where TemplateID in (Select TemplateID From	
				OpenXml (@iDoc,@XmlPathDetails,2) With (TemplateID int)
				Group By TemplateID)
			Insert Into [dbo].[TemplateDetails]
				(TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule)
					Select TemplateID,PageNo,OrdNum,Field,Label,AssemblyName,ClassName,
					StyleName,CntAddRow,CntVerticalOrientation,CntIsRequired,
					CntIsGridQuery,CntTipNote,CntIsReadOnly,LblWidth,LblFontSize,
					LblAlignment,LblFontStyle,LblForeGround,LblBackGround,
					ValWidth,ValFontSize,ValBinding,TxtAlignment,
					TxtCharacterCasing,TxtDataType,TxtMask,TxtStringFormatEnabled,
					TxtStringFormatDisabled,TxtValidationRule
					From OpenXml (@iDoc,@XmlPathDetails,2) 
					With (TemplateID int,PageNo tinyint,OrdNum tinyint,
					Field varchar(30),Label varchar(30),AssemblyName varchar(60),
					ClassName varchar(60),StyleName varchar(60),CntAddRow bit,
					CntVerticalOrientation bit,CntIsRequired bit,
					CntIsGridQuery bit,CntTipNote varchar(200),CntIsReadOnly bit,
					LblWidth int,LblFontSize tinyint,LblAlignment varchar(6),
					LblFontStyle varchar(50),LblForeGround varchar(20),
					LblBackGround varchar(20),ValWidth int,ValFontSize tinyint,
					ValBinding bit,TxtAlignment varchar(6),
					TxtCharacterCasing varchar(6),TxtDataType varchar(20),
					TxtMask varchar(20),TxtStringFormatEnabled varchar(20),
					TxtStringFormatDisabled varchar(20),TxtValidationRule varchar(50))
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetCrudTemplates] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[Templates]'
		Set @Columns='Templateid,name,active,menuid,usercontrol,enabled,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetCrudTemplates] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(500),@Sql varchar(1000)
		Set @Source='[dbo].[vTemplates]'
		Set @Columns='Templateid,name,active,enabled,
			padid,padname,menuid,menuname,usercontrol,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspActCrudTemplates] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [dbo].[Templates] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [dbo].[Templates]
			Where TemplateID In (Select TemplateID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TemplateID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [dbo].[uspGetCrudTemplateDetails] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Begin Try
		Declare @Sql varchar(1000)
		Set @Sql='Select * From [dbo].[TemplateDetails] Where TemplateID='+
			Convert(char,@EntityID)
		Exec(@Sql)
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO