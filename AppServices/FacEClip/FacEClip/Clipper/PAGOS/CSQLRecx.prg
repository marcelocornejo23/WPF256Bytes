SET SCOREBOARD OFF
SET DELETE ON
SET DATE BRITISH
SET STATUS OFF
SET ESCAPE ON
SET WRAP ON
SET EXACT OFF
SET SOFTSEEK ON
READEXIT(.T.)
CLOSE ALL

PUBLIC BNET,BCTC,ICCTC,BFAV,ICFAV,BVTA,ICVTA,BASI,INASI,BMST,ICMST,BNOT,INNOT,BCHR,INCHR
USE PATBOS.DTO
PATDATOM = rtrim(PATDATO)
SetData(PATDATOM)

WHILE !EOF()
	IF RETVAL=0
		CODM=CODCLI
		COMMD=DOCTIPD
		SUCMD=DOCPTOD
		NROMD=DOCNUMD
		COMMC=DOCTIPC
		SUCMC=DOCPTOC
		NROMC=DOCNUMC
		IMPM=IMPPAG
		RETV=RETVAL
		? codm,commd,sucmd,nromd,impm
		// CTC //
		SELECT 2
		SEEK STR(CODM,4)+COMMD+STR(SUCMD,4)+STR(NROMD,8)
		IF FOUND()
			BLOQUEAREG(0)
			REPLACE PAN WITH PAN+IMPM
			PGOM=''
			IF IMP=PAG+PAN
				PGOM='1'
			ENDIF
			REPLACE PGO WITH PGOM
			?? pag,pan,pgo
		ENDIF
		IF COMMC<>'RE'
			? codm,commc,sucmc,nromc,impm
			SEEK STR(CODM,4)+COMMC+STR(SUCMC,4)+STR(NROMC,8)
			IF FOUND()
				BLOQUEAREG(0)
				REPLACE PAN WITH PAN+IMPM
				PGOM=''
				IF IMP=PAG+PAN
					PGOM='1'
				ENDIF
				REPLACE PGO WITH PGOM
				?? pag,pan,pgo
			ENDIF
		ENDIF
		SELECT 1
		RETV=1
		BLOQUEAREG(0)
		REPLACE RETVAL WITH RETV
	ENDIF
	SKIP
ENDDO

FUNCTION SetData(PathData)
BSQL=PathData+"SQLREBOS.DBF"
BCTC=PathData+"CTCBOS.DBF"
IOCTC=PathData+"OCTCBOS.NTX"
IFCTC=PathData+"FCTCBOS.NTX"
ICCTC=PathData+"CCTCBOS.NTX"
IPCTC=PathData+"PCTCBOS.NTX"
IXCTC=PathData+"XCTCBOS.NTX"
IVCTC=PathData+"VCTCBOS.NTX"
SELECT 2
USE &BCTC INDEX &IOCTC,&IFCTC,&ICCTC,&IPCTC,&IXCTC,&IVCTC SHARED
SELECT 1
USE &BSQL
DELETE FOR RETVAL=1
GO TOP
RETURN NIL


FUNCTION BloqueaReg( nTiempo )
  LOCAL lControl,cPantal
  // Comprobaci¢n de si se ha pasado o no par metro
  IF nTiempo = NIL
     nTiempo := 0
  END IF
  // Comprobaci¢n del tipo de par metro
  IF VALTYPE( nTiempo ) != "N"
     RETURN ( .F. )
  END IF
  // Se comprueba si existe fichero .DBF activo
  IF EMPTY( ALIAS( ) )
     RETURN ( .F. )
  END IF
  // Si el bloqueo tiene ‚xito
  IF RLOCK( )
     RETURN ( .T. )
  END IF
  // Para diferenciar si es tiempo indefinido
  lControl := IIF( nTiempo = 0 , .T. , .F. )
  cPantal := SAVESCREEN( 12,15,14,58 )
  WHILE nTiempo > 0 .OR. lControl
     INKEY( 1 )
     // Se activa pantalla de visualizaci¢n
     IF LASTKEY() = 13
        // Mostramos el nombre del fichero
        @ 12,15,14,58 BOX "ÚÄ¿³ÙÄÀ³ "
        @ 13,17 SAY "Intentado Bloquear Registro de " +;
                    UPPER( ALIAS( ) )
     END IF
     nTiempo--
     // Si el bloqueo tiene ‚xito
     IF RLOCK( )
        RESTSCREEN( 12,15,14,58,cPantal )
        RETURN ( .T. )
     END IF
  END
  RESTSCREEN( 12,15,14,58,cPantal )
RETURN ( .F. ) 


FUNCTION AVISO(MENS,TONO,LINM,COLM)
&& mensaje
&& tono = 0 => sin alarma ,  tono = 1 => con alarma
&& linea de comienzo
&& columna de comienzo
LOCAL PANTAVISO      && porcion de pantalla a restaurar despues del mensaje
PANTAVISO = SAVESCREEN(LINM,COLM,LINM+2,LEN(MENS)+1+COLM)
SET COLOR TO I
@ LINM,COLM TO LINM+2,LEN(MENS)+1+COLM
SET COLOR TO W+/R+
@ LINM+1,COLM+1 SAY MENS
IF TONO = 1
   TONE(300, 1)
   TONE(499, 5)
ENDIF
CLEAR TYPEAHEAD
INKEY(0)
RESTSCREEN(LINM,COLM,LINM+2,LEN(MENS)+1+COLM,PANTAVISO)
SET COLOR TO
RETURN
