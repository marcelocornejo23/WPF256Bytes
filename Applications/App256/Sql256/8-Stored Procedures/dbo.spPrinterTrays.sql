IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetPrinterTrays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetPrinterTrays]
GO

Create or Alter Procedure [dbo].[uspGetPrinterTrays]
(
	@PrintFormName varchar(20),
	@ComputerName varchar(20),
	@MenuID int,
	@UserLog varchar(20)
)
As
Begin
	--PrintServer Prioridades (Computers,Location,UserGroups,Primer PrintServer)
	--PrintTrayID Prioridades (MenuID,ComputerForms,LocationForms,UserGroupForms,ComputerForms Primer Computer)
	Declare @UserID int,@UserGroupID int,@UserGroupName varchar(20),
		@PrintServerID int,@PrintServer varchar(20),
		@PrintTrayID int,@PrintFormID int,@LocationID int,
		@ComputerID int,@ComputerLocation varchar(50)
	Select @UserID=a.UserID,@UserGroupID=a.UserGroupID,@UserGroupName=b.Name
		From [dbo].[Users] a
		Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
		Where a.UserName=@UserLog
	Select @PrintFormID=PrintFormID From [dbo].[PrintForms]
		Where Name=@PrintFormName
	Select @ComputerID=a.ComputerID,@ComputerLocation=b.Name,
		@PrintServerID=a.PrintServerID,@LocationID=b.LocationID
		From [dbo].[Computers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
		Left Outer Join [dbo].[PrintServers] c On c.PrintServerID=
			case when a.PrintServerID>0 then a.PrintServerID else b.PrintServerID end
		Where a.Name=@ComputerName and c.Active=1
	Set @UserID=isnull(@UserID,0)
	Set @UserGroupID=isnull(@UserGroupID,0)
	Set @UserGroupName=isnull(@UserGroupName,'')
	Set @PrintFormID=isnull(@PrintFormID,0)
	Set @ComputerID=isnull(@ComputerID,0)
	Set @ComputerLocation=isnull(@ComputerLocation,'')
	Set @LocationID=isnull(@LocationID,0)
	If isnull(@PrintServerID,0)=0
		Begin
			Select @PrintServerID=a.PrintServerID 
				From [dbo].[UserGroups] a
				Left Outer Join [dbo].[PrintServers] b On a.PrintServerID=b.PrintServerID
				Where a.Name=@UserGroupName and b.Active=1
			If isnull(@PrintServerID,0)=0
				Set @PrintServerID=(Select Top 1 PrintServerID From [dbo].[PrintServers]
					Where Enabled=1 and Active=1 Order By PrintServerID)
		End
	Select @PrintServer=Name From [dbo].[PrintServers]
		Where PrintServerID=@PrintServerID
	Set @PrintServer=isnull(@PrintServer,'')
	Select @PrintTrayID=a.PrintTrayID 
		From [dbo].[PrinterMenuUsers] a
		Left Outer Join [dbo].[Locations] b On a.LocationID=b.LocationID
		Where UserID=@UserID and MenuID=@MenuID
			and (a.LocationID=0 or @ComputerLocation=b.Name)
	If IsNull(@PrintTrayID,0)=0
		Select @PrintTrayID=PrintTrayID
			From [dbo].[ComputerForms] 
			Where ComputerID=@ComputerID and PrintFormID=@PrintFormID
	If IsNull(@PrintTrayID,0)=0
		Begin
			Select @PrintTrayID=PrintTrayID
				From [dbo].[LocationForms] 
				Where LocationID=@LocationID and PrintFormID=@PrintFormID			
			If IsNull(@PrintTrayID,0)=0
				Begin
					Select @PrintTrayID=PrintTrayID
						From [dbo].[UserGroupForms] 
						Where UserGroupID=@UserGroupID and PrintFormID=@PrintFormID
					If IsNull(@PrintTrayID,0)=0
						Select @PrintTrayID=PrintTrayID
							From [dbo].[ComputerForms] 
							Where ComputerID=1 and PrintFormID=@PrintFormID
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

