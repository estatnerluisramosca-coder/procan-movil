# Gantt de referencia

Este cronograma es un **borrador estimado**, no el calendario aprobado del semestre. La fecha de inicio se toma como referencia de organización del repositorio; el equipo debe ajustar fechas, duraciones y responsables a su planificación oficial.

~~~mermaid
gantt
    title PROCAN Móvil — propuesta de cierre
    dateFormat YYYY-MM-DD
    axisFormat %d/%m
    section Preparación
    Documentación y estructura del repositorio :done, repo, 2026-12-14, 2d
    Configurar y ejecutar compilación CI :ci, after repo, 2d
    section Validación
    Pruebas de aceptación en Android :qa, after ci, 3d
    Corregir observaciones verificadas :fixes, after qa, 2d
    section Entrega
    Revisar documentación y alcance :docs, after fixes, 1d
    Decidir firma y publicar APK :release, after docs, 1d
~~~

Los días son estimaciones de trabajo y no fechas comprometidas. No se asignan personas hasta que el equipo confirme sus roles.
