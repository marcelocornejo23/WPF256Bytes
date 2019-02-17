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