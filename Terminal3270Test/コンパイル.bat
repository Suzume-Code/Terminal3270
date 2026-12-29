@ECHO OFF
SETLOCAL ENABLEDELAYEDEXPANSION

REM ******************
REM CODED ON SHIFT-JIS
REM ******************

SET OBJ=Terminal3270Test.exe

SET EXE="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
SET REF="C:\Windows\Microsoft.NET\Framework64\v4.0.30319"

SET TYP=/t:winexe
SET ICO=-win32icon:app.ico

SET DLL=/r:%REF%\WPF\PresentationCore.dll
SET DLL=%DLL% /r:%REF%\WPF\PresentationFramework.dll
SET DLL=%DLL% /r:%REF%\WPF\WindowsBase.dll
Set DLL=%DLL% /r:Terminal3270.dll

SET OUT=/out:%OBJ%

REM --- プロセスが動いていれば終了 ---
TASKLIST /FI "IMAGENAME eq %OBJ%" | FINDSTR /I %OBJ% >NUL
IF %ERRORLEVEL%==0 (
  TASKKILL /F /IM %OBJ%
)

REM --- 埋め込みリソース ---
SET RES=
FOR %%F IN (resources/*.png) DO (
    SET RES=!RES! /res:resources\%%F
    ECHO /res: %%F added...
)

REM --- オプション ---
SET OPT=/nologo /optimize+ /debug- /define:RELEASE 

REM --- ソース ---
SET SRC=/recurse:src\*.cs

REM --- コンパイル ---
%EXE% %OPT% %ICO% %TYP% %OUT% %DLL% %RES% %SRC%

IF ERRORLEVEL 1 (
  ECHO.
  ECHO *******************
  ECHO   コンパイルエラー
  ECHO *******************
  ECHO.
) ELSE (
  ECHO.
  ECHO ***************************
  ECHO コンパイルは正常終了しました。
  ECHO ***************************
  ECHO.
)