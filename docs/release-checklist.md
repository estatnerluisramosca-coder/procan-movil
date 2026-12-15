# Lista de cierre y publicación

Esta lista evita publicar como versión final un prototipo con aceptación incompleta. Estado revisado el 15/12/2026.

## Bloqueos para v1.0.0

- [ ] Investigar y corregir el cierre al arrancar en el HONOR X6b con un registro Android Runtime real.
- [ ] Ejecutar las pruebas AT-01 a AT-08 de [QA](qa/informe-qa-aceptacion.md) en un teléfono y registrar resultados.
- [ ] Verificar persistencia, cálculo y descuento en SQLite tras cerrar y reabrir.
- [ ] Revisar que la última compilación de Android Actions y las pruebas automatizadas pasen.
- [ ] Completar y revisar manual de usuario y guía técnica con capturas Android aceptadas.
- [ ] Confirmar equipo, aportes individuales, fechas y acuerdos.
- [ ] Decidir licencia del código y comprobar avisos de dependencias.
- [ ] Definir firma Release y custodia privada de claves (sin subirlas a GitHub).
- [x] Incorporar la presentación técnica en PPTX y su guion al repositorio.
- [ ] Añadir el enlace al video comercial de 3–5 minutos cuando esté listo.

## Cuando estén aprobados

1. Acordar el número de versión y el cambio log con el equipo.
2. Ejecutar el flujo de compilación y aceptación sobre el commit exacto a publicar.
3. Revisar README, CHANGELOG, seguridad, dependencias y archivos incluidos.
4. Crear un tag de Git y un Release de GitHub con notas y artefacto firmado conforme al acuerdo del equipo.
5. Probar el artefacto Release instalado en un teléfono de aceptación.
6. Enlazar el Release, el informe QA, la guía y el video desde el README.

**Estado:** no se crea `v1.0.0` mientras el fallo de arranque y las pruebas de aceptación permanezcan abiertos.
