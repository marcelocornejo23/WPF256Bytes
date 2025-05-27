IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'LabClips' AND TABLE_SCHEMA = 'stt')
    DROP TABLE  [stt].[LabClips]
GO

CREATE TABLE [stt].[LabClips](
	[LaboratoryID] [int] NOT NULL,
	[Name] [varchar](40) NOT NULL,
 CONSTRAINT [PK_stt.LabClips] PRIMARY KEY CLUSTERED 
([LaboratoryID] ASC, [Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [stt].[LabClips]
	(LaboratoryID,Name)
	Select LaboratoryID,LaboratoryName
		From [sal].[InvDesProds]
		Group By LaboratoryID,LaboratoryName
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DrugClips' AND TABLE_SCHEMA = 'stt')
    DROP TABLE  [stt].[DrugClips]
GO

CREATE TABLE [stt].[DrugClips](
	[DrugID] [int] NOT NULL,
	[Name] [varchar](40) NOT NULL,
 CONSTRAINT [PK_stt.DrugClips] PRIMARY KEY CLUSTERED 
([DrugID] ASC, [Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Insert Into [stt].[DrugClips]
	(DrugID,Name)
	Select DrugID,DrugName
		From [sal].[InvDesProds]
		Where DrugName<>''
		Group By DrugID,DrugName
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ProdClips' AND TABLE_SCHEMA = 'stt')
    DROP TABLE  [stt].[ProdClips]
GO

CREATE TABLE [stt].[ProdClips](
	[ProductID] [pro].[ProductID] NOT NULL,
	[Name] [varchar](80) NOT NULL,
	[LaboratoryID] [alf].[LaboratoryID] NOT NULL,
	[DrugID] [alf].[DrugID] NOT NULL,
	[PTypeID] [alf].[DrugID] NOT NULL
 CONSTRAINT [PK_stt.ProdClips] PRIMARY KEY CLUSTERED 
([ProductID] ASC, [Name] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


IF EXISTS(SELECT 1 from sys.views where name='vInvDesProdsDet' and type='v')
	DROP VIEW [sal].[vInvDesProdsDet]
GO

--Create Or Alter View [sal].[vInvDesProdsDet]
--As
--	Select z.*,
--		Price=z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice)-
--			round((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice))*z.Disc2/100,z.DecPrice),
--		TPrice=(z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice)-
--			round((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice))*z.Disc2/100,z.DecPrice))*(z.Quantity/z.Units)*(case when y.Doc='NC' then -1 else 1 end),
--		TAverageCost=z.AverageCost*(z.Quantity/z.Units),
--		TRent=((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice)-
--			round((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice))*z.Disc2/100,z.DecPrice))-z.AverageCost)*(z.Quantity/z.Units)*(case when y.Doc='NC' then -1 else 1 end),
--		TUnits=(z.Quantity/z.Units)*(case when y.Doc='NC' then -1 else 1 end)
--		From [sal].[InvDesProds] z
--		Left Outer Join [sal].[Invoices] y On z.DocID=y.DocID
--GO

Create Or Alter View [sal].[vInvDesProdsDet]
As
	Select z.*,
		Price=z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice)-
			round((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice))*z.Disc2/100,z.DecPrice),
		TPrice=(z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice)-
			round((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice))*z.Disc2/100,z.DecPrice))*(z.Quantity)*(case when y.Doc='NC' then -1 else 1 end),
		TAverageCost=z.AverageCost*(z.Quantity),
		TRent=((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice)-
			round((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice))*z.Disc2/100,z.DecPrice))-z.AverageCost)*(z.Quantity)*(case when y.Doc='NC' then -1 else 1 end),
		TUnits=(z.Quantity)*(case when y.Doc='NC' then -1 else 1 end)
		From [sal].[InvDesProds] z
		Left Outer Join [sal].[Invoices] y On z.DocID=y.DocID
GO

--Create Or Alter View [sal].[vInvDesProdsSum]
--As
--	Select z.DocID,
--		TPrice=SUM((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice)-
--			round((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice))*z.Disc2/100,z.DecPrice))*(z.Quantity/z.Units)*(case when y.Doc='NC' then -1 else 1 end)),
--		TAverageCost=SUM(z.AverageCost*(z.Quantity/z.Units)*(case when y.Doc='NC' then -1 else 1 end)),
--		TRent=SUM(((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice)-
--			round((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice))*z.Disc2/100,z.DecPrice))-z.AverageCost)*(z.Quantity/z.Units)*(case when y.Doc='NC' then -1 else 1 end))
--		From [sal].[InvDesProds] z
--		Left Outer Join [sal].[Invoices] y On z.DocID=y.DocID
--		Group By z.DocID
--GO

Create Or Alter View [sal].[vInvDesProdsSum]
As
	Select z.DocID,
		TPrice=SUM((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice)-
			round((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice))*z.Disc2/100,z.DecPrice))*(z.Quantity)*(case when y.Doc='NC' then -1 else 1 end)),
		TAverageCost=SUM(z.AverageCost*(z.Quantity)*(case when y.Doc='NC' then -1 else 1 end)),
		TRent=SUM(((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice)-
			round((z.UnitPrice-round(z.UnitPrice*z.Disc1/100,z.DecPrice))*z.Disc2/100,z.DecPrice))-z.AverageCost)*(z.Quantity)*(case when y.Doc='NC' then -1 else 1 end))
		From [sal].[InvDesProds] z
		Left Outer Join [sal].[Invoices] y On z.DocID=y.DocID
		Group By z.DocID
GO

IF EXISTS(SELECT 1 from sys.views where name='vProdClips' and type='v')
	DROP VIEW [sal].[vProdClips]
GO

Create Or Alter View [sal].[vProdClips]
As
	Select a.ProductID,a.Name,a.LaboratoryID,a.DrugID,a.PTypeID,
		LaboratoryName=isnull(b.name,''),
		DrugName=isnull(c.name,''),
		PTypeName=isnull(d.name,'')
		From [stt].[ProdClips] a
		Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
		Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
		Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
	--Union
	--Select a.ProductID,Name=rtrim(a.Name)+' '+rtrim(a.Detail),a.LaboratoryID,a.DrugID,a.PTypeID,
	--	LaboratoryName=isnull(b.name,''),
	--	DrugName=isnull(c.name,''),
	--	PTypeName=isnull(d.name,'')
	--	From [pro].[Products] a
	--	Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
	--	Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
	--	Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
GO
Create Or Alter View [sal].[vProdClips]
As
	Select a.ProductID,a.Name,a.LaboratoryID,a.DrugID,a.PTypeID,
		LaboratoryName=isnull(b.name,''),
		DrugName=isnull(c.name,''),
		PTypeName=isnull(d.name,'')
		From [stt].[ProdClips] a
		Left Outer Join [stt].[LabClips] b On a.LaboratoryID=b.LaboratoryID
		Left Outer Join [stt].[DrugClips] c On a.DrugID=c.DrugID
		Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
GO



Delete From [stt].[ProdClips]
Insert Into [stt].[ProdClips]
	(ProductID,Name,LaboratoryID,DrugID,PTypeID)
	Select a.ProductID,a.ProdDesc,
		LaboratoryID=isnull(b.LaboratoryID,0),
		DrugID=isnull(b.DrugID,0),
		PTypeID=isnull(b.PTypeID,0)
	From sal.InvDesProds a
	Left Outer Join pro.Products b On a.ProductID=b.ProductID
	Left Outer Join (Select productid,proddesc,units,row_number()
		over (partition by productid Order by productid,units,proddesc) as rn
		From sal.InvDesProds group by productid,units,proddesc) as w 
		On a.productid=w.ProductID and a.ProdDesc=w.ProdDesc
	Left Outer Join stt.ProdClips z On a.ProductID=z.ProductID
		and a.ProdDesc=z.Name
	Where w.rn=1 and z.ProductID is null 
	--and b.ProductID is null
	Group By a.ProductID,a.ProdDesc,
		b.ProductID,b.LaboratoryID,b.DrugID,b.PTypeID
Update [stt].[ProdClips]
	Set LaboratoryID=z.LaboratoryID,DrugID=z.DrugID
	From [stt].[ProdClips] y,
	(Select productid,laboratoryid,drugid
		From sal.InvDesProds
		Group By productid,laboratoryid,drugid) z
	Where y.ProductID=z.ProductID
GO

Create Or Alter Procedure [stt].[uspGetProdClips]
(
	@LaboratoryID int,@SearchText varchar(100),
	@UserLog varchar(20)
)
As
--exec [stt].[uspGetProdClips] 0,'81906','mc'
--exec [stt].[uspGetProdClips] 0,'L','mc'
--exec [stt].[uspGetProdClips] 88,'','mc'
Begin
	Begin Try
		If IsNumeric(@SearchText)=0
			Select a.ProductID,a.Name,Detail='',
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,'')
				From [stt].[ProdClips] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Where (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and (@LaboratoryID=0 or a.LaboratoryID=@LaboratoryID)
					and a.ProductID in (Select b.ProductID From [sal].[Invoices] a 
						Left Outer Join [sal].[InvDesProds] b On a.DocID=b.DocID
						Where a.DocDate>'20220101')
		Else
			Select a.ProductID,a.Name,Detail='',
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,'')
				From [stt].[ProdClips] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Where Convert(int,@SearchText)=a.ProductID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [stt].[uspGetDrugClips]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--exec [stt].[uspGetDrugClips] '8',1,'marcelo'
--exec [stt].[uspGetDrugClips] 'CI',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select DrugID,Name,Active=1
				From [stt].[DrugClips]
				Where (@SearchText='' 
					OR Substring(Name,1,len(@SearchText))=@SearchText)
		Else
			Select DrugID,Name,Active=1
				From [stt].[DrugClips]
				Where Convert(int,@SearchText)=DrugID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [stt].[uspGetLabClips]
(
	@SearchText varchar(100),@SearchByID bit,
	@UserLog varchar(20)
)
As
--exec [stt].[uspGetLabClips] '8',1,'marcelo'
--exec [stt].[uspGetLabClips] 'C',0,'marcelo'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select LaboratoryID,Name,Active=1
				From [stt].[LabClips]
				Where Substring(Name,1,len(@SearchText))=@SearchText
		Else
			Select LaboratoryID,Name,Active=1
				From [stt].[LabClips]
				Where LaboratoryID=Convert(int,@SearchText)
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
