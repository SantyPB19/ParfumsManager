
"use client";

import { useCallback, useEffect, useMemo, useState } from "react";
import Link from "next/link";

type TipoPerfume = "Designer" | "Arabe" | "Niche";
type EtapaNota = "Salida" | "Corazon" | "Fondo";
type TipoPresentacion = "FrascoCompleto" | "Decant";

type Nota = {
  id?: string;
  nombre: string;
  etapa: EtapaNota;
};

type Presentacion = {
  id?: string;
  tipo: TipoPresentacion;
  volumenMl: number;
  precioVenta: number;
  activa: boolean;
};

type Producto = {
  id: string;
  marca: string;
  nombre: string;
  tipo: TipoPerfume;
  concentracion: string;
  descripcion?: string | null;
  familiaOlfativa?: string | null;
  activo: boolean;
  notasOlfativas: Nota[];
  presentaciones: Presentacion[];
};

type FormularioProducto = {
  marca: string;
  nombre: string;
  tipo: TipoPerfume;
  concentracion: string;
  descripcion: string;
  familiaOlfativa: string;
  notasOlfativas: Nota[];
  presentaciones: Presentacion[];
};

const formularioInicial: FormularioProducto = {
  marca: "",
  nombre: "",
  tipo: "Designer",
  concentracion: "",
  descripcion: "",
  familiaOlfativa: "",
  notasOlfativas: [],
  presentaciones: [
    {
      tipo: "FrascoCompleto",
      volumenMl: 100,
      precioVenta: 0,
      activa: true,
    },
  ],
};

const tiposPerfume = [
  { value: "Designer", label: "Designer" },
  { value: "Arabe", label: "Árabe" },
  { value: "Niche", label: "Niche" },
];

const etapasNota = [
  { value: "Salida", label: "Salida" },
  { value: "Corazon", label: "Corazón" },
  { value: "Fondo", label: "Fondo" },
];

const familias = [
  "Cítrica",
  "Floral",
  "Amaderada",
  "Oriental",
  "Aromática",
  "Frutal",
  "Dulce",
  "Fresca",
  "Especiada",
  "Almizclada",
  "Cuero",
  "Gourmand",
  "Otra",
];

function formatoPrecio(valor: number) {
  return valor.toLocaleString("es-CO", {
    style: "currency",
    currency: "COP",
    maximumFractionDigits: 0,
  });
}

/**
 * Convierte el texto del precio en un número entero.
 * Ejemplo:
 * "350.000" -> 350000
 * "350000"  -> 350000
 */
function convertirPrecio(valor: string): number {
  const limpio = valor.replace(/[^\d]/g, "");
  return limpio ? Number(limpio) : 0;
}

function obtenerMensajeError(data: unknown, fallback: string) {
  if (data && typeof data === "object" && "mensaje" in data) {
    const mensaje = (data as { mensaje?: unknown }).mensaje;

    if (typeof mensaje === "string") return mensaje;
  }

  return fallback;
}

/**
 * Convierte enums numéricos del backend a los textos
 * que esperan los contratos del frontend.
 */
function normalizarEnum<T extends string>(
  valor: unknown,
  equivalencias: Record<number, T>,
  valoresPermitidos: readonly T[],
  valorPredeterminado: T,
): T {
  if (typeof valor === "number" && Number.isInteger(valor)) {
    return equivalencias[valor] ?? valorPredeterminado;
  }

  if (typeof valor === "string") {
    const texto = valor.trim();

    if (valoresPermitidos.includes(texto as T)) {
      return texto as T;
    }

    const numero = Number(texto);

    if (Number.isInteger(numero)) {
      return equivalencias[numero] ?? valorPredeterminado;
    }
  }

  return valorPredeterminado;
}

function normalizarTipoPerfume(valor: unknown): TipoPerfume {
  return normalizarEnum(
    valor,
    {
      1: "Designer",
      2: "Arabe",
      3: "Niche",
    },
    ["Designer", "Arabe", "Niche"],
    "Designer",
  );
}

function normalizarEtapaNota(valor: unknown): EtapaNota {
  return normalizarEnum(
    valor,
    {
      1: "Salida",
      2: "Corazon",
      3: "Fondo",
    },
    ["Salida", "Corazon", "Fondo"],
    "Salida",
  );
}

function normalizarTipoPresentacion(valor: unknown): TipoPresentacion {
  return normalizarEnum(
    valor,
    {
      1: "FrascoCompleto",
      2: "Decant",
    },
    ["FrascoCompleto", "Decant"],
    "FrascoCompleto",
  );
}

/**
 * Normaliza un producto recibido de la API.
 * La API puede devolver enums como números.
 */
function normalizarProducto(datos: unknown): Producto {
  const producto = datos as Record<string, unknown>;

  const notas = Array.isArray(producto.notasOlfativas)
    ? producto.notasOlfativas
    : [];

  const presentaciones = Array.isArray(producto.presentaciones)
    ? producto.presentaciones
    : [];

  return {
    id: String(producto.id ?? ""),
    marca: String(producto.marca ?? ""),
    nombre: String(producto.nombre ?? ""),
    tipo: normalizarTipoPerfume(producto.tipo),
    concentracion: String(producto.concentracion ?? ""),
    descripcion:
      typeof producto.descripcion === "string"
        ? producto.descripcion
        : null,
    familiaOlfativa:
      typeof producto.familiaOlfativa === "string"
        ? producto.familiaOlfativa
        : null,
    activo: Boolean(producto.activo),

    notasOlfativas: notas.map((elemento) => {
      const nota = elemento as Record<string, unknown>;

      return {
        id: nota.id ? String(nota.id) : undefined,
        nombre: String(nota.nombre ?? ""),
        etapa: normalizarEtapaNota(nota.etapa),
      };
    }),

    presentaciones: presentaciones.map((elemento) => {
      const presentacion = elemento as Record<string, unknown>;

      return {
        id: presentacion.id
          ? String(presentacion.id)
          : undefined,
        tipo: normalizarTipoPresentacion(presentacion.tipo),
        volumenMl: Number(presentacion.volumenMl ?? 0),
        precioVenta: Number(presentacion.precioVenta ?? 0),
        activa: Boolean(presentacion.activa),
      };
    }),
  };
}

export default function CatalogoProductos({
  perfumeriaId,
}: {
  perfumeriaId: string;
}) {
  const [productos, setProductos] = useState<Producto[]>([]);
  const [cargando, setCargando] = useState(true);
  const [error, setError] = useState("");
  const [mensaje, setMensaje] = useState("");

  const [busqueda, setBusqueda] = useState("");
  const [tipoFiltro, setTipoFiltro] = useState("");
  const [familiaFiltro, setFamiliaFiltro] = useState("");

  const [modalAbierto, setModalAbierto] = useState(false);
  const [productoEditando, setProductoEditando] = useState<string | null>(null);
  const [formulario, setFormulario] =
    useState<FormularioProducto>(formularioInicial);
  const [guardando, setGuardando] = useState(false);
  const [preciosTexto, setPreciosTexto] = useState<string[]>([]);

  const urlBase = `/api/perfumerias/${perfumeriaId}/productos`;

  const cargarProductos = useCallback(async () => {
    setCargando(true);
    setError("");

    try {
      const parametros = new URLSearchParams();

      if (busqueda.trim()) {
        parametros.set("busqueda", busqueda.trim());
      }

      if (tipoFiltro) {
        parametros.set("tipo", tipoFiltro);
      }

      if (familiaFiltro) {
        parametros.set("familiaOlfativa", familiaFiltro);
      }

      const url = `${urlBase}${parametros.size ? `?${parametros}` : ""}`;

      const response = await fetch(url, {
        method: "GET",
        cache: "no-store",
      });

      const data = await response.json().catch(() => null);

      if (!response.ok) {
        throw new Error(
          obtenerMensajeError(data, "No fue posible cargar el catálogo."),
        );
      }

      setProductos(
        Array.isArray(data)
          ? data.map((producto) => normalizarProducto(producto))
          : [],
      );
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "No fue posible cargar el catálogo.",
      );
    } finally {
      setCargando(false);
    }
  }, [urlBase, busqueda, tipoFiltro, familiaFiltro]);

  useEffect(() => {
    cargarProductos();
  }, [cargarProductos]);

  useEffect(() => {
    if (!mensaje) return;

    const temporizador = window.setTimeout(() => setMensaje(""), 4000);

    return () => window.clearTimeout(temporizador);
  }, [mensaje]);

  const productosActivos = useMemo(
    () => productos.filter((producto) => producto.activo),
    [productos],
  );

  function abrirFormularioNuevo() {
    setProductoEditando(null);
    setPreciosTexto(["0"]);
    setMensaje("");

    setFormulario({
      ...formularioInicial,
      notasOlfativas: [],
      presentaciones: [
        {
          tipo: "FrascoCompleto",
          volumenMl: 100,
          precioVenta: 0,
          activa: true,
        },
      ],
    });

    setError("");
    setModalAbierto(true);
  }

  function abrirFormularioEditar(productoOriginal: Producto) {
    const producto = normalizarProducto(productoOriginal);

    setProductoEditando(producto.id);
    setMensaje("");

    setPreciosTexto(
      producto.presentaciones.map((presentacion) =>
        String(presentacion.precioVenta ?? 0),
      ),
    );

    setFormulario({
      marca: producto.marca,
      nombre: producto.nombre,
      tipo: producto.tipo,
      concentracion: producto.concentracion,
      descripcion: producto.descripcion ?? "",
      familiaOlfativa: producto.familiaOlfativa ?? "",

      notasOlfativas: producto.notasOlfativas.map((nota) => ({
        id: nota.id,
        nombre: nota.nombre,
        etapa: nota.etapa,
      })),

      presentaciones: producto.presentaciones.map((presentacion) => ({
        id: presentacion.id,
        tipo: presentacion.tipo,
        volumenMl: presentacion.volumenMl,
        precioVenta: presentacion.precioVenta,
        activa: presentacion.activa,
      })),
    });

    setError("");
    setModalAbierto(true);
  }

  function cerrarFormulario() {
    if (guardando) return;

    setModalAbierto(false);
    setProductoEditando(null);
    setError("");
    setMensaje("");
  }

  function actualizarCampo<K extends keyof FormularioProducto>(
    campo: K,
    valor: FormularioProducto[K],
  ) {
    setFormulario((actual) => ({
      ...actual,
      [campo]: valor,
    }));
  }

  function agregarNota() {
    setFormulario((actual) => ({
      ...actual,
      notasOlfativas: [
        ...actual.notasOlfativas,
        { nombre: "", etapa: "Salida" },
      ],
    }));
  }

  function modificarNota(index: number, campo: keyof Nota, valor: string) {
    setFormulario((actual) => ({
      ...actual,
      notasOlfativas: actual.notasOlfativas.map((nota, i) =>
        i === index ? { ...nota, [campo]: valor } : nota,
      ),
    }));
  }

  function eliminarNota(index: number) {
    setFormulario((actual) => ({
      ...actual,
      notasOlfativas: actual.notasOlfativas.filter((_, i) => i !== index),
    }));
  }

  function agregarPresentacion() {
    setPreciosTexto((actual) => [...actual, "0"]);

    setFormulario((actual) => ({
      ...actual,
      presentaciones: [
        ...actual.presentaciones,
        {
          tipo: "Decant",
          volumenMl: 5,
          precioVenta: 0,
          activa: true,
        },
      ],
    }));
  }

  function actualizarPrecioTexto(index: number, valor: string) {
    setPreciosTexto((actual) => {
      const copia = [...actual];
      copia[index] = valor;
      return copia;
    });
  }

  function modificarPresentacion(
    index: number,
    campo: keyof Presentacion,
    valor: string | number | boolean,
  ) {
    setFormulario((actual) => ({
      ...actual,
      presentaciones: actual.presentaciones.map((presentacion, i) =>
        i === index ? { ...presentacion, [campo]: valor } : presentacion,
      ),
    }));
  }

  function eliminarPresentacion(index: number) {
    setFormulario((actual) => ({
      ...actual,
      presentaciones: actual.presentaciones.map((presentacion, i) =>
        i === index
          ? { ...presentacion, activa: false }
          : presentacion,
      ),
    }));
  }

  async function guardarProducto(
    event: React.FormEvent<HTMLFormElement>,
  ) {
    event.preventDefault();

    setError("");
    setMensaje("");

    if (!formulario.marca.trim() || !formulario.nombre.trim()) {
      setError("La marca y el nombre del perfume son obligatorios.");
      return;
    }

    if (!formulario.concentracion.trim()) {
      setError("Debes indicar la concentración.");
      return;
    }

    const presentacionesActivas = formulario.presentaciones.filter(
      (presentacion) => presentacion.activa,
    );

    if (presentacionesActivas.length === 0) {
      setError("Debes tener al menos una presentación activa.");
      return;
    }

    if (
      formulario.notasOlfativas.some((nota) => !nota.nombre.trim())
    ) {
      setError("Todas las notas olfativas deben tener un nombre.");
      return;
    }

    if (
      presentacionesActivas.some(
        (presentacion) => {
          const index = formulario.presentaciones.indexOf(presentacion);
          const precio = convertirPrecio(
            preciosTexto[index] ?? String(presentacion.precioVenta),
          );

          return presentacion.volumenMl <= 0 || precio < 0;
        },
      )
    ) {
      setError(
        "Las presentaciones deben tener un volumen mayor a cero y un precio válido.",
      );
      return;
    }

    setGuardando(true);

    try {
      // Guardamos estos valores antes de realizar la petición.
      // Así sabemos si estamos editando o creando incluso después
      // de que la petición termine.
      const estabaEditando = Boolean(productoEditando);
      const productoIdActual = productoEditando;

      const body = {
        marca: formulario.marca.trim(),
        nombre: formulario.nombre.trim(),
        tipo: formulario.tipo,
        concentracion: formulario.concentracion.trim(),
        descripcion: formulario.descripcion.trim() || null,
        familiaOlfativa: formulario.familiaOlfativa.trim() || null,

        notasOlfativas: formulario.notasOlfativas.map((nota) => ({
          ...(nota.id ? { id: nota.id } : {}),
          nombre: nota.nombre.trim(),
          etapa: nota.etapa,
        })),

        presentaciones: formulario.presentaciones.map(
          (presentacion, index) => ({
            ...(presentacion.id ? { id: presentacion.id } : {}),
            tipo: presentacion.tipo,
            volumenMl: Number(presentacion.volumenMl),
            precioVenta: convertirPrecio(
              preciosTexto[index] ?? String(presentacion.precioVenta),
            ),
            activa: presentacion.activa,
          }),
        ),
      };

      const response = await fetch(
        estabaEditando
          ? `${urlBase}?productoId=${encodeURIComponent(productoIdActual!)}`
          : urlBase,
        {
          method: estabaEditando ? "PUT" : "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify(body),
        },
      );

      const data = await response.json().catch(() => null);

      if (!response.ok) {
        const erroresValidacion =
          data &&
          typeof data === "object" &&
          "errors" in data &&
          data.errors &&
          typeof data.errors === "object"
            ? Object.values(data.errors as Record<string, unknown>)
                .flat()
                .filter((item): item is string => typeof item === "string")
                .join(" ")
            : "";

        throw new Error(
          erroresValidacion ||
            obtenerMensajeError(
              data,
              estabaEditando
                ? "No fue posible actualizar el producto."
                : "No fue posible crear el producto.",
            ),
        );
      }

      // Conservamos los datos que acabamos de guardar en el formulario.
      // Esto permite seguir editando sin tener que volver a abrirlo.
      const formularioGuardado: FormularioProducto = {
        marca: body.marca,
        nombre: body.nombre,
        tipo: body.tipo,
        concentracion: body.concentracion,
        descripcion: body.descripcion ?? "",
        familiaOlfativa: body.familiaOlfativa ?? "",

        notasOlfativas: body.notasOlfativas.map((nota) => ({
          ...nota,
        })),

        presentaciones: body.presentaciones.map((presentacion) => ({
          ...presentacion,
        })),
      };

      setFormulario(formularioGuardado);

      setPreciosTexto(
        formularioGuardado.presentaciones.map((presentacion) =>
          String(presentacion.precioVenta),
        ),
      );

      // Actualizamos la lista de productos sin cerrar el modal.
      await cargarProductos();

      // Conservamos el ID del producto que se estaba editando.
      if (estabaEditando && productoIdActual) {
        setProductoEditando(productoIdActual);
      }

      setError("");

      setMensaje(
        estabaEditando
          ? "Cambios guardados correctamente."
          : "Perfume registrado correctamente.",
      );

      // IMPORTANTE:
      // No cerramos el modal.
      // No limpiamos productoEditando.
      // El usuario permanece en el formulario.
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "Ocurrió un error al guardar el producto.",
      );
    } finally {
      setGuardando(false);
    }
  }

  return (
    <main className="min-h-screen bg-[#F4F2ED] text-[#263445]">
      <div className="mx-auto max-w-7xl px-5 py-8 sm:px-8 lg:px-12">
        <div className="mb-7">
          <Link
            href={`/dashboard/perfumerias/${perfumeriaId}`}
            className="inline-flex items-center gap-2 text-sm font-medium text-[#233D5B] transition hover:text-[#B7A276]"
          >
            <span aria-hidden="true">←</span>
            Volver a la administración
          </Link>
        </div>

        <header className="mb-8 flex flex-col justify-between gap-5 md:flex-row md:items-end">
          <div>
            <p className="mb-2 text-xs font-bold uppercase tracking-[0.22em] text-[#B7A276]">
              Parfums Manager
            </p>
            <h1 className="text-3xl font-bold tracking-tight text-[#14243A] sm:text-4xl">
              Catálogo de productos
            </h1>
            <p className="mt-3 max-w-2xl text-sm leading-6 text-[#657184]">
              Organiza tus perfumes, sus características olfativas y las
              presentaciones disponibles para la venta.
            </p>
          </div>

          <button
            type="button"
            onClick={abrirFormularioNuevo}
            className="inline-flex items-center justify-center gap-2 rounded-xl bg-[#14243A] px-5 py-3 text-sm font-semibold text-white shadow-sm transition hover:bg-[#233D5B]"
          >
            <span className="text-lg">+</span>
            Registrar perfume
          </button>
        </header>

        {mensaje && !modalAbierto && (
          <div className="mb-6 rounded-xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-800">
            {mensaje}
          </div>
        )}

        {error && !modalAbierto && (
          <div className="mb-6 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
            {error}
          </div>
        )}

        <section className="mb-6 grid grid-cols-1 gap-4 sm:grid-cols-3">
          <div className="rounded-2xl border border-[#E5E2DA] bg-white p-5">
            <p className="text-sm text-[#738093]">Productos consultados</p>
            <p className="mt-2 text-3xl font-bold text-[#14243A]">
              {productos.length}
            </p>
          </div>

          <div className="rounded-2xl border border-[#E5E2DA] bg-white p-5">
            <p className="text-sm text-[#738093]">Productos activos</p>
            <p className="mt-2 text-3xl font-bold text-[#14243A]">
              {productosActivos.length}
            </p>
          </div>

          <div className="rounded-2xl border border-[#E5E2DA] bg-white p-5">
            <p className="text-sm text-[#738093]">Tipos de perfume</p>
            <p className="mt-2 text-3xl font-bold text-[#14243A]">3</p>
            <p className="mt-1 text-xs text-[#738093]">
              Designer · Árabe · Niche
            </p>
          </div>
        </section>

        <section className="mb-6 rounded-2xl border border-[#E5E2DA] bg-white p-5 sm:p-6">
          <div className="mb-4">
            <h2 className="text-lg font-semibold text-[#14243A]">
              Buscar y filtrar
            </h2>
            <p className="mt-1 text-sm text-[#738093]">
              Encuentra productos por nombre, marca, tipo o familia olfativa.
            </p>
          </div>

          <form
            onSubmit={(event) => {
              event.preventDefault();
              cargarProductos();
            }}
            className="grid grid-cols-1 gap-4 lg:grid-cols-4"
          >
            <div className="lg:col-span-2">
              <label
                htmlFor="busqueda"
                className="mb-2 block text-sm font-medium text-[#263445]"
              >
                Nombre o marca
              </label>
              <input
                id="busqueda"
                value={busqueda}
                onChange={(event) => setBusqueda(event.target.value)}
                placeholder="Ej. Dior Sauvage..."
                className="w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 py-3 text-sm outline-none transition focus:border-[#B7A276] focus:ring-2 focus:ring-[#B7A276]/20"
              />
            </div>

            <div>
              <label
                htmlFor="tipoFiltro"
                className="mb-2 block text-sm font-medium text-[#263445]"
              >
                Tipo de perfume
              </label>
              <select
                id="tipoFiltro"
                value={tipoFiltro}
                onChange={(event) => setTipoFiltro(event.target.value)}
                className="w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
              >
                <option value="">Todos los tipos</option>
                {tiposPerfume.map((tipo) => (
                  <option key={tipo.value} value={tipo.value}>
                    {tipo.label}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label
                htmlFor="familiaFiltro"
                className="mb-2 block text-sm font-medium text-[#263445]"
              >
                Familia olfativa
              </label>
              <select
                id="familiaFiltro"
                value={familiaFiltro}
                onChange={(event) => setFamiliaFiltro(event.target.value)}
                className="w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
              >
                <option value="">Todas las familias</option>
                {familias.map((familia) => (
                  <option key={familia} value={familia}>
                    {familia}
                  </option>
                ))}
              </select>
            </div>

            <div className="flex flex-wrap gap-3 lg:col-span-4">
              <button
                type="submit"
                className="rounded-xl bg-[#233D5B] px-5 py-3 text-sm font-semibold text-white transition hover:bg-[#14243A]"
              >
                Aplicar filtros
              </button>

              <button
                type="button"
                onClick={() => {
                  setBusqueda("");
                  setTipoFiltro("");
                  setFamiliaFiltro("");
                }}
                className="rounded-xl border border-[#E5E2DA] px-5 py-3 text-sm font-semibold text-[#526174] transition hover:bg-[#F4F2ED]"
              >
                Limpiar filtros
              </button>
            </div>
          </form>
        </section>

        <section className="rounded-2xl border border-[#E5E2DA] bg-white p-5 sm:p-6">
          <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
            <div>
              <h2 className="text-lg font-semibold text-[#14243A]">
                Productos registrados
              </h2>
              <p className="mt-1 text-sm text-[#738093]">
                {productos.length} resultado(s)
              </p>
            </div>

            <button
              type="button"
              onClick={cargarProductos}
              className="rounded-lg border border-[#E5E2DA] px-3 py-2 text-sm text-[#526174] transition hover:bg-[#F4F2ED]"
            >
              ↻ Actualizar
            </button>
          </div>

          {cargando ? (
            <div className="py-16 text-center">
              <div className="mx-auto mb-3 h-8 w-8 animate-spin rounded-full border-4 border-[#E5E2DA] border-t-[#B7A276]" />
              <p className="text-sm text-[#738093]">
                Cargando catálogo...
              </p>
            </div>
          ) : error ? (
            <div className="rounded-xl border border-red-200 bg-red-50 p-5 text-sm text-red-700">
              {error}
              <button
                type="button"
                onClick={cargarProductos}
                className="ml-3 font-semibold underline"
              >
                Reintentar
              </button>
            </div>
          ) : productos.length === 0 ? (
            <div className="rounded-2xl border border-dashed border-[#D8D5CD] bg-[#FAFAF8] px-6 py-16 text-center">
              <div className="mb-4 text-4xl" aria-hidden="true">
                ◇
              </div>
              <h3 className="text-lg font-semibold text-[#14243A]">
                No hay perfumes registrados
              </h3>
              <p className="mx-auto mt-2 max-w-md text-sm leading-6 text-[#738093]">
                Comienza agregando perfumes a tu catálogo para organizar sus
                características, notas y presentaciones.
              </p>
              <button
                type="button"
                onClick={abrirFormularioNuevo}
                className="mt-5 rounded-xl bg-[#14243A] px-5 py-3 text-sm font-semibold text-white transition hover:bg-[#233D5B]"
              >
                Registrar primer perfume
              </button>
            </div>
          ) : (
            <div className="grid grid-cols-1 gap-4 xl:grid-cols-2">
              {productos.map((producto) => (
                <article
                  key={producto.id}
                  className="rounded-2xl border border-[#E5E2DA] bg-[#FAFAF8] p-5 transition hover:border-[#B7A276]/60"
                >
                  <div className="flex flex-col justify-between gap-4 sm:flex-row">
                    <div className="min-w-0">
                      <p className="text-xs font-bold uppercase tracking-[0.16em] text-[#B7A276]">
                        {producto.marca}
                      </p>
                      <h3 className="mt-1 text-xl font-bold text-[#14243A]">
                        {producto.nombre}
                      </h3>

                      <div className="mt-3 flex flex-wrap gap-2">
                        <span className="rounded-full bg-[#14243A] px-3 py-1 text-xs font-medium text-white">
                          {producto.tipo === "Arabe"
                            ? "Árabe"
                            : producto.tipo}
                        </span>

                        <span className="rounded-full border border-[#E5E2DA] bg-white px-3 py-1 text-xs font-medium text-[#526174]">
                          {producto.concentracion}
                        </span>

                        {producto.familiaOlfativa && (
                          <span className="rounded-full border border-[#B7A276]/40 bg-[#B7A276]/10 px-3 py-1 text-xs font-medium text-[#826B43]">
                            {producto.familiaOlfativa}
                          </span>
                        )}

                        {!producto.activo && (
                          <span className="rounded-full bg-gray-200 px-3 py-1 text-xs font-medium text-gray-600">
                            Inactivo
                          </span>
                        )}
                      </div>
                    </div>

                    <button
                      type="button"
                      onClick={() => abrirFormularioEditar(producto)}
                      className="shrink-0 rounded-xl border border-[#E5E2DA] bg-white px-4 py-2 text-sm font-semibold text-[#233D5B] transition hover:border-[#B7A276] hover:text-[#14243A]"
                    >
                      Editar
                    </button>
                  </div>

                  {producto.descripcion && (
                    <p className="mt-4 text-sm leading-6 text-[#657184]">
                      {producto.descripcion}
                    </p>
                  )}

                  <div className="mt-5 border-t border-[#E5E2DA] pt-4">
                    <p className="mb-3 text-xs font-bold uppercase tracking-[0.12em] text-[#526174]">
                      Notas olfativas
                    </p>

                    {producto.notasOlfativas?.length ? (
                      <div className="grid grid-cols-1 gap-3 sm:grid-cols-3">
                        {etapasNota.map((etapa) => {
                          const notas = producto.notasOlfativas.filter(
                            (nota) => nota.etapa === etapa.value,
                          );

                          return (
                            <div key={etapa.value}>
                              <p className="mb-1 text-xs font-semibold text-[#B7A276]">
                                {etapa.label}
                              </p>
                              <p className="text-sm text-[#526174]">
                                {notas.length
                                  ? notas.map((nota) => nota.nombre).join(", ")
                                  : "—"}
                              </p>
                            </div>
                          );
                        })}
                      </div>
                    ) : (
                      <p className="text-sm text-[#738093]">
                        Sin notas registradas.
                      </p>
                    )}
                  </div>

                  <div className="mt-5 border-t border-[#E5E2DA] pt-4">
                    <p className="mb-3 text-xs font-bold uppercase tracking-[0.12em] text-[#526174]">
                      Presentaciones y precios
                    </p>

                    <div className="flex flex-col gap-2">
                      {(producto.presentaciones ?? [])
                        .filter((presentacion) => presentacion.activa)
                        .map((presentacion, index) => (
                          <div
                            key={presentacion.id ?? index}
                            className="flex items-center justify-between gap-3 rounded-xl border border-[#E5E2DA] bg-white px-4 py-3"
                          >
                            <div>
                              <p className="text-sm font-semibold text-[#263445]">
                                {presentacion.tipo === "Decant"
                                  ? "Decant"
                                  : "Frasco completo"}
                              </p>
                              <p className="mt-1 text-xs text-[#738093]">
                                {presentacion.volumenMl} ml
                              </p>
                            </div>
                            <p className="text-sm font-bold text-[#14243A]">
                              {formatoPrecio(presentacion.precioVenta)}
                            </p>
                          </div>
                        ))}
                    </div>
                  </div>
                </article>
              ))}
            </div>
          )}
        </section>

        <footer className="mt-8 text-center text-xs text-[#8A93A1]">
          Parfums Manager · Administración de catálogo
        </footer>
      </div>

      {modalAbierto && (
        <div
          className="fixed inset-0 z-50 flex items-start justify-center overflow-y-auto bg-[#14243A]/60 p-3 backdrop-blur-sm sm:p-6"
          role="dialog"
          aria-modal="true"
          aria-labelledby="titulo-formulario"
        >
          <div className="my-4 w-full max-w-4xl overflow-hidden rounded-2xl bg-white shadow-2xl sm:my-8">
            <div className="flex items-center justify-between border-b border-[#E5E2DA] bg-[#14243A] px-5 py-5 sm:px-7">
              <div>
                <p className="text-xs font-bold uppercase tracking-[0.18em] text-[#B7A276]">
                  Gestión de productos
                </p>
                <h2
                  id="titulo-formulario"
                  className="mt-1 text-xl font-bold text-white sm:text-2xl"
                >
                  {productoEditando ? "Editar perfume" : "Registrar perfume"}
                </h2>
              </div>

              <button
                type="button"
                onClick={cerrarFormulario}
                disabled={guardando}
                aria-label="Cerrar formulario"
                className="rounded-lg px-3 py-2 text-xl text-white transition hover:bg-white/10 disabled:opacity-50"
              >
                ×
              </button>
            </div>

            <form onSubmit={guardarProducto}>
              <div className="max-h-[72vh] overflow-y-auto px-5 py-6 sm:px-7">
                {mensaje && (
                  <div
                    role="status"
                    className="mb-5 rounded-xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm font-medium text-emerald-800"
                  >
                    ✓ {mensaje}
                  </div>
                )}

                {error && (
                  <div
                    role="alert"
                    className="mb-5 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
                  >
                    {error}
                  </div>
                )}

                <section>
                  <h3 className="mb-4 text-sm font-bold uppercase tracking-[0.12em] text-[#B7A276]">
                    Información general
                  </h3>

                  <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                    <div>
                      <label className="mb-2 block text-sm font-medium">
                        Marca *
                      </label>
                      <input
                        required
                        maxLength={120}
                        value={formulario.marca}
                        onChange={(event) =>
                          actualizarCampo("marca", event.target.value)
                        }
                        placeholder="Ej. Dior"
                        className="w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
                      />
                    </div>

                    <div>
                      <label className="mb-2 block text-sm font-medium">
                        Nombre del perfume *
                      </label>
                      <input
                        required
                        maxLength={180}
                        value={formulario.nombre}
                        onChange={(event) =>
                          actualizarCampo("nombre", event.target.value)
                        }
                        placeholder="Ej. Sauvage Elixir"
                        className="w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
                      />
                    </div>

                    <div>
                      <label className="mb-2 block text-sm font-medium">
                        Tipo de perfume *
                      </label>
                      <select
                        value={formulario.tipo}
                        onChange={(event) =>
                          actualizarCampo(
                            "tipo",
                            event.target.value as TipoPerfume,
                          )
                        }
                        className="w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
                      >
                        {tiposPerfume.map((tipo) => (
                          <option key={tipo.value} value={tipo.value}>
                            {tipo.label}
                          </option>
                        ))}
                      </select>
                    </div>

                    <div>
                      <label className="mb-2 block text-sm font-medium">
                        Concentración *
                      </label>
                      <input
                        required
                        maxLength={60}
                        value={formulario.concentracion}
                        onChange={(event) =>
                          actualizarCampo("concentracion", event.target.value)
                        }
                        placeholder="Ej. Eau de Parfum"
                        className="w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
                      />
                    </div>

                    <div>
                      <label className="mb-2 block text-sm font-medium">
                        Familia olfativa
                      </label>
                      <input
                        maxLength={100}
                        value={formulario.familiaOlfativa}
                        onChange={(event) =>
                          actualizarCampo(
                            "familiaOlfativa",
                            event.target.value,
                          )
                        }
                        placeholder="Ej. Amaderada, cítrica..."
                        className="w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
                      />
                      <p className="mt-1 text-xs text-[#738093]">
                        Puedes combinar familias o escribir una personalizada.
                      </p>
                    </div>

                    <div className="sm:col-span-2">
                      <label className="mb-2 block text-sm font-medium">
                        Descripción
                      </label>
                      <textarea
                        maxLength={1500}
                        rows={3}
                        value={formulario.descripcion}
                        onChange={(event) =>
                          actualizarCampo("descripcion", event.target.value)
                        }
                        placeholder="Características, perfil, ocasiones de uso..."
                        className="w-full resize-y rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
                      />
                    </div>
                  </div>
                </section>

                <section className="mt-8 border-t border-[#E5E2DA] pt-6">
                  <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
                    <div>
                      <h3 className="text-sm font-bold uppercase tracking-[0.12em] text-[#B7A276]">
                        Notas olfativas
                      </h3>
                      <p className="mt-1 text-xs text-[#738093]">
                        Organiza las notas por etapa de evolución.
                      </p>
                    </div>

                    <button
                      type="button"
                      onClick={agregarNota}
                      className="rounded-lg border border-[#E5E2DA] px-3 py-2 text-sm font-semibold text-[#233D5B] transition hover:border-[#B7A276]"
                    >
                      + Agregar nota
                    </button>
                  </div>

                  {formulario.notasOlfativas.length === 0 ? (
                    <div className="rounded-xl border border-dashed border-[#E5E2DA] bg-[#FAFAF8] p-5 text-center text-sm text-[#738093]">
                      Aún no hay notas. Puedes agregarlas opcionalmente.
                    </div>
                  ) : (
                    <div className="space-y-3">
                      {formulario.notasOlfativas.map((nota, index) => (
                        <div
                          key={nota.id ?? `nota-${index}`}
                          className="grid grid-cols-1 gap-3 rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] p-4 sm:grid-cols-[1fr_180px_auto] sm:items-end"
                        >
                          <div>
                            <label className="mb-2 block text-sm font-medium">
                              Nombre de la nota
                            </label>
                            <input
                              maxLength={100}
                              value={nota.nombre}
                              onChange={(event) =>
                                modificarNota(
                                  index,
                                  "nombre",
                                  event.target.value,
                                )
                              }
                              placeholder="Ej. Bergamota"
                              className="w-full rounded-xl border border-[#E5E2DA] bg-white px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
                            />
                          </div>

                          <div>
                            <label className="mb-2 block text-sm font-medium">
                              Etapa
                            </label>
                            <select
                              value={nota.etapa}
                              onChange={(event) =>
                                modificarNota(
                                  index,
                                  "etapa",
                                  event.target.value,
                                )
                              }
                              className="w-full rounded-xl border border-[#E5E2DA] bg-white px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
                            >
                              {etapasNota.map((etapa) => (
                                <option
                                  key={etapa.value}
                                  value={etapa.value}
                                >
                                  {etapa.label}
                                </option>
                              ))}
                            </select>
                          </div>

                          <button
                            type="button"
                            onClick={() => eliminarNota(index)}
                            className="rounded-lg px-3 py-2 text-sm font-medium text-red-600 transition hover:bg-red-50"
                          >
                            Eliminar
                          </button>
                        </div>
                      ))}
                    </div>
                  )}
                </section>

                <section className="mt-8 border-t border-[#E5E2DA] pt-6">
                  <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
                    <div>
                      <h3 className="text-sm font-bold uppercase tracking-[0.12em] text-[#B7A276]">
                        Presentaciones
                      </h3>
                      <p className="mt-1 text-xs text-[#738093]">
                        Define formatos y precios de venta.
                      </p>
                    </div>

                    <button
                      type="button"
                      onClick={agregarPresentacion}
                      className="rounded-lg border border-[#E5E2DA] px-3 py-2 text-sm font-semibold text-[#233D5B] transition hover:border-[#B7A276]"
                    >
                      + Agregar presentación
                    </button>
                  </div>

                  <div className="space-y-3">
                    {formulario.presentaciones.map(
                      (presentacion, index) => (
                        <div
                          key={presentacion.id ?? `presentacion-${index}`}
                          className={`rounded-xl border p-4 ${
                            presentacion.activa
                              ? "border-[#E5E2DA] bg-[#FAFAF8]"
                              : "border-gray-200 bg-gray-100 opacity-70"
                          }`}
                        >
                          <div className="grid grid-cols-1 gap-3 sm:grid-cols-3">
                            <div>
                              <label className="mb-2 block text-sm font-medium">
                                Formato
                              </label>
                              <select
                                value={presentacion.tipo}
                                disabled={!presentacion.activa}
                                onChange={(event) =>
                                  modificarPresentacion(
                                    index,
                                    "tipo",
                                    event.target.value,
                                  )
                                }
                                className="w-full rounded-xl border border-[#E5E2DA] bg-white px-4 py-3 text-sm outline-none focus:border-[#B7A276]"
                              >
                                <option value="FrascoCompleto">
                                  Frasco completo
                                </option>
                                <option value="Decant">Decant</option>
                              </select>
                            </div>

                            <div>
                              <label className="mb-2 block text-sm font-medium">
                                Volumen (ml)
                              </label>
                              <input
                                type="number"
                                min="0.01"
                                step="0.01"
                                disabled={!presentacion.activa}
                                value={presentacion.volumenMl}
                                onChange={(event) =>
                                  modificarPresentacion(
                                    index,
                                    "volumenMl",
                                    Number(event.target.value),
                                  )
                                }
                                className="w-full rounded-xl border border-[#E5E2DA] bg-white px-4 py-3 text-sm outline-none focus:border-[#B7A276] disabled:opacity-50"
                              />
                            </div>

                            <div>
                              <label className="mb-2 block text-sm font-medium">
                                Precio (COP)
                              </label>
                              <input
                                type="text"
                                inputMode="numeric"
                                disabled={!presentacion.activa}
                                value={
                                  preciosTexto[index] ??
                                  presentacion.precioVenta.toString()
                                }
                                onChange={(event) =>
                                  actualizarPrecioTexto(
                                    index,
                                    event.target.value.replace(/[^\d.,]/g, ""),
                                  )
                                }
                                placeholder="Ej. 350000"
                                className="w-full rounded-xl border border-[#E5E2DA] bg-white px-4 py-3 text-sm outline-none focus:border-[#B7A276] disabled:opacity-50"
                              />
                              <p className="mt-1 text-xs text-[#738093]">
                                Puedes escribir el precio con o sin separador
                                de miles (ej. 350.000).
                              </p>
                            </div>
                          </div>

                          <div className="mt-3 flex justify-end">
                            {presentacion.activa ? (
                              <button
                                type="button"
                                onClick={() =>
                                  eliminarPresentacion(index)
                                }
                                disabled={
                                  formulario.presentaciones.filter(
                                    (item) => item.activa,
                                  ).length <= 1
                                }
                                className="rounded-lg px-3 py-2 text-sm font-medium text-red-600 transition hover:bg-red-50 disabled:cursor-not-allowed disabled:opacity-40"
                              >
                                Desactivar presentación
                              </button>
                            ) : (
                              <span className="text-xs text-[#738093]">
                                Presentación desactivada
                              </span>
                            )}
                          </div>
                        </div>
                      ),
                    )}
                  </div>
                </section>
              </div>

              <div className="flex flex-col-reverse gap-3 border-t border-[#E5E2DA] bg-[#FAFAF8] px-5 py-4 sm:flex-row sm:justify-end sm:px-7">
                <button
                  type="button"
                  onClick={cerrarFormulario}
                  disabled={guardando}
                  className="rounded-xl border border-[#E5E2DA] bg-white px-5 py-3 text-sm font-semibold text-[#526174] transition hover:bg-[#F4F2ED] disabled:opacity-50"
                >
                  Cancelar
                </button>

                <button
                  type="submit"
                  disabled={guardando}
                  className="rounded-xl bg-[#14243A] px-5 py-3 text-sm font-semibold text-white transition hover:bg-[#233D5B] disabled:cursor-not-allowed disabled:opacity-60"
                >
                  {guardando
                    ? "Guardando..."
                    : productoEditando
                      ? "Guardar cambios"
                      : "Registrar perfume"}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </main>
  );
}
