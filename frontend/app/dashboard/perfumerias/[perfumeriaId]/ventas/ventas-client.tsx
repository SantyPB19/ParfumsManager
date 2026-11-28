
"use client";

import { useCallback, useEffect, useMemo, useState } from "react";
import Link from "next/link";

type InventarioItem = {
  presentacionId: string;
  productoId: string;
  marca: string;
  nombre: string;
  tipoPerfume: string;
  tipoPresentacion: string;
  volumenMl: number;
  precioVenta: number;
  unidadesDisponibles: number;
};

type DetalleVenta = {
  id: string;
  marca: string;
  nombreProducto: string;
  tipoPerfume: string;
  tipoPresentacion: string;
  volumenMl: number;
  cantidad: number;
  precioUnitario: number;
  descuentoUnitario: number;
  subtotal: number;
  total: number;
};

type Venta = {
  id: string;
  fechaVenta: string;
  subtotal: number;
  descuentoTotal: number;
  total: number;
  detalles: DetalleVenta[];
};

type ItemCarrito = {
  presentacionId: string;
  cantidad: number;
  descuentoUnitario: number;
};

const formatoCOP = (valor: number) =>
  new Intl.NumberFormat("es-CO", {
    style: "currency",
    currency: "COP",
    maximumFractionDigits: 0,
  }).format(valor);

export default function VentasClient({
  perfumeriaId,
}: {
  perfumeriaId: string;
}) {
  const [inventario, setInventario] = useState<InventarioItem[]>([]);
  const [ventas, setVentas] = useState<Venta[]>([]);
  const [carrito, setCarrito] = useState<ItemCarrito[]>([]);
  const [cargando, setCargando] = useState(true);
  const [guardando, setGuardando] = useState(false);
  const [error, setError] = useState("");
  const [notificacion, setNotificacion] = useState("");

  const cargarDatos = useCallback(async () => {
    setCargando(true);
    setError("");

    try {
      const [respuestaInventario, respuestaVentas] = await Promise.all([
        fetch(`/api/perfumerias/${perfumeriaId}/inventario`, {
          cache: "no-store",
        }),
        fetch(`/api/perfumerias/${perfumeriaId}/ventas`, {
          cache: "no-store",
        }),
      ]);

      const datosInventario = await respuestaInventario.json();
      const datosVentas = await respuestaVentas.json();

      if (!respuestaInventario.ok) {
        throw new Error(datosInventario.mensaje || "No se pudo cargar el inventario.");
      }

      if (!respuestaVentas.ok) {
        throw new Error(datosVentas.mensaje || "No se pudo cargar el historial.");
      }

      setInventario(Array.isArray(datosInventario) ? datosInventario : []);
      setVentas(Array.isArray(datosVentas) ? datosVentas : []);
    } catch (e) {
      setError(e instanceof Error ? e.message : "Ocurrió un error al cargar los datos.");
    } finally {
      setCargando(false);
    }
  }, [perfumeriaId]);

  useEffect(() => {
    void cargarDatos();
  }, [cargarDatos]);

  useEffect(() => {
    if (!notificacion) return;
    const temporizador = setTimeout(() => setNotificacion(""), 3500);
    return () => clearTimeout(temporizador);
  }, [notificacion]);

  const agregarProducto = (presentacionId: string) => {
    const producto = inventario.find((p) => p.presentacionId === presentacionId);

    if (!producto || producto.unidadesDisponibles < 1) return;

    setCarrito((actual) => {
      const existente = actual.find((item) => item.presentacionId === presentacionId);

      if (existente) {
        return actual.map((item) =>
          item.presentacionId === presentacionId
            ? {
                ...item,
                cantidad: Math.min(item.cantidad + 1, producto.unidadesDisponibles),
              }
            : item
        );
      }

      return [...actual, { presentacionId, cantidad: 1, descuentoUnitario: 0 }];
    });
  };

  const actualizarItem = (
    presentacionId: string,
    campo: "cantidad" | "descuentoUnitario",
    valor: number
  ) => {
    setCarrito((actual) =>
      actual.map((item) => {
        if (item.presentacionId !== presentacionId) return item;

        const producto = inventario.find((p) => p.presentacionId === presentacionId);
        if (!producto) return item;

        if (campo === "cantidad") {
          return {
            ...item,
            cantidad: Math.max(1, Math.min(Math.floor(valor || 1), producto.unidadesDisponibles)),
          };
        }

        return {
          ...item,
          descuentoUnitario: Math.max(0, Math.min(valor || 0, producto.precioVenta)),
        };
      })
    );
  };

  const quitarItem = (presentacionId: string) => {
    setCarrito((actual) =>
      actual.filter((item) => item.presentacionId !== presentacionId)
    );
  };

  const resumen = useMemo(() => {
    return carrito.reduce(
      (total, item) => {
        const producto = inventario.find(
          (p) => p.presentacionId === item.presentacionId
        );

        if (!producto) return total;

        total.subtotal += producto.precioVenta * item.cantidad;
        total.descuento += item.descuentoUnitario * item.cantidad;
        return total;
      },
      { subtotal: 0, descuento: 0 }
    );
  }, [carrito, inventario]);

  const registrarVenta = async () => {
    if (carrito.length === 0) {
      setError("Agrega al menos un producto para registrar la venta.");
      return;
    }

    setGuardando(true);
    setError("");

    try {
      const response = await fetch(`/api/perfumerias/${perfumeriaId}/ventas`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          detalles: carrito.map((item) => ({
            presentacionId: item.presentacionId,
            cantidad: item.cantidad,
          })),
          descuentos: carrito
            .filter((item) => item.descuentoUnitario > 0)
            .map((item) => ({
              presentacionId: item.presentacionId,
              descuentoUnitario: item.descuentoUnitario,
            })),
        }),
      });

      const resultado = await response.json();

      if (!response.ok) {
        throw new Error(
          resultado.mensaje ||
            "No fue posible registrar la venta. Verifica los permisos y las existencias."
        );
      }

      setCarrito([]);
      setNotificacion("¡Venta registrada correctamente!");
      await cargarDatos();
    } catch (e) {
      setError(e instanceof Error ? e.message : "Ocurrió un error al registrar la venta.");
    } finally {
      setGuardando(false);
    }
  };

  const totalUnidades = inventario.reduce(
    (total, producto) => total + producto.unidadesDisponibles,
    0
  );

  return (
    <main className="min-h-screen bg-[#F4F2ED] text-[#263445]">
      {notificacion && (
        <div className="fixed right-5 top-5 z-50 rounded-xl border border-green-200 bg-white px-5 py-4 shadow-lg">
          <p className="font-semibold text-green-700">{notificacion}</p>
        </div>
      )}

      <div className="mx-auto max-w-7xl px-5 py-8 sm:px-8 lg:px-12">
        <Link
          href={`/dashboard/perfumerias/${perfumeriaId}`}
          className="text-sm font-semibold text-[#233D5B] hover:text-[#B7A276]"
        >
          ← Volver a la perfumería
        </Link>

        <div className="mt-6 flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
          <div>
            <p className="text-sm font-semibold uppercase tracking-[0.2em] text-[#B7A276]">
              Gestión comercial
            </p>
            <h1 className="mt-2 text-3xl font-bold text-[#14243A]">Ventas</h1>
            <p className="mt-2 text-sm text-slate-600">
              Registra operaciones y consulta el historial de ventas.
            </p>
          </div>

          <button
            onClick={() => void cargarDatos()}
            className="rounded-xl border border-[#D8D3C8] bg-white px-4 py-2.5 text-sm font-semibold text-[#233D5B] hover:bg-[#F9F8F5]"
          >
            Actualizar información
          </button>
        </div>

        {error && (
          <div className="mt-6 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
            {error}
            <button
              onClick={() => setError("")}
              className="ml-3 font-bold"
              aria-label="Cerrar mensaje"
            >
              ×
            </button>
          </div>
        )}

        <section className="mt-8 grid gap-4 sm:grid-cols-3">
          <div className="rounded-2xl border border-[#E7E2D8] bg-white p-5 shadow-sm">
            <p className="text-sm text-slate-500">Ventas registradas</p>
            <p className="mt-2 text-3xl font-bold text-[#14243A]">{ventas.length}</p>
          </div>
          <div className="rounded-2xl border border-[#E7E2D8] bg-white p-5 shadow-sm">
            <p className="text-sm text-slate-500">Referencias disponibles</p>
            <p className="mt-2 text-3xl font-bold text-[#14243A]">{inventario.length}</p>
          </div>
          <div className="rounded-2xl border border-[#E7E2D8] bg-white p-5 shadow-sm">
            <p className="text-sm text-slate-500">Unidades disponibles</p>
            <p className="mt-2 text-3xl font-bold text-[#14243A]">{totalUnidades}</p>
          </div>
        </section>

        <section className="mt-8 rounded-2xl border border-[#E7E2D8] bg-white p-5 shadow-sm sm:p-7">
          <div className="flex flex-col justify-between gap-2 sm:flex-row sm:items-center">
            <div>
              <h2 className="text-xl font-bold text-[#14243A]">Registrar venta</h2>
              <p className="mt-1 text-sm text-slate-500">
                Selecciona los productos y cantidades de esta operación.
              </p>
            </div>
            <span className="rounded-full bg-[#F4F2ED] px-3 py-1 text-xs font-semibold text-[#6B6253]">
              {carrito.length} producto(s)
            </span>
          </div>

          <div className="mt-5">
            <label className="mb-2 block text-sm font-semibold text-[#263445]">
              Agregar producto
            </label>
            <select
              defaultValue=""
              onChange={(e) => {
                if (e.target.value) agregarProducto(e.target.value);
                e.target.value = "";
              }}
              disabled={cargando || inventario.length === 0}
              className="w-full rounded-xl border border-[#D8D3C8] bg-white px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
            >
              <option value="">Selecciona un producto del inventario...</option>
              {inventario
                .filter((p) => p.unidadesDisponibles > 0)
                .map((producto) => (
                  <option key={producto.presentacionId} value={producto.presentacionId}>
                    {producto.marca} - {producto.nombre} · {producto.volumenMl} ml ·{" "}
                    {formatoCOP(producto.precioVenta)} · Stock: {producto.unidadesDisponibles}
                  </option>
                ))}
            </select>
            {inventario.length === 0 && !cargando && (
              <p className="mt-2 text-sm text-amber-700">
                No hay productos de frasco completo disponibles para vender en el inventario.
              </p>
            )}
          </div>

          {carrito.length > 0 && (
            <div className="mt-6 overflow-x-auto">
              <table className="w-full min-w-[700px] text-left text-sm">
                <thead className="border-b border-[#EAE6DE] text-xs uppercase tracking-wide text-slate-500">
                  <tr>
                    <th className="pb-3 pr-4">Producto</th>
                    <th className="pb-3 pr-4">Precio</th>
                    <th className="pb-3 pr-4">Cantidad</th>
                    <th className="pb-3 pr-4">Descuento por unidad</th>
                    <th className="pb-3 pr-4">Total</th>
                    <th className="pb-3"> </th>
                  </tr>
                </thead>
                <tbody>
                  {carrito.map((item) => {
                    const producto = inventario.find(
                      (p) => p.presentacionId === item.presentacionId
                    );

                    if (!producto) return null;

                    const total =
                      (producto.precioVenta - item.descuentoUnitario) * item.cantidad;

                    return (
                      <tr key={item.presentacionId} className="border-b border-[#F0EDE7]">
                        <td className="py-4 pr-4">
                          <p className="font-semibold text-[#14243A]">
                            {producto.nombre}
                          </p>
                          <p className="text-xs text-slate-500">
                            {producto.marca} · {producto.volumenMl} ml
                          </p>
                        </td>
                        <td className="py-4 pr-4 whitespace-nowrap">
                          {formatoCOP(producto.precioVenta)}
                        </td>
                        <td className="py-4 pr-4">
                          <input
                            type="number"
                            min={1}
                            max={producto.unidadesDisponibles}
                            value={item.cantidad}
                            onChange={(e) =>
                              actualizarItem(
                                item.presentacionId,
                                "cantidad",
                                Number(e.target.value)
                              )
                            }
                            className="w-20 rounded-lg border border-[#D8D3C8] px-2 py-2"
                          />
                          <p className="mt-1 text-xs text-slate-400">
                            Stock: {producto.unidadesDisponibles}
                          </p>
                        </td>
                        <td className="py-4 pr-4">
                          <input
                            type="number"
                            min={0}
                            max={producto.precioVenta}
                            value={item.descuentoUnitario}
                            onChange={(e) =>
                              actualizarItem(
                                item.presentacionId,
                                "descuentoUnitario",
                                Number(e.target.value)
                              )
                            }
                            className="w-32 rounded-lg border border-[#D8D3C8] px-2 py-2"
                          />
                        </td>
                        <td className="py-4 pr-4 font-semibold whitespace-nowrap">
                          {formatoCOP(total)}
                        </td>
                        <td className="py-4">
                          <button
                            onClick={() => quitarItem(item.presentacionId)}
                            className="font-semibold text-red-600 hover:text-red-800"
                          >
                            Quitar
                          </button>
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>
          )}

          <div className="mt-6 flex flex-col items-end gap-2 border-t border-[#EAE6DE] pt-5">
            <p className="text-sm text-slate-500">
              Subtotal: <strong className="text-[#263445]">{formatoCOP(resumen.subtotal)}</strong>
            </p>
            <p className="text-sm text-slate-500">
              Descuentos: <strong className="text-[#263445]">{formatoCOP(resumen.descuento)}</strong>
            </p>
            <p className="text-2xl font-bold text-[#14243A]">
              Total: {formatoCOP(resumen.subtotal - resumen.descuento)}
            </p>
            <button
              onClick={() => void registrarVenta()}
              disabled={guardando || cargando || carrito.length === 0}
              className="mt-3 rounded-xl bg-[#14243A] px-6 py-3 text-sm font-semibold text-white transition hover:bg-[#233D5B] disabled:cursor-not-allowed disabled:opacity-50"
            >
              {guardando ? "Registrando..." : "Confirmar venta"}
            </button>
          </div>
        </section>

        <section className="mt-8 rounded-2xl border border-[#E7E2D8] bg-white p-5 shadow-sm sm:p-7">
          <div className="flex flex-col justify-between gap-2 sm:flex-row sm:items-center">
            <div>
              <h2 className="text-xl font-bold text-[#14243A]">Historial de ventas</h2>
              <p className="mt-1 text-sm text-slate-500">
                Consulta las operaciones registradas y sus valores originales.
              </p>
            </div>
            <span className="text-sm text-slate-500">
              {ventas.length} registro(s)
            </span>
          </div>

          {cargando ? (
            <p className="py-10 text-center text-sm text-slate-500">Cargando ventas...</p>
          ) : ventas.length === 0 ? (
            <p className="py-10 text-center text-sm text-slate-500">
              Todavía no hay ventas registradas.
            </p>
          ) : (
            <div className="mt-5 space-y-4">
              {ventas.map((venta) => (
                <article
                  key={venta.id}
                  className="rounded-xl border border-[#EAE6DE] p-4 sm:p-5"
                >
                  <div className="flex flex-col justify-between gap-3 sm:flex-row">
                    <div>
                      <p className="font-bold text-[#14243A]">
                        Venta #{venta.id.slice(0, 8).toUpperCase()}
                      </p>
                      <p className="mt-1 text-xs text-slate-500">
                        {new Date(venta.fechaVenta).toLocaleString("es-CO")}
                      </p>
                    </div>
                    <div className="sm:text-right">
                      <p className="text-xl font-bold text-[#14243A]">
                        {formatoCOP(venta.total)}
                      </p>
                      <p className="text-xs text-slate-500">
                        Descuento: {formatoCOP(venta.descuentoTotal)}
                      </p>
                    </div>
                  </div>

                  <div className="mt-4 space-y-2 border-t border-[#F0EDE7] pt-3">
                    {venta.detalles?.map((detalle) => (
                      <div
                        key={detalle.id}
                        className="flex flex-col justify-between gap-1 text-sm sm:flex-row"
                      >
                        <span className="text-slate-600">
                          {detalle.marca} - {detalle.nombreProducto} ({detalle.volumenMl} ml)
                          {" "}× {detalle.cantidad}
                        </span>
                        <span className="font-semibold text-[#263445]">
                          {formatoCOP(detalle.total)}
                        </span>
                      </div>
                    ))}
                  </div>
                </article>
              ))}
            </div>
          )}
        </section>
      </div>
    </main>
  );
}
