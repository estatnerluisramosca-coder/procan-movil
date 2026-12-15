# Componentes de la aplicación

~~~mermaid
flowchart TD
    A[App lee el giro en Preferences] --> B{¿Tipo de comercio guardado?}
    B -->|No| C[Onboarding]
    B -->|Sí| D[AppShell]
    C --> E[Guardar giro en Preferences]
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

App.Database crea LocalDatabase y abre SQLite de forma diferida cuando una pantalla consulta o guarda datos. La selección inicial del giro se guarda en Preferences; el cuestionario no abre la base de datos.
