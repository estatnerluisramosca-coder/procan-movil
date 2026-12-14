# Componentes de la aplicación

~~~mermaid
flowchart TD
    A[App inicializa] --> B{Perfil local disponible}
    B -->|No| C[Onboarding]
    B -->|Sí| D[AppShell]
    C --> E[Guardar giro]
    E --> D
    D --> H[Inicio]
    D --> P[Productos]
    D --> V[Vender]
    D --> R[Historial]
    H --> DB[(SQLite local)]
    P --> DB
    V --> DB
    R --> DB
    DB --> M[Modelos y reglas de negocio]
~~~

La base se abre desde LocalDatabase y vive en el almacenamiento privado de la app.
