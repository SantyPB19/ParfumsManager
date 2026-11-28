
"use client";

import Link from "next/link";
import { useCallback, useEffect, useMemo, useState } from "react";

type InventarioItem = {
  inventarioId: string;
  presentacionId: string;
  productoId: string;
  marca: string;
  nombre: string;
  tipoPerfume: string;
  tipoPresentacion: string;
  volumenMl: number;
  precioVenta: number;
  unidadesDisponibles: number;
  fechaActualizacion?: string | null;
};

type Accion = "entradas" | "salidas" | "existencias";

const moneda = (valor: number) =>
  new Intl.NumberFormat("es-CO", {
    style: "currency",
    currency: "COP",
    maximumFractionDigits: 0,
  }).format(valor);

export default function InventarioClient({
  perfumeriaId,
}: {
  perfumeriaId: string;
}) {
  const [items, setItems] = useState<InventarioItem[]>([]);
  const [cargando, setCargando] = useState(true);
  const [error, setError] = useState("");
  const [busqueda, setBusqueda] = useState("");
  const [seleccionado, setSeleccionado] = useState<InventarioItem | null>(null);
  const [accion, setAccion] = useState<Accion>("entradas");
  const [cantidad, setCantidad] = useState("1");
  const [motivo, setMotivo] = useState("");
  const [guardando, setGuardando] = useState(false);
  const [mensaje, setMensaje] = useState("");
  const [notificacion, setNotificacion] = useState("");

  const base = `/api/perfumerias/${perfumeriaId}/inventario`;

  const cargarInventario = useCallback(async () => {
    setCargando(true);
    setError("");

    try {
      const response = await fetch(base, { cache: "no-store" });
      const data = await response.json();

      if (!response.ok) {
        throw new Error(data?.mensaje ?? "No fue posible cargar el inventario.");
      }

      setItems(Array.isArray(data) ? data : []);
    } catch (e) {
      setError(e instanceof Error ? e.message : "Ocurrió un error inesperado.");
    } finally {
      setCargando(false);
    }
  }, [base]);

  useEffect(() => {
    void cargarInventario();
  }, [cargarInventario]);

  useEffect(() => {
    if (!notificacion) return;

    const temporizador = window.setTimeout(() => {
      setNotificacion("");
    }, 3500);

    return () => window.clearTimeout(temporizador);
  }, [notificacion]);

  const filtrados = useMemo(() => {
    const termino = busqueda.trim().toLocaleLowerCase();

    if (!termino) return items;

    return items.filter((item) =>
      `${item.marca} ${item.nombre} ${item.tipoPerfume}`
        .toLocaleLowerCase()
        .includes(termino),
    );
  }, [items, busqueda]);

  const totalUnidades = items.reduce(
    (total, item) => total + item.unidadesDisponibles,
    0,
  );

  const referenciasBajas = items.filter(
    (item) => item.unidadesDisponibles <= 2,
  ).length;

  function abrirAccion(item: InventarioItem, tipo: Accion) {
    setSeleccionado(item);
    setAccion(tipo);
    setCantidad(
      tipo === "existencias" ? String(item.unidadesDisponibles) : "1",
    );
    setMotivo("");
    setMensaje("");
    setNotificacion("");
  }

  async function guardarMovimiento(
    event: React.FormEvent<HTMLFormElement>,
  ) {
    event.preventDefault();

    if (!seleccionado) return;

    const valor = Number(cantidad);

    if (
      !Number.isInteger(valor) ||
      valor < 0 ||
      (accion !== "existencias" && valor < 1)
    ) {
      setMensaje("Ingresa una cantidad válida.");
      return;
    }

    if (!motivo.trim()) {
      setMensaje("Escribe el motivo del movimiento.");
      return;
    }

    setGuardando(true);
    setMensaje("");

    try {
      const body =
        accion === "existencias"
          ? { unidadesNuevas: valor, motivo: motivo.trim() }
          : { cantidad: valor, motivo: motivo.trim() };

      const response = await fetch(
        `${base}/${seleccionado.presentacionId}/${accion}`,
        {
          method: accion === "existencias" ? "PUT" : "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify(body),
        },
      );

      const data = await response.json().catch(() => ({}));

      if (!response.ok) {
        throw new Error(
          data?.mensaje ?? "No fue posible registrar el movimiento.",
        );
      }

      const nombreAccion =
        accion === "entradas"
          ? "Entrada registrada correctamente"
          : accion === "salidas"
            ? "Salida registrada correctamente"
            : "Existencias actualizadas correctamente";

      setSeleccionado(null);
      setMensaje("");
      await cargarInventario();
      setNotificacion(nombreAccion);
    } catch (e) {
      setMensaje(
        e instanceof Error
          ? e.message
          : "Ocurrió un error inesperado.",
      );
    } finally {
      setGuardando(false);
    }
  }

  return (
    <main className="min-h-screen bg-[#F4F2ED] text-[#263445]">
      {notificacion && (
        <div
          role="status"
          className="fixed right-5 top-5 z-[70] flex max-w-sm items-center gap-3 rounded-xl border border-[#DCE9DF] bg-white px-4 py-3 shadow-lg shadow-[#14243A]/10"
        >
          <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-[#EAF3EC] text-[#39734D]">
            <svg
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="2"
              className="h-5 w-5"
            >
              <path
                d="m5 12 4 4L19 6"
                strokeLinecap="round"
                strokeLinejoin="round"
              />
            </svg>
          </div>

          <div className="min-w-0 flex-1">
            <p className="text-sm font-semibold text-[#14243A]">
              ¡Listo!
            </p>
            <p className="mt-0.5 text-xs text-[#718071]">
              {notificacion}
            </p>
          </div>

          <button
            type="button"
            onClick={() => setNotificacion("")}
            aria-label="Cerrar notificación"
            className="ml-1 text-lg text-[#9AA3AA] transition hover:text-[#14243A]"
          >
            ×
          </button>
        </div>
      )}

      <div className="mx-auto max-w-7xl px-5 py-8 sm:px-8 lg:px-12">
        <div className="mb-8 flex flex-wrap items-center justify-between gap-4">
          <div>
            <Link
              href={`/dashboard/perfumerias/${perfumeriaId}`}
              className="text-sm font-medium text-[#9A835D] hover:text-[#14243A]"
            >
              ← Volver a la perfumería
            </Link>

            <p className="mt-5 text-xs font-bold uppercase tracking-[0.2em] text-[#B7A276]">
              Gestión del negocio
            </p>

            <h1 className="mt-2 text-3xl font-semibold text-[#14243A]">
              Inventario
            </h1>

            <p className="mt-2 text-sm text-[#8490A0]">
              Consulta y controla las existencias de tus frascos completos.
            </p>
          </div>

          <button
            onClick={() => void cargarInventario()}
            className="rounded-xl border border-[#E5E2DA] bg-white px-4 py-3 text-sm font-semibold text-[#14243A] hover:border-[#B7A276]"
          >
            Actualizar
          </button>
        </div>

        <div className="mb-7 grid gap-4 sm:grid-cols-3">
          <div className="rounded-2xl border border-[#E5E2DA] bg-white p-5">
            <p className="text-sm text-[#8490A0]">Referencias</p>
            <p className="mt-2 text-3xl font-semibold text-[#14243A]">
              {items.length}
            </p>
          </div>

          <div className="rounded-2xl border border-[#E5E2DA] bg-white p-5">
            <p className="text-sm text-[#8490A0]">Unidades disponibles</p>
            <p className="mt-2 text-3xl font-semibold text-[#14243A]">
              {totalUnidades}
            </p>
          </div>

          <div className="rounded-2xl border border-[#E5E2DA] bg-white p-5">
            <p className="text-sm text-[#8490A0]">
              Referencias con 2 unidades o menos
            </p>
            <p className="mt-2 text-3xl font-semibold text-[#B17B42]">
              {referenciasBajas}
            </p>
          </div>
        </div>

        <div className="mb-5">
          <input
            value={busqueda}
            onChange={(e) => setBusqueda(e.target.value)}
            placeholder="Buscar por perfume, marca o tipo..."
            className="w-full rounded-xl border border-[#E5E2DA] bg-white px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
          />
        </div>

        {error && (
          <div className="mb-5 rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700">
            {error}
          </div>
        )}

        {cargando ? (
          <div className="rounded-2xl border border-[#E5E2DA] bg-white p-10 text-center text-sm text-[#8490A0]">
            Cargando inventario...
          </div>
        ) : filtrados.length === 0 ? (
          <div className="rounded-2xl border border-[#E5E2DA] bg-white p-10 text-center">
            <p className="font-semibold text-[#14243A]">
              No hay existencias para mostrar
            </p>
            <p className="mt-2 text-sm text-[#8490A0]">
              Crea productos con presentaciones de frasco completo desde el
              catálogo.
            </p>
            <Link
              href={`/dashboard/perfumerias/${perfumeriaId}/catalogo`}
              className="mt-5 inline-block rounded-xl bg-[#14243A] px-5 py-3 text-sm font-semibold text-white"
            >
              Ir al catálogo
            </Link>
          </div>
        ) : (
          <div className="overflow-hidden rounded-2xl border border-[#E5E2DA] bg-white">
            <div className="overflow-x-auto">
              <table className="w-full min-w-[850px] text-left text-sm">
                <thead className="bg-[#F9F8F5] text-xs uppercase tracking-wide text-[#8490A0]">
                  <tr>
                    <th className="px-5 py-4">Producto</th>
                    <th className="px-5 py-4">Tipo</th>
                    <th className="px-5 py-4">Presentación</th>
                    <th className="px-5 py-4">Precio</th>
                    <th className="px-5 py-4">Existencias</th>
                    <th className="px-5 py-4">Acciones</th>
                  </tr>
                </thead>

                <tbody className="divide-y divide-[#F0EEE8]">
                  {filtrados.map((item) => (
                    <tr key={item.presentacionId}>
                      <td className="px-5 py-4">
                        <p className="font-semibold text-[#14243A]">
                          {item.nombre}
                        </p>
                        <p className="mt-1 text-xs text-[#8490A0]">
                          {item.marca}
                        </p>
                      </td>

                      <td className="px-5 py-4 text-[#657386]">
                        {item.tipoPerfume}
                      </td>

                      <td className="px-5 py-4 text-[#657386]">
                        {item.volumenMl} ml
                      </td>

                      <td className="px-5 py-4 text-[#657386]">
                        {moneda(item.precioVenta)}
                      </td>

                      <td className="px-5 py-4">
                        <span
                          className={`rounded-full px-3 py-1 text-xs font-semibold ${
                            item.unidadesDisponibles <= 2
                              ? "bg-amber-50 text-amber-700"
                              : "bg-emerald-50 text-emerald-700"
                          }`}
                        >
                          {item.unidadesDisponibles} unidades
                        </span>
                      </td>

                      <td className="px-5 py-4">
                        <div className="flex flex-wrap gap-2">
                          <button
                            onClick={() => abrirAccion(item, "entradas")}
                            className="rounded-lg bg-[#14243A] px-3 py-2 text-xs font-semibold text-white"
                          >
                            Entrada
                          </button>

                          <button
                            onClick={() => abrirAccion(item, "salidas")}
                            className="rounded-lg border border-[#E5E2DA] px-3 py-2 text-xs font-semibold text-[#14243A]"
                          >
                            Salida
                          </button>

                          <button
                            onClick={() => abrirAccion(item, "existencias")}
                            className="rounded-lg border border-[#B7A276] px-3 py-2 text-xs font-semibold text-[#8A7049]"
                          >
                            Ajustar
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {seleccionado && (
          <div className="fixed inset-0 z-50 flex items-center justify-center bg-[#14243A]/50 p-4">
            <form
              onSubmit={guardarMovimiento}
              className="w-full max-w-md rounded-2xl bg-white p-6 shadow-2xl"
            >
              <div className="mb-5 flex items-start justify-between gap-4">
                <div>
                  <p className="text-xs font-bold uppercase tracking-wider text-[#B7A276]">
                    Movimiento de inventario
                  </p>

                  <h2 className="mt-2 text-xl font-semibold text-[#14243A]">
                    {accion === "entradas"
                      ? "Registrar entrada"
                      : accion === "salidas"
                        ? "Registrar salida"
                        : "Ajustar existencias"}
                  </h2>

                  <p className="mt-1 text-sm text-[#8490A0]">
                    {seleccionado.marca} · {seleccionado.nombre}
                  </p>
                </div>

                <button
                  type="button"
                  onClick={() => setSeleccionado(null)}
                  className="text-xl text-[#8490A0]"
                >
                  ×
                </button>
              </div>

              <label className="mb-2 block text-sm font-medium text-[#263445]">
                {accion === "existencias"
                  ? "Nueva cantidad de unidades"
                  : "Cantidad de unidades"}
              </label>

              <input
                type="number"
                min={accion === "existencias" ? 0 : 1}
                step={1}
                value={cantidad}
                onChange={(e) => setCantidad(e.target.value)}
                className="mb-4 w-full rounded-xl border border-[#E5E2DA] px-4 py-3 outline-none focus:border-[#B7A276]"
                required
              />

              <label className="mb-2 block text-sm font-medium text-[#263445]">
                Motivo
              </label>

              <textarea
                value={motivo}
                onChange={(e) => setMotivo(e.target.value)}
                placeholder="Describe el motivo del movimiento..."
                rows={3}
                className="w-full rounded-xl border border-[#E5E2DA] px-4 py-3 outline-none focus:border-[#B7A276]"
                required
              />

              {mensaje && (
                <p className="mt-3 text-sm text-red-600">{mensaje}</p>
              )}

              <div className="mt-6 flex justify-end gap-3">
                <button
                  type="button"
                  onClick={() => setSeleccionado(null)}
                  className="rounded-xl border border-[#E5E2DA] px-4 py-3 text-sm font-semibold"
                >
                  Cancelar
                </button>

                <button
                  disabled={guardando}
                  className="rounded-xl bg-[#14243A] px-5 py-3 text-sm font-semibold text-white disabled:opacity-50"
                >
                  {guardando ? "Guardando..." : "Guardar movimiento"}
                </button>
              </div>
            </form>
          </div>
        )}
      </div>
    </main>
  );
}
