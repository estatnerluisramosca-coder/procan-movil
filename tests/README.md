# Pruebas

Las pruebas unitarias de `BusinessRules` están en `PROCAN.Movil.Tests/` y se ejecutan en GitHub Actions. Cubren reglas aisladas de conversión de unidades, giros y cantidades fraccionarias; no prueban controles visuales, SQLite, instalación ni ejecución en teléfonos.

Ejecutar localmente desde la raíz:

```powershell
dotnet test tests/PROCAN.Movil.Tests/PROCAN.Movil.Tests.csproj --configuration Release
```

El plan y los resultados de aceptación en Android están en [el informe QA](../docs/qa/informe-qa-aceptacion.md). No se debe afirmar aceptación funcional hasta ejecutar esos casos en un teléfono.

## Casos de aceptación para una prueba en Android

- Instalar y abrir la app; elegir cada tipo de comercio disponible.
- Cerrar y reabrir la app; comprobar que el giro seleccionado continúa guardado.
- Crear productos propios; comprobar que no aparece un catálogo prefijado.
- Vender una cantidad fraccionaria de verdura/fruta y comprobar el total y existencias.
- Vender ropa por Unidad, Par, Cuarta, Media docena y Docena; verificar que una unidad descuente 1, un par 2, una cuarta 3, media docena 6 y una docena 12 artículos.
- Intentar vender más de las existencias y confirmar que no se guarda la venta.
- Confirmar una venta; cerrar/reabrir y comprobar historial y existencias.
- Repetir la validación para electrodomésticos y Otro.
- Anotar dispositivo, versión Android, resultado y evidencia sin datos personales.

Registrar los resultados en un Issue, el informe QA o `docs/planificacion/seguimiento.md`.
