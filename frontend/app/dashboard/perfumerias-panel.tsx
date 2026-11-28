
"use client";

import { useCallback, useEffect, useState } from "react";
import { useRouter } from "next/navigation";

type Perfumeria = {
  id: string;
  nombreComercial: string;
  slug: string;
  rol: string;
  esPropietario: boolean;
  estado: string;
  fechaIngreso: string;
};

type ErrorApi = {
  mensaje?: string;
};

function generarSlug(nombre: string) {
  return nombre
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .toLowerCase()
    .trim()
    .replace(/[^a-z0-9]+/g, "-")
    .replace(/^-+|-+$/g, "");
}

export default function PerfumeriasPanel() {
  const router = useRouter();

  const [perfumerias, setPerfumerias] = useState<Perfumeria[]>([]);
  const [nombreComercial, setNombreComercial] = useState("");
  const [slug, setSlug] = useState("");
  const [slugEditado, setSlugEditado] = useState(false);

  const [cargando, setCargando] = useState(true);
  const [creando, setCreando] = useState(false);
  const [error, setError] = useState("");
  const [mensaje, setMensaje] = useState("");

  // Ocultar automáticamente el mensaje de éxito después de 4 segundos.
  useEffect(() => {
    if (!mensaje) return;

    const temporizador = window.setTimeout(() => {
      setMensaje("");
    }, 4000);

    return () => window.clearTimeout(temporizador);
  }, [mensaje]);

  const cargarPerfumerias = useCallback(async () => {
    setError("");

    try {
      const response = await fetch("/api/perfumerias", {
        method: "GET",
        cache: "no-store",
      });

      const data = await response.json();

      if (!response.ok) {
        const errorApi = data as ErrorApi;
        throw new Error(
          errorApi.mensaje ?? "No fue posible consultar las perfumerías.",
        );
      }

      if (!Array.isArray(data)) {
        throw new Error("La respuesta del servidor no es válida.");
      }

      setPerfumerias(data as Perfumeria[]);
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "Ocurrió un error al consultar las perfumerías.",
      );
    } finally {
      setCargando(false);
    }
  }, []);

  useEffect(() => {
    void cargarPerfumerias();
  }, [cargarPerfumerias]);

  function cambiarNombre(nombre: string) {
    setNombreComercial(nombre);

    if (!slugEditado) {
      setSlug(generarSlug(nombre));
    }
  }

  function cambiarSlug(valor: string) {
    setSlugEditado(true);
    setSlug(generarSlug(valor));
  }

  async function crearPerfumeria(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();

    setError("");
    setMensaje("");

    const nombre = nombreComercial.trim();
    const identificador = slug.trim();

    if (nombre.length < 2) {
      setError("El nombre comercial debe tener al menos 2 caracteres.");
      return;
    }

    if (identificador.length < 2) {
      setError("El identificador debe tener al menos 2 caracteres.");
      return;
    }

    setCreando(true);

    try {
      const response = await fetch("/api/perfumerias", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({
          nombreComercial: nombre,
          slug: identificador,
        }),
      });

      const data = await response.json();

      if (!response.ok) {
        const errorApi = data as ErrorApi;

        throw new Error(
          errorApi.mensaje ?? "No fue posible crear la perfumería.",
        );
      }

      setNombreComercial("");
      setSlug("");
      setSlugEditado(false);
      setMensaje("¡Tu perfumería fue creada exitosamente!");

      await cargarPerfumerias();
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "Ocurrió un error al crear la perfumería.",
      );
    } finally {
      setCreando(false);
    }
  }

  return (
    <section className="space-y-8">
      {/* Encabezado */}
      <div>
        <div className="mb-3 flex items-center gap-3">
          <span className="h-px w-9 bg-[#B7A276]" />
          <p className="text-xs font-semibold uppercase tracking-[0.2em] text-[#B7A276]">
            Administración de negocios
          </p>
        </div>

        <h2 className="text-2xl font-semibold tracking-tight text-[#14243A] sm:text-3xl">
          Mis perfumerías
        </h2>

        <p className="mt-3 max-w-2xl text-sm leading-7 text-[#8490A0]">
          Administra tus negocios y accede a sus espacios de trabajo desde un
          solo lugar.
        </p>
      </div>

      <div className="grid items-start gap-6 lg:grid-cols-[0.9fr_1.1fr]">
        {/* Crear perfumería */}
        <div className="overflow-hidden rounded-[24px] border border-[#E5E2DA] bg-white shadow-sm">
          <div className="border-b border-[#E5E2DA] px-6 py-6 sm:px-7">
            <div className="mb-5 flex h-12 w-12 items-center justify-center rounded-2xl border border-[#B7A276]/30 bg-[#F4F2ED] text-2xl text-[#B7A276]">
              +
            </div>

            <h3 className="text-lg font-semibold text-[#14243A]">
              Crear perfumería
            </h3>

            <p className="mt-2 text-sm leading-6 text-[#8490A0]">
              Registra tu negocio para comenzar a organizar tus productos,
              inventario y ventas.
            </p>
          </div>

          <form onSubmit={crearPerfumeria} className="space-y-5 p-6 sm:p-7">
            <div>
              <label
                htmlFor="nombreComercial"
                className="mb-2 block text-sm font-semibold text-[#263445]"
              >
                Nombre comercial
              </label>

              <input
                id="nombreComercial"
                type="text"
                maxLength={150}
                required
                value={nombreComercial}
                onChange={(e) => cambiarNombre(e.target.value)}
                placeholder="Ej. Aroma Boutique"
                className="w-full rounded-xl border border-[#E5E2DA] bg-[#FAF9F6] px-4 py-3.5 text-sm text-[#263445] outline-none transition placeholder:text-[#A3AAB3] focus:border-[#B7A276] focus:bg-white focus:ring-2 focus:ring-[#B7A276]/15"
              />
            </div>

            <div>
              <label
                htmlFor="slug"
                className="mb-2 block text-sm font-semibold text-[#263445]"
              >
                Identificador de la perfumería
              </label>

              <div className="flex overflow-hidden rounded-xl border border-[#E5E2DA] bg-[#FAF9F6] transition focus-within:border-[#B7A276] focus-within:ring-2 focus-within:ring-[#B7A276]/15">
                <span className="flex items-center border-r border-[#E5E2DA] px-3 text-sm text-[#9AA4B0]">
                  @
                </span>

                <input
                  id="slug"
                  type="text"
                  maxLength={160}
                  required
                  value={slug}
                  onChange={(e) => cambiarSlug(e.target.value)}
                  placeholder="aroma-boutique"
                  className="min-w-0 flex-1 bg-transparent px-3 py-3.5 text-sm text-[#263445] outline-none placeholder:text-[#A3AAB3]"
                />
              </div>

              <p className="mt-3 text-xs leading-5 text-[#929DAA]">
                Se genera automáticamente a partir del nombre. Puedes
                modificarlo. Usa letras, números y guiones.
              </p>
            </div>

            {error && (
              <div
                role="alert"
                className="rounded-xl border border-red-200 bg-red-50 p-3.5 text-sm leading-5 text-red-700"
              >
                {error}
              </div>
            )}

            {mensaje && (
              <div
                role="status"
                className="rounded-xl border border-emerald-200 bg-emerald-50 p-3.5 text-sm leading-5 text-emerald-800"
              >
                {mensaje}
              </div>
            )}

            <button
              type="submit"
              disabled={creando}
              className="flex w-full items-center justify-center gap-2 rounded-xl bg-[#14243A] px-4 py-3.5 text-sm font-semibold text-white shadow-sm transition hover:bg-[#233D5B] focus:outline-none focus:ring-2 focus:ring-[#B7A276] focus:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-60"
            >
              <span className="text-lg leading-none">+</span>
              {creando ? "Creando perfumería..." : "Crear perfumería"}
            </button>

            <p className="text-center text-xs text-[#A0A8B2]">
              Tu negocio tendrá su propio espacio de gestión.
            </p>
          </form>
        </div>

        {/* Negocios registrados */}
        <div className="overflow-hidden rounded-[24px] border border-[#E5E2DA] bg-white shadow-sm">
          <div className="flex flex-wrap items-center justify-between gap-4 border-b border-[#E5E2DA] px-6 py-6 sm:px-7">
            <div>
              <div className="mb-2 flex items-center gap-2">
                <span className="h-px w-6 bg-[#B7A276]" />
                <p className="text-[10px] font-semibold uppercase tracking-[0.18em] text-[#B7A276]">
                  Tus espacios
                </p>
              </div>

              <h3 className="text-lg font-semibold text-[#14243A]">
                Negocios registrados
              </h3>

              <p className="mt-1 text-xs text-[#929DAA]">
                {perfumerias.length}{" "}
                {perfumerias.length === 1
                  ? "negocio registrado"
                  : "negocios registrados"}
              </p>
            </div>

            <button
              type="button"
              onClick={() => {
                setCargando(true);
                void cargarPerfumerias();
              }}
              disabled={cargando}
              className="inline-flex items-center gap-2 rounded-xl border border-[#E5E2DA] bg-white px-3.5 py-2.5 text-xs font-semibold text-[#233D5B] transition hover:border-[#B7A276]/60 hover:bg-[#F4F2ED] disabled:cursor-not-allowed disabled:opacity-50"
            >
              <span className="text-base">↻</span>
              {cargando ? "Actualizando..." : "Actualizar"}
            </button>
          </div>

          <div className="p-6 sm:p-7">
            {cargando ? (
              <div className="flex flex-col items-center justify-center py-14 text-center">
                <div className="mb-4 h-8 w-8 animate-spin rounded-full border-2 border-[#E5E2DA] border-t-[#B7A276]" />
                <p className="text-sm text-[#8490A0]">
                  Cargando perfumerías...
                </p>
              </div>
            ) : perfumerias.length === 0 ? (
              <div className="rounded-2xl border border-dashed border-[#DCD8CE] bg-[#FAF9F6] px-5 py-12 text-center">
                <div className="mx-auto mb-4 flex h-14 w-14 items-center justify-center rounded-2xl border border-[#E5E2DA] bg-white text-2xl text-[#B7A276]">
                  ◇
                </div>

                <p className="font-semibold text-[#14243A]">
                  Aún no tienes perfumerías registradas.
                </p>

                <p className="mx-auto mt-2 max-w-xs text-sm leading-6 text-[#8490A0]">
                  Crea tu primera perfumería usando el formulario para comenzar
                  a organizar tu negocio.
                </p>
              </div>
            ) : (
              <div className="space-y-4">
                {perfumerias.map((perfumeria) => (
                  <article
                    key={perfumeria.id}
                    className="group rounded-2xl border border-[#E5E2DA] bg-[#FAF9F6] p-5 transition duration-200 hover:border-[#B7A276]/60 hover:bg-white hover:shadow-md hover:shadow-[#14243A]/5 sm:p-6"
                  >
                    <div className="flex flex-wrap items-start justify-between gap-4">
                      <div className="flex min-w-0 items-start gap-3">
                        <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-xl border border-[#B7A276]/25 bg-white text-lg font-semibold text-[#B7A276]">
                          {perfumeria.nombreComercial.charAt(0).toUpperCase()}
                        </div>

                        <div className="min-w-0 pt-0.5">
                          <h4 className="break-words font-semibold text-[#14243A]">
                            {perfumeria.nombreComercial}
                          </h4>

                          <p className="mt-1 break-all text-sm text-[#8490A0]">
                            @{perfumeria.slug}
                          </p>
                        </div>
                      </div>

                      <span className="shrink-0 rounded-full border border-[#B7A276]/30 bg-[#B7A276]/10 px-3 py-1.5 text-[11px] font-semibold text-[#8C754D]">
                        {perfumeria.esPropietario
                          ? "Propietario"
                          : perfumeria.rol}
                      </span>
                    </div>

                    <div className="mt-5 grid gap-3 sm:grid-cols-2">
                      <div className="rounded-xl border border-[#E5E2DA] bg-white px-3.5 py-3">
                        <p className="text-[10px] font-semibold uppercase tracking-wider text-[#A0A8B2]">
                          Estado
                        </p>

                        <div className="mt-1.5 flex items-center gap-2">
                          <span
                            className={`h-2 w-2 rounded-full ${
                              perfumeria.estado.toLowerCase() === "activa"
                                ? "bg-emerald-500"
                                : "bg-[#B7A276]"
                            }`}
                          />

                          <p className="text-sm font-medium text-[#263445]">
                            {perfumeria.estado}
                          </p>
                        </div>
                      </div>

                      <div className="rounded-xl border border-[#E5E2DA] bg-white px-3.5 py-3">
                        <p className="text-[10px] font-semibold uppercase tracking-wider text-[#A0A8B2]">
                          Acceso
                        </p>

                        <p className="mt-1.5 text-sm font-medium text-[#263445]">
                          {perfumeria.esPropietario
                            ? "Propietario del negocio"
                            : `Rol: ${perfumeria.rol}`}
                        </p>
                      </div>
                    </div>

                    <div className="mt-4 flex flex-wrap items-center justify-between gap-3">
                      <p className="text-xs text-[#929DAA]">
                        Miembro desde:{" "}
                        <span className="font-medium text-[#657386]">
                          {new Date(perfumeria.fechaIngreso).toLocaleDateString(
                            "es-CO",
                          )}
                        </span>
                      </p>

                      <span className="text-xs text-[#B7A276]">
                        Espacio de trabajo
                      </span>
                    </div>

                    <button
                      type="button"
                      onClick={() =>
                        router.push(
                          `/dashboard/perfumerias/${perfumeria.id}`,
                        )
                      }
                      className="mt-5 flex w-full items-center justify-center gap-2 rounded-xl bg-[#14243A] px-4 py-3.5 text-sm font-semibold text-white transition hover:bg-[#233D5B] focus:outline-none focus:ring-2 focus:ring-[#B7A276] focus:ring-offset-2"
                    >
                      Entrar al negocio
                      <span className="text-base text-[#D8C59E]">→</span>
                    </button>
                  </article>
                ))}
              </div>
            )}
          </div>
        </div>
      </div>
    </section>
  );
}
