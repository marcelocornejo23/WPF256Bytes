CREATE TYPE [alf].[AlfaBetaID] FROM [int] NOT NULL
CREATE TYPE [alf].[LaboratoryID] FROM [int] NOT NULL
CREATE TYPE [alf].[DrugID] FROM [int] NOT NULL
CREATE TYPE [alf].[PDrugID] FROM [int] NOT NULL			-- ProductDrugs (DrugID,Power,MUnitID,DosageID,AMethID)
CREATE TYPE [alf].[MDrugID] FROM [int] NOT NULL			-- MDrugs, MultiDrogas
CREATE TYPE [alf].[AMethID] FROM [tinyint] NOT NULL		-- AdninistrationMethods, Vias de Administracion, (AdministrationWays, AwayID)
CREATE TYPE [alf].[CTypeID] FROM [tinyint] NOT NULL		-- ControlTypes, Tipos de Control
CREATE TYPE [alf].[DosageID] FROM [tinyint] NOT NULL	-- DosageForms, Formas Farmaceuticas, (PharmaceuticalShapes, PShapeID)
CREATE TYPE [alf].[MUnitID] FROM [tinyint] NOT NULL		-- MeasureUnits, Unidades de Medidas, (PowerUnits, PUnitID)
CREATE TYPE [alf].[STypeID] FROM [tinyint] NOT NULL		-- SaleTypes, Tipos de Venta
CREATE TYPE [alf].[TClassID] FROM [int] NOT NULL	    -- TherapeuticClass, Accion Farmacologica,(PharmacologicalAct, PActID)
CREATE TYPE [alf].[UTypeID] FROM [int] NOT NULL		    -- UnitTypes, Tipos de Unidades
CREATE TYPE [alf].[ZTypeID] FROM [tinyint] NOT NULL		-- SizeTypes, Tipos de Tamaños
CREATE TYPE [alf].[Power] FROM [char](16) NOT NULL		-- Potencia
GO