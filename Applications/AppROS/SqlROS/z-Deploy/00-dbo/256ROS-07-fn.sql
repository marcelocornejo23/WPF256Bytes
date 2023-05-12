Create or Alter Function [dbo].[ufnMenuUsers]
	(
		@UserID int
	)
Returns Table
As
Return
(	
	Select UserID,MenuID,IsOpen,OrdNum
		From [dbo].[MenuUsers]
		Where UserID=@UserID
)
GO

Create or Alter Function [dbo].[ufnKeyBindings]
	(
		@UserID int
	)
Returns Table
As
Return
(	
	Select a.UserID,a.KeyGesture,[WriteText]
		From [dbo].[KeyBindings] a
		Where a.UserID=@UserID
	Union
	Select b.UserID,b.KeyGesture,b.[WriteText]
		From [dbo].[KeyBindings] b
		Left Outer Join [dbo].[KeyBindings] c On c.UserID=@UserID and b.KeyGesture=c.KeyGesture
		Where b.UserID in (Select UserID From [dbo].[Users] Where UserGroupID=(Select UserGroupID From [dbo].[Users] Where UserID=@UserID) and UserID<>@UserID)
			and c.KeyGesture is null
)
GO

Create or Alter Function [dbo].[CleanToText](@Data VarChar(500))
Returns VarChar(500)AS 
Begin
	Declare @Letter Int      
	Set @Letter =PATINDEX('%[^0-Z]%',@Data)      
	Begin      
		While @Letter>0      
			Begin      
				Set @Data =STUFF(@Data,@Letter,1,'')      
				Set @Letter =PATINDEX('%[^0-Z]%',@Data)      
			End      
	End      
	Return @Data
End
GO

Create or Alter Function [dbo].[ufnGetSDayName]
	(@Date date)
Returns char(3)
As
Begin
	Declare @RetVal char(3)
	Select @RetVal=case datepart(dw,@Date)
	  when  isnull(nullif((7- @@datefirst + 1) % 7,0),7) then 'DOM'
	  when  isnull(nullif((7- @@datefirst + 2) % 7,0),7) then 'LUN'
	  when  isnull(nullif((7- @@datefirst + 3) % 7,0),7) then 'MAR'
	  when  isnull(nullif((7- @@datefirst + 4) % 7,0),7) then 'MIE'
	  when  isnull(nullif((7- @@datefirst + 5) % 7,0),7) then 'JUE'
	  when  isnull(nullif((7- @@datefirst + 6) % 7,0),7) then 'VIE'
	  when  isnull(nullif((7- @@datefirst + 7) % 7,0),7) then 'SAB'
	  end	
	Return @RetVal
End
GO

Create or Alter Function [dbo].[ufnGetWeekDay]
	(@Date date)
Returns Tinyint
As
Begin
	If @Date is null Set @Date=GETDATE()
	Declare @RetVal tinyint
	-- el primer dia de la semana es domingo 
	Select @RetVal=case datepart(dw,@Date)
	  when  isnull(nullif((7- @@datefirst + 1) % 7,0),7) then 1
	  when  isnull(nullif((7- @@datefirst + 2) % 7,0),7) then 2
	  when  isnull(nullif((7- @@datefirst + 3) % 7,0),7) then 3
	  when  isnull(nullif((7- @@datefirst + 4) % 7,0),7) then 4
	  when  isnull(nullif((7- @@datefirst + 5) % 7,0),7) then 5
	  when  isnull(nullif((7- @@datefirst + 6) % 7,0),7) then 6
	  when  isnull(nullif((7- @@datefirst + 7) % 7,0),7) then 7
	  end		
	Return @RetVal
End
GO

Create or Alter Function [dbo].[ufnGetWeekMonth]
	(@Date date)
Returns int
As
Begin
	Declare @RetVal int
	Select @RetVal=(select datepart(week,@Date) 
		- datepart(week, dateadd(dd,-day(@Date)+1,@Date))+1)
	Return @RetVal
End
GO

