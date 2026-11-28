
import { verificarSesion } from "@/app/lib/dal";
import CerrarSesionButton from "./cerrar-sesion-button";
import PerfumeriasPanel from "./perfumerias-panel";

export const instant = false;

const modulos = [
  {
    numero: "01",
    nombre: "Catálogo de productos",
    descripcion:
      "Organiza tus perfumes en un catálogo centralizado. Consulta marcas, categorías, notas olfativas, concentraciones y presentaciones.",
    icono: "◇",
  },
  {
    numero: "02",
    nombre: "Inventario",
    descripcion:
      "Mantén el control de las existencias de tu negocio, las cantidades disponibles, los frascos abiertos y la preparación de decants.",
    icono: "▤",
  },
  {
    numero: "03",
    nombre: "Ventas",
    descripcion:
      "Registra las operaciones de tu perfumería, administra descuentos y consulta el historial de ventas de tu negocio.",
    icono: "↗",
  },
  {
    numero: "04",
    nombre: "Pedidos",
    descripcion:
      "Centraliza los pedidos de tus clientes y facilita la organización de entregas y el seguimiento de los domicilios.",
    icono: "◷",
  },
];

export default async function DashboardPage() {
  const usuario = await verificarSesion();

  const primerNombre = usuario.nombreCompleto.trim().split(" ")[0];

  return (
    <main className="min-h-screen bg-[#F4F2ED] text-[#263445]">
      <div className="flex min-h-screen">
        {/* Navegación lateral */}
        <aside className="hidden w-72 shrink-0 flex-col border-r border-[#E5E2DA] bg-white px-7 py-8 lg:flex">
          <div className="mb-12">
            <div className="mb-5 flex h-14 w-14 items-center justify-center rounded-2xl bg-[#14243A] text-2xl font-light text-[#B7A276] shadow-md shadow-[#14243A]/10">
              P
            </div>

            <p className="text-xs font-bold tracking-[0.25em] text-[#14243A]">
              PARFUMS MANAGER
            </p>

            <p className="mt-2 text-xs text-[#8490A0]">
              Gestión de perfumerías
            </p>

            <div className="mt-5 h-px w-14 bg-[#B7A276]" />
          </div>

          <p className="mb-4 text-[10px] font-bold uppercase tracking-[0.2em] text-[#9AA4B0]">
            Menú principal
          </p>

          <div className="rounded-xl border border-[#E5E2DA] bg-[#F4F2ED] px-4 py-3 text-sm font-semibold text-[#14243A]">
            <span className="mr-3 text-[#B7A276]">⌂</span>
            Inicio
          </div>

          <div className="mt-auto">
            <div className="mb-5 rounded-2xl border border-[#E5E2DA] bg-[#F9F8F5] p-4">
              <div className="mb-3 flex h-8 w-8 items-center justify-center rounded-lg bg-[#14243A] text-sm text-[#B7A276]">
                P
              </div>

              <p className="text-xs font-semibold text-[#14243A]">
                Tu espacio de trabajo
              </p>

              <p className="mt-2 text-xs leading-5 text-[#8490A0]">
                Administra tus perfumerías desde un solo lugar.
              </p>
            </div>

            <CerrarSesionButton />
          </div>
        </aside>

        {/* Contenido principal */}
        <section className="min-w-0 flex-1 px-5 py-7 sm:px-8 lg:px-12 lg:py-10">
          {/* Encabezado */}
          <header className="mb-10 flex items-center justify-between gap-4">
            <div className="flex items-center gap-3 lg:hidden">
              <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-[#14243A] text-xl font-light text-[#B7A276]">
                P
              </div>

              <div>
                <p className="text-xs font-bold tracking-[0.15em] text-[#14243A]">
                  PARFUMS MANAGER
                </p>

                <p className="text-[11px] text-[#8490A0]">
                  Gestión de perfumerías
                </p>
              </div>
            </div>

            <div className="hidden lg:block">
              <p className="text-xs font-semibold uppercase tracking-[0.18em] text-[#B7A276]">
                Panel de administración
              </p>

              <p className="mt-2 text-sm text-[#8490A0]">
                Gestiona tu negocio de manera sencilla.
              </p>
            </div>

            <div className="ml-auto flex h-12 w-12 items-center justify-center rounded-full border border-[#E5E2DA] bg-white text-sm font-semibold text-[#14243A] shadow-sm">
              {primerNombre.charAt(0).toUpperCase()}
            </div>
          </header>

          {/* Bienvenida */}
          <div className="mb-10">
            <p className="mb-3 text-sm font-medium text-[#B7A276]">
              Bienvenido de nuevo
            </p>

            <h1 className="text-3xl font-semibold tracking-tight text-[#14243A] sm:text-4xl">
              Hola, {primerNombre}.
            </h1>

            <p className="mt-4 max-w-2xl text-sm leading-7 text-[#8490A0]">
              Este es el espacio desde donde podrás administrar los productos,
              el inventario, las ventas y los pedidos de tus perfumerías.
            </p>
          </div>

          {/* Banner principal */}
          <section className="relative mb-10 overflow-hidden rounded-[28px] bg-[#14243A] p-7 text-white shadow-xl shadow-[#14243A]/10 sm:p-10">
            <div className="pointer-events-none absolute -right-20 -top-24 h-72 w-72 rounded-full border border-[#B7A276]/20" />

            <div className="pointer-events-none absolute -right-10 -top-14 h-56 w-56 rounded-full border border-[#B7A276]/15" />

            <div className="pointer-events-none absolute bottom-0 right-0 h-40 w-40 bg-[radial-gradient(circle,rgba(183,162,118,0.12),transparent_70%)]" />

            <div className="relative">
              <div className="mb-5 flex items-center gap-3">
                <span className="h-px w-10 bg-[#B7A276]" />

                <p className="text-xs font-semibold uppercase tracking-[0.2em] text-[#B7A276]">
                  Tu negocio, en un solo lugar
                </p>
              </div>

              <h2 className="max-w-xl text-2xl font-light leading-snug tracking-tight sm:text-3xl">
                La esencia de tu negocio merece una gestión extraordinaria.
              </h2>

              <p className="mt-5 max-w-xl text-sm leading-7 text-white/65">
                Organiza tus operaciones y mantén el control de cada detalle
                de tus perfumerías.
              </p>

              <div className="mt-8 flex items-center gap-3">
                <div className="flex h-10 w-10 items-center justify-center rounded-xl border border-[#B7A276]/30 bg-white/5 text-lg text-[#B7A276]">
                  P
                </div>

                <p className="text-xs tracking-wide text-white/50">
                  PARFUMS MANAGER
                </p>
              </div>
            </div>
          </section>

          {/* Panel de perfumerías */}
          <section className="mb-12">
            <PerfumeriasPanel />
          </section>

          {/* Módulos informativos */}
          <section>
            <div className="mb-6">
              <div className="mb-3 flex items-center gap-3">
                <span className="h-px w-8 bg-[#B7A276]" />

                <p className="text-xs font-semibold uppercase tracking-[0.18em] text-[#B7A276]">
                  Plataforma
                </p>
              </div>

              <h2 className="text-xl font-semibold text-[#14243A]">
                Módulos de gestión
              </h2>

              <p className="mt-2 text-sm leading-6 text-[#8490A0]">
                Conoce las herramientas que reúnen las principales operaciones
                de tu perfumería.
              </p>
            </div>

            <div className="grid gap-5 sm:grid-cols-2">
              {modulos.map((modulo) => (
                <article
                  key={modulo.numero}
                  className="rounded-2xl border border-[#E5E2DA] bg-white p-6 transition duration-200 hover:-translate-y-1 hover:border-[#B7A276]/50 hover:shadow-lg hover:shadow-[#14243A]/5"
                >
                  <div className="mb-5 flex items-center justify-between">
                    <span className="flex h-12 w-12 items-center justify-center rounded-xl border border-[#E5E2DA] bg-[#F4F2ED] text-xl text-[#14243A]">
                      {modulo.icono}
                    </span>

                    <span className="text-xs font-medium tracking-widest text-[#B7A276]">
                      {modulo.numero}
                    </span>
                  </div>

                  <h3 className="text-base font-semibold text-[#14243A]">
                    {modulo.nombre}
                  </h3>

                  <p className="mt-3 text-sm leading-6 text-[#8490A0]">
                    {modulo.descripcion}
                  </p>
                </article>
              ))}
            </div>
          </section>

          {/* Footer */}
          <footer className="mt-12 border-t border-[#E5E2DA] pt-6">
            <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">
              <div>
                <p className="text-sm font-semibold text-[#14243A]">
                  {usuario.nombreCompleto}
                </p>

                <p className="mt-2 text-xs text-[#8490A0]">
                  {usuario.correo}
                </p>
              </div>

              <p className="text-xs text-[#9AA4B0]">
                Parfums Manager
                <span className="mx-2 text-[#B7A276]">·</span>
                Gestión inteligente para perfumerías.
              </p>
            </div>

            <div className="mt-5 lg:hidden">
              <CerrarSesionButton />
            </div>
          </footer>
        </section>
      </div>
    </main>
  );
}
