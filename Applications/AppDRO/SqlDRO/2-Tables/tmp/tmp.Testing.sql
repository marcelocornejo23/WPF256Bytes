IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Testing' AND TABLE_SCHEMA = 'tmp')
    DROP TABLE  [tmp].[Testing]
GO

CREATE TABLE [tmp].[Testing](
	[Units] [int] NOT NULL,
	[BasePCost] [money] NOT NULL,
	[PUtil] [numeric](38,32) NOT NULL,
	[BasePrice] [money] NOT NULL,
	[Disc1] [numeric](38,32) NOT NULL,
	[Disc2] [numeric](5,2) NOT NULL,
	[DecPrice] [tinyint] NOT NULL,
	[UnitPrice] As Round((BasePrice-BasePrice*Disc1/100-
		((BasePrice-BasePrice*Disc1/100)*Disc2/100)),DecPrice),
	[UnidPrice] As Round((Round((BasePrice-BasePrice*Disc1/100-
		((BasePrice-BasePrice*Disc1/100)*Disc2/100)),DecPrice)/
		Units),DecPrice),
) ON [PRIMARY]
GO

Insert Into [tmp].[Testing]
	(Units,BasePCost,PUtil,BasePrice,Disc1,Disc2,DecPrice) Values (30,260.45,0,512.80,96.02379095163806552262090484,0,2)
Insert Into [tmp].[Testing]
	(Units,BasePCost,PUtil,BasePrice,Disc1,Disc2,DecPrice) Values (30,260.45,0,512.80,50.766380655226209048361934477,0,2)
Insert Into [tmp].[Testing]
	(Units,BasePCost,PUtil,BasePrice,Disc1,Disc2,DecPrice) Values (30,260.45,0,512.80,99.96099843993759750390015601,0,2)
Insert Into [tmp].[Testing]
	(Units,BasePCost,PUtil,BasePrice,Disc1,Disc2,DecPrice) Values (30,260.45,0,512.80,4.42667706708268330733229329,0,2)
GO

Select * From [tmp].[Testing]
GO
