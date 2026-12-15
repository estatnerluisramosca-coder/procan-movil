# Presentación y defensa técnica

Guion de diapositivas para que el equipo prepare la presentación y practique la defensa. Los datos faltantes deben completarse con información del equipo; las afirmaciones de calidad deben respetar el informe QA.

La presentación editable de 10 diapositivas está en [PROCAN-defensa.pptx](PROCAN-defensa.pptx). El deck muestra el estado revisado el 15/12/2026. Identifica las capturas como visor Windows, presenta el cierre de Android como bloqueo abierto y no inventa costos, integrantes ni resultados de aceptación.

## Estructura sugerida de diapositivas

1. **PROCAN — control claro para el puesto**: nombre del proyecto, integrantes confirmados y curso.
2. **Problema y usuarios**: comerciantes de mercados y ferias que necesitan registrar productos y ventas desde el celular; describir el problema con una entrevista u observación real del equipo.
3. **Propuesta de valor**: inventario vacío que cada puesto personaliza, lenguaje directo, cantidades adaptadas a verduras/frutas, ropa, electrodomésticos u otro comercio.
4. **Demostración disponible**: cuestionario, productos, venta e historial. Mostrar la app Android solo cuando el arranque y los flujos estén comprobados; identificar el visor Windows como prototipo de escritorio.
5. **Arquitectura**: .NET MAUI en C#, páginas, modelos, reglas y `LocalDatabase`; navegación en `AppShell`; visor WinForms separado.
6. **Datos**: SQLite local, perfil/productos/ventas, importes en centavos, cantidades en milésimas, transacción de venta y límites de sincronización/copia.
7. **Decisión de negocio en el código**: ropa por unidad/par/cuarta/media docena/docena convierte unidades vendidas en existencias descontadas; explicar la prueba unitaria y mostrar el resultado real de CI.
8. **Calidad, estado y riesgos**: pruebas automatizadas y builds que hayan pasado; el cierre en HONOR X6b sigue abierto hasta identificar causa y ejecutar aceptación en dispositivo.
9. **Viabilidad y costos**: llenar con cotizaciones reales del equipo. El diseño actual evita costo de servidor para operar localmente; considerar desarrollo, soporte, copias de seguridad, dispositivos, distribución y mantenimiento. No presentar cifras estimadas como gastos reales.
10. **Plan y cierre**: tareas pendientes, responsables y fechas confirmadas; enseñar Issues/PR reales y explicar qué falta para publicar `v1.0.0`.

## Preguntas para practicar

- ¿Por qué SQLite local y qué pasa al desinstalar?
- ¿Cómo se relacionan `Product`, `Sale` y `LocalDatabase`?
- ¿Dónde se calcula el descuento de una Cuarta y cómo se verifica?
- ¿Qué validaciones impiden una cantidad inválida o una venta sin stock suficiente?
- ¿Qué demuestra exactamente una compilación de Actions y qué no demuestra?
- ¿Qué limitación debe resolverse antes de decir que PROCAN está listo para los comerciantes?
- ¿Qué persona hizo cada aporte y cómo lo demuestra con enlaces?

## Pendientes antes de presentar

- Añadir nombres, roles y evidencia real de Issues/PRs/commits.
- Sustituir cualquier captura de escritorio por capturas de Android solo cuando exista una compilación que abra correctamente y muestre los flujos aceptados.
- Incluir resultados reales de Actions y del informe QA actualizado.
- Añadir cotizaciones, costos y referencias acordadas por el equipo.
- Adjuntar la presentación final (PPTX/PDF) y el enlace al video comercial de 3–5 minutos cuando estén listos.
