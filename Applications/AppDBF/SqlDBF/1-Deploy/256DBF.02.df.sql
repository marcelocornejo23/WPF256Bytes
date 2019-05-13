Create Schema tmp
GO

Create Default [dbo].[dflUser] as upper(substring(suser_sname(),charindex('\',suser_sname())+1,
	len(suser_sname())-charindex('\',suser_sname())))
GO	
Create Default [dbo].[dflDate] as getdate()	
GO
Create Default [dbo].[dflInt] as 0
GO
Create Default [dbo].[dflBit] as 0
GO
Create Default [dbo].[dflChar] as ''
GO
Create Default [dbo].[dflOne] as 1
GO

CREATE TYPE [dbo].[DocPrinter] FROM [varchar](200) NOT NULL
CREATE TYPE [dbo].[Active] FROM [bit] NULL 
CREATE TYPE [dbo].[FileTypeID] FROM [int] NOT NULL
CREATE TYPE [dbo].[FileID] FROM [int] NOT NULL
GO

CREATE TYPE [dbo].[UserName] FROM [varchar](20) NOT NULL
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[UserName]' , @futureonly='futureonly'
GO
Create Type [dbo].[CreUser] From [varchar](20) Not Null
EXEC sys.sp_bindefault @defname=N'[dbo].[dflUser]', @objname=N'[dbo].[CreUser]' , @futureonly='futureonly'
GO
Create Type [dbo].[CreDate] From [datetime] Not Null
EXEC sys.sp_bindefault @defname=N'[dbo].[dflDate]', @objname=N'[dbo].[CreDate]' , @futureonly='futureonly'
GO
Create Type [dbo].[UpdUser] From [varchar](20) Not Null
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[dbo].[UpdUser]' , @futureonly='futureonly'
GO
Create Type [dbo].[UpdDate] From [datetime] Null
GO

Create Function dbo.ufnSplitList
(
    @List varchar(max)
)
Returns @RtnValue Table
(
    Id INT IDENTITY(1,1),
    Value VARCHAR(max)
)
As
Begin
	Declare @SplitOn varchar(5) = ','
	Set @List = (REPLACE(@List, '''', ''))
	While (CHARINDEX(@SplitOn,@List)>0)
	Begin
		Insert Into @RtnValue (value)
		Select Value = LTRIM(RTRIM(SUBSTRING(@List, 1, CHARINDEX(@SplitOn, @List)-1)))  
		Set @List = SUBSTRING(@List, CHARINDEX(@SplitOn,@List) + LEN(@SplitOn), LEN(@List))
	End
	Insert Into @RtnValue (Value)
	Select Value = LTRIM(RTRIM(@List))
	Return
End
GO