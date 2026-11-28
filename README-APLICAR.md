# Parfums Manager — primera etapa del inventario

Esta entrega agrega el modelo de dominio y el mapeo de persistencia para controlar existencias de frascos completos cerrados.

## Archivos

Copia las carpetas de este paquete sobre la raíz de tu repositorio, conservando las rutas. Reemplaza los archivos existentes cuando se indique.

## Qué incluye

- `InventarioProducto`: un registro por producto, con unidades de frascos completos cerrados.
- `MovimientoInventario`: historial inmutable de entradas, salidas y ajustes, con usuario responsable, motivo, fecha y existencias antes/después.
- Validaciones para impedir cantidades negativas, salidas superiores a las existencias y movimientos sin responsable o motivo.
- Configuración EF Core y DbSets.

## Importante

Esta primera etapa todavía no expone endpoints ni modifica pantallas. Tampoco descuenta stock al vender todavía. Eso se conectará en las siguientes etapas para que toda modificación de existencias pase por un movimiento auditable.

Los mililitros de botellas abiertas y la preparación de decants se modelarán por separado; no se deben registrar como unidades de frascos cerrados.
