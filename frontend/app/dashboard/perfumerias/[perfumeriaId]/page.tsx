
import { verificarSesion } from "@/app/lib/dal";
import Link from "next/link";

export const instant = false;

type PageProps = {
  params: Promise<{
    perfumeriaId: string;
  }>;
};

export default async function PerfumeriaWorkspacePage({
  params,
}: PageProps) {
  await verificarSesion();

  const { perfumeriaId } = await params;

  const modulos = [
    {
      numero: "01",
      nombre: "Catálogo de productos",
      descripcion:
        "Administra tus perfumes, consulta sus características y organiza tu catálogo.",
      icono: "◇",
      href: `/dashboard/perfumerias/${perfumeriaId}/catalogo`,
    },
    {
      numero: "02",
      nombre: "Inventario",
      descripcion:
        "Controla existencias, botellas, cantidades disponibles y decants.",
      icono: "▤",
      href: `/dashboard/perfumerias/${perfumeriaId}/inventario`,
    },
    {
      numero: "03",
      nombre: "Ventas",
      descripcion:
        "Registra ventas y consulta el historial de movimientos de tu negocio.",
      icono: "↗",
      href: `/dashboard/perfumerias/${perfumeriaId}/ventas`,
    },
    {
      numero: "04",
      nombre: "Pedidos",
      descripcion:
        "Administra los pedidos de tus clientes, organiza las entregas y consulta el seguimiento de cada envío.",
      icono: "◷",
      href: `/dashboard/perfumerias/${perfumeriaId}/pedidos`,
    },
  ];

  return (
    <main className="min-h-screen bg-[#F4F2ED] text-[#263445]">
      <div className="mx-auto max-w-7xl px-5 py-8 sm:px-8 lg:px-12 lg:py-10">
        {/* Navegación */}
        <Link
          href="/dashboard"
          className="inline-flex items-center gap-3 text-sm font-medium text-[#233D5B] transition hover:text-[#B7A276]"
        >
          <span className="flex h-9 w-9 items-center justify-center rounded-xl border border-[#E5E2DA] bg-white text-lg transition hover:border-[#B7A276]/50">
            ←
          </span>
          Volver a mis perfumerías
        </Link>

        {/* Encabezado */}
        <section className="mt-10">
          <div className="mb-4 flex items-center gap-3">
            <span className="h-px w-9 bg-[#B7A276]" />
            <p className="text-xs font-semibold uppercase tracking-[0.2em] text-[#B7A276]">
              Espacio de trabajo
            </p>
          </div>

          <h1 className="text-3xl font-semibold tracking-tight text-[#14243A] sm:text-4xl">
            Gestiona tu perfumería
          </h1>

          <p className="mt-3 max-w-2xl text-sm leading-7 text-[#8490A0]">
            Organiza las operaciones de tu negocio desde un solo lugar.
            Selecciona el área que deseas administrar.
          </p>
        </section>

        {/* Módulos */}
        <section className="mt-10">
          <div className="mb-6">
            <h2 className="text-lg font-semibold text-[#14243A]">
              Áreas de gestión
            </h2>
            <p className="mt-1 text-sm text-[#8490A0]">
              Accede a las herramientas de tu perfumería.
            </p>
          </div>

          <div className="grid gap-5 sm:grid-cols-2">
            {modulos.map((modulo) => (
              <Link
                key={modulo.numero}
                href={modulo.href}
                className="group block rounded-2xl border border-[#E5E2DA] bg-white p-6 transition duration-200 hover:-translate-y-1 hover:border-[#B7A276]/50 hover:shadow-lg hover:shadow-[#14243A]/5 focus:outline-none focus:ring-2 focus:ring-[#B7A276] focus:ring-offset-2"
              >
                <div className="flex items-start justify-between gap-4">
                  <div className="flex h-14 w-14 items-center justify-center rounded-2xl border border-[#B7A276]/25 bg-[#F4F2ED] text-2xl text-[#B7A276] transition group-hover:bg-[#14243A] group-hover:text-[#D8C59E]">
                    {modulo.icono}
                  </div>

                  <span className="text-xs font-semibold tracking-widest text-[#B7A276]">
                    {modulo.numero}
                  </span>
                </div>

                <h3 className="mt-6 text-lg font-semibold text-[#14243A]">
                  {modulo.nombre}
                </h3>

                <p className="mt-2 min-h-12 text-sm leading-6 text-[#8490A0]">
                  {modulo.descripcion}
                </p>

                <div className="mt-6 flex items-center justify-between border-t border-[#E5E2DA] pt-4">
                  <span className="text-sm font-semibold text-[#233D5B] transition group-hover:text-[#B7A276]">
                    Ingresar al módulo
                  </span>

                  <span className="text-lg text-[#B7A276] transition group-hover:translate-x-1">
                    →
                  </span>
                </div>
              </Link>
            ))}
          </div>
        </section>

        {/* Footer */}
        <footer className="mt-12 border-t border-[#E5E2DA] pt-6">
          <div className="flex flex-col justify-between gap-3 sm:flex-row sm:items-center">
            <p className="text-xs text-[#8490A0]">
              Parfums Manager
              <span className="mx-2 text-[#B7A276]">·</span>
              Gestión inteligente para perfumerías.
            </p>

            <p className="text-xs text-[#9AA4B0]">
              Espacio de gestión
            </p>
          </div>
        </footer>
      </div>
    </main>
  );
}
