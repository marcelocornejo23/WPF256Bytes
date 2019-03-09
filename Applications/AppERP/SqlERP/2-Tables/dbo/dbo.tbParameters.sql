Alter Table dbo.Parameters
	Add IvaTasaID tinyint not null default(5) 
Alter Table dbo.Parameters
	Add IvaTasa money not null default(21.00)
Alter Table dbo.Parameters
	Add AccDeuID char(7) default('')
Alter Table dbo.Parameters
	Add AccAcrID char(7) default('')
Alter Table dbo.Parameters
	Add AccCheID char(7) default('')
Alter Table dbo.Parameters
	Add AccVarID char(7) default('')
Alter Table dbo.Parameters
	Add ObsAdicionales1 varchar(500) not null default('')
Alter Table dbo.Parameters
	Add ObsAdicionales2 varchar(500) not null default('')
Alter Table dbo.Parameters
	Add ObsAdicionales3 varchar(500) not null default('')
Alter Table dbo.Parameters
	Add ObsAdicionales4 varchar(500) not null default('')
Alter Table dbo.Parameters
	Add ObsAdicionales5 varchar(500) not null default('')
Alter Table dbo.Parameters
	Add ObsAdicionales6 varchar(500) not null default('')
GO

Update dbo.Parameters 
	Set AccCheID='1325000',AccVarID='5490000'
	From dbo.Parameters
GO