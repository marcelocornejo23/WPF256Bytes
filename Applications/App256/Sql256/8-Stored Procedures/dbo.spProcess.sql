IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetProcess]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetProcFolder]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetProcFolder]
GO

Create Procedure [dbo].[uspGetProcFolder]
	(@ProcName varchar(100),@RetVal varchar(100) output)
As
Begin
	Select @RetVal=Folder
		From [dbo].[Process]
		Where upper(rtrim(Name))=upper(rtrim(@ProcName))
	If @RetVal is null Set @RetVal=''
End	
GO

Create Procedure [dbo].[uspGetProcess]
As
Begin
	Select ProcID,Name,Folder
		From [dbo].[Process]
End	
GO
