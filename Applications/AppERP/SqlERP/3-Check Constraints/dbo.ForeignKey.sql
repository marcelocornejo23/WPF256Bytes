Drop table dbo.Hijos
Drop table dbo.Padres
GO

create table dbo.Padres
(
	PadreID int NOT NULL,
	CONSTRAINT [PK_dbo.Padres] PRIMARY KEY CLUSTERED ([PadreID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]	
)
go
create table dbo.Hijos
(
	PadreID int NOT NULL,
	HijoID int NOT NULL,
	CONSTRAINT [PK_dbo.Hijos] PRIMARY KEY CLUSTERED ([PadreID] ASC, [HijoID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
)
go

-- SI SE BORRA EL PADRE, SE BORRAN LOS HIJOS
-- SI USO TRIGGERS DELETE EN EL PADRE Y DESDE ALLI BORRO LOS HIJOS NO HARIA FALTA ESTA FOREIGN KEY
Alter Table [dbo].[Hijos] With Check
	Add Constraint [FK_dbo.Hijos_Padres] Foreign Key ([PadreID])
	References [dbo].[Padres] ([PadreID])
	On Delete Cascade
GO


-- SI SE BORRA EL PADRE FALLA SI TIENE HIJOS
Alter Table [dbo].[Hijos] With Check
	Add Constraint [FK_dbo.Hijos_Padres] Foreign Key ([PadreID])
	References [dbo].[Padres] ([PadreID])
GO
Alter Table [dbo].[Hijos] Check Constraint [FK_dbo.Hijos_Padres]
GO

insert into dbo.padres (padreid) values (1)
insert into dbo.hijos (padreid,hijoid) values (1,1)
select * from padres
select * from hijos
delete padres
GO