IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetPrinterTrays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrinterTrays]
GO

Create Procedure [dbo].[uspGetPrinterTrays]
(
	@PrintFormName varchar(20),
	@ComputerName varchar(20),
	@MenuID int,
	@UserLog varchar(20)
)
As
Begin
	Declare @UserGroupName varchar(20),@UserID int,
		@PrintServerID int,@PrintServer varchar(20),
		@UserGroupID int,@ComputerID int,
		@PrintTrayID int,@PrintFormID int,
		@ComputerLocation varchar(50)
	If @UserLog<>''
		Begin
			Set @UserID=(Select UserID From [dbo].[Users] Where UserName=@UserLog)
			Set @UserGroupName=(Select b.Name From [dbo].[Users] a
				Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
				Where a.UserName=@UserLog)
		End
	If @UserGroupName Is Null Set @UserGroupName=''
	Set @PrintFormID=(Select PrintFormID From [dbo].[PrintForms]
		Where Name=@PrintFormName)
	If @PrintFormID Is Null Set @PrintFormID=0
	Set @PrintServerID=(Select a.PrintServerID 
		From [dbo].[Computers] a
		Left Outer Join [dbo].[PrintServers] b On a.PrintServerID=b.PrintServerID
		Where a.Name=@ComputerName and b.Active=1)
	If @PrintServerID Is Null
		Begin
			Set @PrintServerID=(Select a.PrintServerID 
				From [dbo].[UserGroups] a
				Left Outer Join [dbo].[PrintServers] b On a.PrintServerID=b.PrintServerID
				Where a.Name=@UserGroupName and b.Active=1)
			If @PrintServerID Is Null	
				Set @PrintServerID=(Select Top 1 PrintServerID From [dbo].[PrintServers]
					Where Enabled=1 and Active=1 Order By PrintServerID)
		End
	Set @PrintServer=(Select Name From [dbo].[PrintServers]
		Where PrintServerID=@PrintServerID)
	if @PrintServer Is Null Set @PrintServer=''
	Set @UserGroupID=(Select UserGroupID From [dbo].[UserGroups]
		Where Name=@UserGroupName)
	If @UserGroupID Is Null Set @UserGroupID=0
	Select @ComputerID=ComputerID,@ComputerLocation=isnull(b.Name,'')
		From [dbo].[Computers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
		Where a.Name=@ComputerName
	If @ComputerID Is Null Set @ComputerID=0
	Set @PrintTrayID=(Select a.PrintTrayID From [dbo].[PrinterMenuUsers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
		Where UserID=@UserID and MenuID=@MenuID
			and (a.LocationID=0 or @ComputerLocation=b.Name))
	If IsNull(@PrintTrayID,0)=0
		Set @PrintTrayID=(Select PrintTrayID From [dbo].[ComputerForms]
			Where PrintFormID=@PrintFormID and ComputerID=@ComputerID)
	If IsNull(@PrintTrayID,0)=0
		Begin
			Set @PrintTrayID=(Select PrintTrayID From [dbo].[UserGroupForms]
				Where PrintFormID=@PrintFormID and UserGroupID=@UserGroupID)			
			If @PrintTrayID Is Null Or @PrintTrayID=0
				Begin
					Set @PrintTrayID=(Select PrintTrayID From [dbo].[ComputerForms]
						Where PrintFormID=@PrintFormID and ComputerID=1)
					If @PrintTrayID Is Null Set @PrintTrayID=0
				End
		End
	Select PrintTrayID,Printer,PrinterName,Location,IsDefault=1,Tray,
		PrinterTrayName=case 
		    when LocalPrinter<>'' then '\\'+LocalPrinter+'\' 
			when @PrintServer<>'' then '\\'+@PrintServer+'\' 
			else '' end+PrinterName,
		OrdNum=case when rtrim(@ComputerLocation)=rtrim(Location)
			then 0 else 1 end,
		OrdTray=0
		From [dbo].[vPrinterTrays]
		Where PrintTrayID=@PrintTrayID and Active=1
	Union
	Select PrintTrayID,Printer,PrinterName,Location,IsDefault=0,Tray,
		PrinterTrayName=case 
		    when LocalPrinter<>'' then '\\'+LocalPrinter+'\' 
			when @PrintServer<>'' then '\\'+@PrintServer+'\' 
			else '' end+PrinterName,
		OrdNum=case when rtrim(@ComputerLocation)=rtrim(Location) then 0 else 1 end,
		OrdTray=case when PrintFormName=@PrintFormName then 0 else 1 end
		From [dbo].[vPrinterTrays]
		Where PrintFormID In (Select b.PrintFormID From [dbo].[PrintForms] a
				Left Outer Join [dbo].[PrintForms] b On a.PaperSizeID=b.PaperSizeID
					and a.Orientation=b.Orientation
				Where a.Name=@PrintFormName)
			and PrintTrayID<>@PrintTrayID 
			and Active=1 and IsPrivate=0
End	
GO
