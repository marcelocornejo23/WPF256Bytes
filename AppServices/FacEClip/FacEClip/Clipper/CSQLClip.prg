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

PUBLIC BSQL,BCLI,ICCLI,BPRV,ICPRV,BCTC,IOCTC,IFCTC,ICCTC,IPCTC,IXCTC,IVCTC,BASI,INASI,BCAS,INCAS,ICCAS,IFCAS
PUBLIC BNOT,INNOT,BAUX,ASIM,BASC,IDASC,ICASC,IRASC
USE PATBOS.DTO
PATDATOM = rtrim(PATDATO)
SetData(PATDATOM)

WHILE !EOF()
	CODM=CODCLI
	COMM=DOCTIP
	FECM=DOCFEC
	SUCM=DOCPTO
	NROM=DOCNUM
	TMPM=TMPNUM
	IMPM=IMPTOT
	PIBM=IMPPIB
	COMC=CANTIP
	NROC=CANNUM
	FECC=CANFEC
	DESM=NOTDES
	RETV=RETVAL
	ASIM=0
	// CTC //
	IF RETV=0
		GRABOR(CODM,COMM,SUCM,NROM,FECM,IMPM,PIBM)
		IF DESM<>''
			GRANOT(CODM,COMM,SUCM,NROM,FECM,IMPM,PIBM,DESM)
		ENDIF
		IF NROC>0.AND.COMM='NC'
			GRAASC(CODM,COMM,SUCM,NROM,FECM,IMPM,COMC,NROC,FECC)
		ENDIF
		SELECT 2
		SEEK '9999'+COMM+STR(SUCM,4)+STR(NROM,8)
		IF FOUND()
			ASIM=ASI
			BLOQUEAREG(0)
			REPLACE COD WITH CODM,IMP WITH IMPM,PIB WITH PIBM
			REPLACE ASI WITH ASIM,PAG WITH IMPM,PGO WITH '1',PRN WITH 3
		ELSE
			insertareg(0)
			REPLACE COD WITH CODM,COM WITH COMM,SUC WITH SUCM,NRO WITH NROM,FEC WITH FECM,FVE WITH FECM,TMP WITH TMPM
			REPLACE ASI WITH ASIM,IMP WITH IMPM,PIB WITH PIBM,PAG WITH IMPM,PGO WITH '1',TIP WITH 'V',PRN WITH 2
		ENDIF
	ENDIF
	// SQL //
	SELECT 1
	RETV=1
	BLOQUEAREG(0)
	REPLACE RETVAL WITH RETV
	? CODM,COMM,SUCM,NROM,COMC,NROC,RETV
	SKIP
ENDDO

FUNCTION SetData(PathData)
BAUX=PathData+"AUXBOS.DBF"
BSQL=PathData+"SQLBOS.DBF"
BCLI=PathData+"CLIBOS.DBF"
ICCLI=PathData+"CCLIBOS.NTX"
BPRV=PathData+"PRVBOS.DBF"
ICPRV=PathData+"CPRVBOS.NTX"
BCTC=PathData+"CTCBOS.DBF"
IOCTC=PathData+"OCTCBOS.NTX"
IFCTC=PathData+"FCTCBOS.NTX"
ICCTC=PathData+"CCTCBOS.NTX"
IPCTC=PathData+"PCTCBOS.NTX"
IXCTC=PathData+"XCTCBOS.NTX"
IVCTC=PathData+"VCTCBOS.NTX"
BASI=PathData+"ASIBOS.DBF"
INASI=PathData+"NASIBOS.NTX"
BCAS=PathData+"CASBOS.DBF"
INCAS=PathData+"NCASBOS.NTX"
ICCAS=PathData+"CCASBOS.NTX"
IFCAS=PathData+"FCASBOS.NTX"
BNOT=PathData+"NOTBOS.DBF"
INNOT=PathData+"NNOTBOS.NTX"
BASC=PathData+"ASCBOS.DBF"
IDASC=PathData+"DASCBOS.NTX"
ICASC=PathData+"CASCBOS.NTX"
IRASC=PathData+"RASCBOS.NTX"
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

FUNCTION AbreDbf( cFichero,lModo,nTiempo )
  LOCAL lControl,cPantal,nVpos

  // Comprobaci¢n de par metros
  IF VALTYPE( cFichero ) != "C" .OR.;
     VALTYPE( lModo )    != "L" .OR.;
     VALTYPE( nTiempo )  != "N"
     RETURN ( .F. )
  ENDIF

  // Comprueba la extensi¢n del fichero
  IF RIGHT( cFichero,4 ) != ".DBF"
     cFichero += ".DBF"
  ENDIF

  // Comprueba la existencia del fichero
  IF !FILE( cFichero )
     RETURN ( .F. )
  ENDIF

  // Para diferenciar si es tiempo indefinido
  lControl := IIF( nTiempo = 0 , .T. , .F. )

  cPantal := SAVESCREEN( 12,20,14,61 )
  WHILE nTiempo > 0 .OR. lControl
     IF lModo
        USE (cFichero) EXCLUSIVE   // Se abre en exclusividad
     ELSE
        USE (cFichero) SHARED    // Se abre en no exclusividad
     END IF

     IF !NETERR()          // Si no hay ning£n tipo de error
        EXIT
     END IF

     INKEY(1)

     // Se activa pantalla de visualizaci¢n
     IF LASTKEY() = 13
        // Mostramos el nombre del fichero
        nVpos := RAT( "\",cFichero )
        IF nVpos = 0
           nVpos := RAT( ":",cFichero )
        END IF
        @ 12,20,14,61 BOX "ÚÄ¿³ÙÄÀ³ "
        @ 13,23 SAY "Intentado usar fichero  " +;
                    UPPER( SUBSTR( cFichero,nVpos+1 ) )
     END IF

     nTiempo--
  END

  RESTSCREEN(12,20,14,61,cPantal)

  IF !NETERR()
     RETURN ( .T. )
  ENDIF
RETURN (.F.)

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


FUNCTION GRAASC(CODM,COMM,SUCM,NROM,FECM,IMPM,COMC,NROC,FECC)
IF COMM='NC'
	CDEM=COMC
	NDEM=NROC
	FDEM=FECC
	CCRM=COMM
	NCRM=NROM
	FCRM=FECM
ELSE
	CDEM=COMM
	NDEM=NROM
	FDEM=FECM
	CCRM=COMC
	NCRM=NROC
	FCRM=FECC
ENDIF
SELECT 5
USE &BASC INDEX &IDASC,&ICASC,&IRASC SHARED
insertareg(0)
REPL COD WITH str(CODM,4),IMP WITH IMPM,RBO WITH 0
REPL CDE WITH CDEM,SDE WITH SUCM,NDE WITH NDEM,FDE WITH FDEM
REPL CCR WITH CCRM,SCR WITH SUCM,NCR WITH NCRM,FCR WITH FCRM
USE
RETURN

FUNCTION GRANOT(CODM,COMM,SUCM,NROM,FECM,IMPM,PIBM,DESM)
SELECT 5
USE &BNOT INDEX &INNOT SHARED
insertareg(0)
REPL COD WITH CODM,SUC WITH SUCM,NRO WITH NROM,IMP WITH IMPM-PIBM,DES WITH DESM
USE
RETURN

FUNCTION GRABOR(CODM,COMM,SUCM,NROM,FECM,IMPM,PIBM)
SELE 5
ABREDBF(BAUX,.F.,0)
   bloqueareg(0)
   repl proasi with proasi + 1
   commit
   PROASIM = PROASI
   NROASIM = PROASIM-1
USE
SUBM=3
NOTM=''
PRVM=''
DEUM=112100
ACRM=0
PIBC=0
CONM=STRZERO(CODM,4)+' '+COMM+' '+STRZERO(SUCM,4)+'-'+STRZERO(NROM,8)+' '+DTOC(FECM)
CLADEUM='d'
CLAACRM='c'
IF COMM='NC'
	CLADEUM='c'
	CLAACRM='d'
ENDIF
USE &BCLI INDEX &ICCLI SHARED
SEEK CODM
IF FOUND()
	PRVM=CODM
ENDIF
USE &BPRV INDEX &ICPRV SHARED
SEEK PRVM
IF FOUND()
	ACRM=VE1
	PIBC=PB1
ENDIF
USE &BASI INDEX &INASI SHARED
SEEK NROASIM
if !found()
   insertareg(0)
else
   bloqueareg(0)
endif
repl nro with nroasim,fec with FECM,sub with SUBM
repl con with CONM,not with NOTM
USE &BCAS INDEX &INCAS,&ICCAS,&IFCAS SHARED
SEEK NROASIM
if found()
   while nroasim=nro.and.!eof()
      bloqueareg(0)
      delete
      skip
   enddo
endif
insertareg(0)
REPL NRO WITH NROASIM,COD WITH DEUM,IMP WITH IMPM
REPL CLA WITH CLADEUM,FEC WITH FECM,SUB WITH SUBM
insertareg(0)
REPL NRO WITH NROASIM,COD WITH ACRM,IMP WITH IMPM-PIBM
REPL CLA WITH CLAACRM,FEC WITH FECM,SUB WITH SUBM
IF PIBM>0
	insertareg(0)
	REPL NRO WITH NROASIM,COD WITH PIBC,IMP WITH PIBM
	REPL CLA WITH CLAACRM,FEC WITH FECM,SUB WITH SUBM
ENDIF
SELE 5
USE
ASIM=NROASIM
RETURN 


