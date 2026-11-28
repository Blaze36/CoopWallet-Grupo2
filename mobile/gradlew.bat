@rem Gradle startup script for Windows
@if "%DEBUG%" == "" @echo off
@rem ##########################################################################
@rem
@rem  Gradle startup script for Windows
@rem
@rem ##########################################################################

@rem Set local scope for the variables with windows NT shell
if "%OS%"=="Windows_NT" setlocal

set DIRNAME=%~dp0
if "%DIRNAME%" == "" set DIRNAME=.
set APP_BASE_NAME=%~n0
set APP_HOME=%DIRNAME%

set DEFAULT_JVM_OPTS="-Xmx64m" "-Xms64m"

@rem Find java.exe
if defined JAVA_HOME goto findJavaFromJavaHome
set JAVA_EXE=java.exe
%JAVA_EXE% -version >NUL 2>&1
if "%ERRORLEVEL%" == "0" goto init

echo.
echo ERROR: JAVA_HOME is not set and no 'java' command could be found in your PATH.
goto fail

:findJavaFromJavaHome
if exist "%JAVA_HOME%\bin\java.exe" goto init
echo.
echo ERROR: JAVA_HOME points to an invalid Java installation: %JAVA_HOME%
goto fail

:init
@rem Get command-line arguments, handling Windows special characters
if not "%OS%" == "Windows_NT" goto execute
set _CLI_ARGS=
:argsLoop
if "%~1" == "" goto execute
set _CLI_ARG=%~1
set _CLI_ARGS=%_CLI_ARGS% "%_CLI_ARG%"
shift
goto argsLoop

:execute
set CLASSPATH=%APP_HOME%\gradle\wrapper\gradle-wrapper.jar
"%JAVA_HOME%\bin\java.exe" %DEFAULT_JVM_OPTS% -classpath "%CLASSPATH%" org.gradle.wrapper.GradleWrapperMain %_CLI_ARGS%

:end
if "%ERRORLEVEL%" == "0" goto mainEnd
:fail
rem Set variable GRADLE_EXIT_CONSOLE if you need the _script_ return code instead of the java process return code.
set EXIT_CODE=%ERRORLEVEL%
if "%EXIT_CODE%" == "0" set EXIT_CODE=1
exit /B %EXIT_CODE%

:mainEnd
if "%OS%"=="Windows_NT" endlocal

:omega
