@echo off
setlocal
cd /d "%~dp0.."
echo Compilando PROCAN para Android...
dotnet publish "src\PROCAN.Movil\PROCAN.Movil.csproj" -c Debug -f net10.0-android36.0 -p:AndroidPackageFormat=apk -o "artifacts\apk"
if errorlevel 1 (
  echo.
  echo La compilacion no termino. Revisa .NET MAUI para Android y el SDK Android 36.
  pause
  exit /b 1
)
echo.
echo APK generado en artifacts\apk
pause
