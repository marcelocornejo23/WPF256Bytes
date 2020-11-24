IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarriersDest]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriersDest]
go

--VERVERSIONESANTERIORES