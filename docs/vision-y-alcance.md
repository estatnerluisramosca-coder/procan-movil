# Visión y alcance

## Visión

Facilitar el registro cotidiano de inventario y ventas en puestos de mercado de Cochabamba, con pantallas directas, lenguaje familiar y medidas de venta que correspondan al comercio.

## Problema

Un comerciante puede necesitar anotar productos, existencias y ventas sin llevar un registro digital complejo. Los productos agrícolas se venden por peso o medidas de mercado; ropa y electrodomésticos se registran por artículo y la medida se determina al vender.

## Usuarios objetivo

- Comerciantes de la cancha y ferias.
- Personas con poca experiencia usando aplicaciones móviles.
- En futuras versiones, otros pequeños comercios que el cuestionario permita clasificar.

## Objetivos del producto

- Registrar el tipo de comercio al iniciar y adaptar el flujo de venta.
- Permitir que cada comerciante cree su propio inventario; no se carga un catálogo predeterminado.
- Guardar perfil, productos y ventas en el dispositivo.
- Mostrar existencias y ventas de forma sencilla.

## Funcionalidades dentro del alcance actual

- Categorías Verduras, Frutas, Ropa, Electrodomésticos y Otro.
- Alta y edición de productos con validación de existencias.
- Registro de ventas con confirmación, cálculo de total y descuento de inventario.
- Historial de ventas y resumen inicial.
- Base SQLite privada del teléfono.

## Límites actuales

- Solo se contempla Android en la solución móvil.
- No existe servidor, cuenta de usuario, copia en la nube ni sincronización entre teléfonos.
- No se incluye facturación fiscal, pagos electrónicos ni gestión de proveedores.
- No se incluye una base de datos independiente ni SQL Server: SQLite vive en el teléfono.
- No hay APK Release firmado ni validación documentada en teléfonos físicos.

## Criterios de evolución

Una nueva función debe conservar el guardado local, documentar cambios de esquema y explicar si afecta a medidas, cálculos o existencias. Los cambios de alcance deben ser aprobados por el equipo.
