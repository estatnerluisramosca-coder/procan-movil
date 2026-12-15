# Arquitectura

## Vista general

La solución móvil es una aplicación .NET MAUI de un solo proyecto dirigida a Android. Las páginas usan controles MAUI y lógica de interfaz en C# code-behind. App lee el giro guardado en Preferences y decide si mostrar el cuestionario o la navegación principal. La base SQLite se inicializa de forma diferida cuando una página accede por primera vez a App.Database; el cuestionario inicial no crea la base.

## Componentes

| Componente | Responsabilidad |
| --- | --- |
| App.xaml / App.xaml.cs | Recursos de interfaz, apertura inicial del perfil y selección de pantalla raíz. |
| AppShell.xaml | Navegación principal entre Inicio, Productos, Vender e Historial. |
| Pages/OnboardingPage.cs | Cuestionario inicial y selección del giro. |
| Pages/HomePage.cs | Resumen del puesto y actividad reciente. |
| Pages/ProductsPage.cs | Alta, edición y consulta de productos. |
| Pages/SalePage.cs | Selección de producto, medida, precio, cantidad y confirmación de venta. |
| Pages/HistoryPage.cs | Consulta de las ventas guardadas. |
| Services/LocalDatabase.cs | Inicializa SQLite, valida operaciones y guarda perfil, productos y ventas. |
| Models/ | Modelos persistidos y reglas de medidas y descuento de existencias. |
| Android platform files | Entrada, ciclo de vida y manifiesto específicos de Android. |

## Flujo de datos

Las páginas llaman al servicio compartido App.Database. LocalDatabase usa SQLiteAsyncConnection sobre FileSystem.AppDataDirectory. La venta se registra dentro de una transacción que inserta el historial y actualiza el inventario.

## Decisiones técnicas documentadas

- **SQLite local:** no necesita conexión ni servidor para las operaciones cotidianas.
- **Dinero en centavos:** evita guardar importes con coma flotante.
- **Cantidades en milésimas:** permite fracciones agrícolas con precisión de tres decimales.
- **Perfil único por instalación:** merchant_profile_v2 usa el ID fijo 1.
- **Medida al vender para ropa y electrodomésticos:** el inventario contabiliza artículos físicos y la regla de medida convierte la cantidad vendida en artículos descontados.
- **Sin MVVM/DI por página:** la solución actual usa páginas con code-behind y una instancia de base de datos compartida; cualquier migración arquitectónica debe justificarse y probarse.

El diagrama de componentes está en diagramas/componentes.md.
