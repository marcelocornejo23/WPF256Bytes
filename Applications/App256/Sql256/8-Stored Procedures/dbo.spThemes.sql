IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetThemesApp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetThemesApp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetThemeByUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetThemeByUser]
GO

Create Procedure [dbo].[uspGetThemesApp]
As
Begin
	Select ThemeID,Name,Skin,Active
		From [dbo].[Themes] 
End	
GO

Create Procedure [dbo].[uspGetThemeByUser] 
	(
		@UserName Char(20),
		@RetVal VarChar(40) OutPut
	)
With Encryption
As
Begin
	Set Xact_Abort,  NoCount On
	Declare @ThemeID int,@Skin varchar(20),
		@Resolution varchar(15),@FormZoom int
	Select @ThemeID=ThemeID,@Resolution=Resolution,@FormZoom=FormZoom
		From [dbo].[Users] Where rtrim(UserName)=rtrim(@UserName)
	Select @Skin=Skin From [dbo].[Themes] Where ThemeID=@ThemeID
	Set @RetVal=isnull(@Skin,'')+'*'+
		isnull(@Resolution,'')+'*'+
		Convert(char(3),isnull(@FormZoom,0))
End
GO