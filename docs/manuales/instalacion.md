# Instalación y compilación

## Requisitos para compilar localmente

- Windows con Visual Studio 2026 y la carga de trabajo .NET MAUI para Android, o SDK de .NET 10 con workload maui-android.
- Android SDK con API 36 y Java Development Kit requerido por el workload.
- Acceso a NuGet en la primera compilación para restaurar sqlite-net-pcl y dependencias MAUI.

La compilación no requiere arrancar un emulador. Para probar en emulador se necesita además la aceleración de virtualización del equipo; también se puede instalar el APK Debug en un teléfono Android.

## Compilar en Windows

1. Abre PROCAN.Movil.sln en Visual Studio o ejecuta scripts/build-apk-debug.cmd.
2. Espera a que termine la restauración de dependencias y la compilación.
3. Busca el APK en artifacts/apk/.

## Compilar en GitHub Actions

1. En GitHub abre **Actions**.
2. Ejecuta **Build Android APK** mediante **Run workflow**; también corre al enviar cambios a main.
3. Cuando la ejecución termine en verde, abre el resumen de la ejecución y descarga el artefacto **PROCAN-Android-Debug-apk**. El artefacto se conserva hasta 90 días.
4. Extrae el ZIP del artefacto y copia el APK al teléfono.

El workflow compila en un runner Linux y no depende del Windows donde se edita el proyecto. La primera ejecución puede tardar mientras instala el workload y restaura paquetes.

## Instalar el APK Debug en Android

1. Copia el archivo APK al teléfono y ábrelo desde Archivos/Descargas.
2. Si Android lo solicita, habilita temporalmente la instalación desde la aplicación usada para abrir el archivo.
3. Confirma la instalación de PROCAN.

El APK Debug usa una firma de desarrollo. Para distribución pública hace falta una firma Release propia; nunca guardes la clave ni sus contraseñas en GitHub.
