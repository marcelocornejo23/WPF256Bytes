CREATE TYPE [gen].[DiscP] FROM [decimal](19, 7) NOT NULL
CREATE TYPE [gen].[Disc0] FROM [smallmoney] NOT NULL
CREATE TYPE [gen].[Disc1] FROM [decimal](19, 7) NOT NULL
CREATE TYPE [gen].[Disc2] FROM [decimal](9, 2) NOT NULL
CREATE TYPE [gen].[Hour] FROM [char](5) NOT NULL
CREATE TYPE [gen].[WorkID] FROM [int] NOT NULL
CREATE TYPE [gen].[ColdType] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[PrepType] FROM [tinyint] NOT NULL
CREATE TYPE [gen].[FileName] FROM [varchar](50) NOT NULL
EXEC sys.sp_bindefault @defname=N'[dbo].[dflChar]', @objname=N'[gen].[FileName]' , @futureonly='futureonly'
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

SELECT dbo.CleanToText('in12/1 22fo@claytabase.co.uk')
