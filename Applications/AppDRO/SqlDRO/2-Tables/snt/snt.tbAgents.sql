IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Agents' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[Agents]
GO

CREATE TABLE [snt].[Agents](
	[AgentID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[AdmDoc] [dbo].[Active],
	[TaxName] [varchar](50) NOT NULL,
	[ATypeID] [snt].[ATypeID] NOT NULL,
	[Gln] [snt].[Gln] NOT NULL,
	[CUIT] [acc].[CUIT] NOT NULL,
	[IvaID] [acc].[IvaID] NOT NULL,
	[AddressStreet] [gen].[AddressStreet] NOT NULL,
	[AddressNumber] [gen].[AddressNumber] NOT NULL,
	[AddressFloor] [gen].[AddressFloor] NOT NULL,
	[AddressNote] [gen].[AddressNote] NOT NULL,
	[CityID] [gen].[CityID] NOT NULL,
	[PostalCode] [gen].[PostalCode] NOT NULL,
	[Email] [gen].[Email] NOT NULL,
	[Phone] [gen].[Phone] NOT NULL,
	[Fax] [gen].[Fax] NOT NULL,
	[Contact] [gen].[Contact] NOT NULL,
	[Schedule] [gen].[Schedule] NOT NULL,
	[Note] [gen].[Note] NOT NULL,
	[ExcepVentas] [bit] NOT NULL Default(0),
	[ExcepCompras] [bit] NOT NULL Default(0),
	[ExcepDevVtas] [bit] NOT NULL Default(0),
	[SNTDateAlta] [date] NULL,
	[SNTDateModi] [date] NULL,
	[SNTDateBaja] [date] NULL,
	[VacationsDateIni] [date] NULL,
	[VacationsDateEnd] [date] NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_snt.Agents] PRIMARY KEY CLUSTERED 
([AgentID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY],
 CONSTRAINT [UQ_snt.Agents] UNIQUE NONCLUSTERED 
(	[rowguid] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [snt].[Agents] ADD CONSTRAINT [DF_Agents_rowguid]  
	DEFAULT (newid()) FOR [rowguid]
GO

--NO SE PERMITEN GLN REPETIDOS, SOLO EN BLANCO SI EL TIPO ES 99
Create Or Alter Function [snt].[ufnChkAgentsGLN]
	(@GLN char(13),@AgentID int)
Returns char(13)
AS
Begin
	Declare @RetVal char(13)
	Set @RetVal=(Select Top 1 GLN From [snt].[Agents]
		Where GLN=@GLN and AgentID<>@AgentID)
	Return isnull(@RetVal,'             ')
End
GO
Alter Table [snt].[Agents]
	With NoCheck Add Constraint [CK_snt.Agents_GLN]
	Check ((rtrim([GLN])='' AND [ATypeID]=99) Or [GLN]<>[snt].[ufnChkAgentsGLN]([GLN],[AgentID]))
GO
ALTER TABLE [snt].[Agents] CHECK CONSTRAINT [CK_snt.Agents_GLN]
GO

--NO SE PERMITEN CUIT REPETIDOS CON EL MISMO GLN, NI CUIT EN BLANCO
Create Or Alter Function [snt].[ufnChkAgentsCUIT]
	(@Cuit char(11),@GLN char(13),@AgentID int)
Returns char(11)
AS
Begin
	Declare @RetVal char(11)
	Set @RetVal=(Select Top 1 Cuit From [snt].[Agents]
		Where Cuit=@Cuit and GLN<>'' 
			and GLN=@GLN and AgentID<>@AgentID)
	Return isnull(@RetVal,'abcdefghijk')
End
GO
Alter Table [snt].[Agents]
	With NoCheck Add Constraint [CK_snt.Agents_CUIT]
	Check ([CUIT]<>[snt].[ufnChkAgentsCUIT]([CUIT],[GLN],[AgentID]))
GO
ALTER TABLE [snt].[Agents] CHECK CONSTRAINT [CK_snt.Agents_CUIT]
GO
