
"use client";

import { useState, type FormEvent } from "react";
import { useRouter } from "next/navigation";

type AuthResponse = {
  usuarioId?: string;
  nombreCompleto?: string;
  correo?: string;
  mensaje?: string;
};

export default function Home() {
  const router = useRouter();

  const [modoRegistro, setModoRegistro] = useState(false);
  const [nombreCompleto, setNombreCompleto] = useState("");
  const [correo, setCorreo] = useState("");
  const [password, setPassword] = useState("");
  const [mostrarPassword, setMostrarPassword] = useState(false);
  const [cargando, setCargando] = useState(false);
  const [error, setError] = useState("");

  const passwordValida =
    password.length >= 8 && /[a-z]/.test(password) && /\d/.test(password);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");

    if (modoRegistro && !nombreCompleto.trim()) {
      setError("Ingresa tu nombre completo.");
      return;
    }

    if (!correo.trim() || !password) {
      setError("Ingresa tu correo y contraseña.");
      return;
    }

    if (modoRegistro && !passwordValida) {
      setError(
        "La contraseña debe tener al menos 8 caracteres, una minúscula y un número.",
      );
      return;
    }

    setCargando(true);

    try {
      const response = await fetch(
        modoRegistro ? "/api/auth/registro" : "/api/auth/login",
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify(
            modoRegistro
              ? {
                  NombreCompleto: nombreCompleto.trim(),
                  Correo: correo.trim(),
                  Password: password,
                }
              : {
                  Correo: correo.trim(),
                  Password: password,
                },
          ),
        },
      );

      const result = (await response.json()) as AuthResponse;

      if (!response.ok) {
        setError(
          result.mensaje ??
            (modoRegistro
              ? "No fue posible crear la cuenta."
              : "No fue posible iniciar sesión."),
        );
        return;
      }

      router.push("/dashboard");
      router.refresh();
    } catch {
      setError("No fue posible conectar con el servidor. Inténtalo nuevamente.");
    } finally {
      setCargando(false);
    }
  }

  function cambiarModo(registro: boolean) {
    setModoRegistro(registro);
    setError("");
    setPassword("");
  }

  return (
    <main className="relative flex min-h-screen items-center justify-center overflow-hidden bg-[#F4F2ED] px-5 py-10">
      <div className="pointer-events-none absolute -left-32 -top-32 h-96 w-96 rounded-full bg-[#B7A276]/10 blur-3xl" />
      <div className="pointer-events-none absolute -bottom-40 -right-20 h-96 w-96 rounded-full bg-[#233D5B]/10 blur-3xl" />

      <section className="relative grid w-full max-w-5xl overflow-hidden rounded-[28px] border border-[#E5E2DA] bg-white shadow-[0_25px_80px_rgba(20,36,58,0.12)] md:grid-cols-2">
        {/* Panel de identidad */}
        <div className="relative hidden min-h-[620px] flex-col justify-between overflow-hidden bg-[#14243A] p-12 text-white md:flex">
          <div className="pointer-events-none absolute inset-0 bg-[radial-gradient(circle_at_15%_15%,rgba(183,162,118,0.18),transparent_35%),radial-gradient(circle_at_90%_90%,rgba(255,255,255,0.08),transparent_40%)]" />

          <div className="pointer-events-none absolute right-[-100px] top-[30%] h-80 w-80 rounded-full border border-[#B7A276]/20" />
          <div className="pointer-events-none absolute right-[-60px] top-[35%] h-64 w-64 rounded-full border border-[#B7A276]/15" />

          <div className="relative">
            <div className="mb-5 flex h-14 w-14 items-center justify-center rounded-2xl border border-[#B7A276]/50 bg-white/5 text-2xl font-light text-[#B7A276]">
              P
            </div>

            <p className="text-xs font-semibold tracking-[0.3em] text-white/80">
              PARFUMS MANAGER
            </p>

            <div className="mt-5 h-px w-16 bg-[#B7A276]" />
          </div>

          <div className="relative max-w-sm">
            <p className="mb-5 text-xs font-semibold uppercase tracking-[0.22em] text-[#B7A276]">
              Gestión · Elegancia · Control
            </p>

            <h1 className="text-4xl font-light leading-tight tracking-tight">
              La esencia de tu negocio, bajo control.
            </h1>

            <p className="mt-6 text-sm leading-7 text-white/70">
              Gestiona tus productos, inventario, ventas y pedidos desde un
              solo lugar. Dedica menos tiempo a organizar y más tiempo a crecer.
            </p>
          </div>

          <div className="relative">
            <p className="text-xs tracking-wide text-white/50">
              Gestión inteligente para perfumerías independientes.
            </p>
          </div>
        </div>

        {/* Formulario */}
        <div className="flex flex-col justify-center px-7 py-12 sm:px-12 md:px-14">
          <div className="mb-10 md:hidden">
            <div className="mb-4 flex h-12 w-12 items-center justify-center rounded-2xl bg-[#14243A] text-2xl font-light text-[#B7A276]">
              P
            </div>

            <p className="text-xs font-semibold tracking-[0.25em] text-[#14243A]">
              PARFUMS MANAGER
            </p>

            <div className="mt-4 h-px w-14 bg-[#B7A276]" />
          </div>

          {/* Selector de modo */}
          <div className="mb-8 grid grid-cols-2 rounded-xl bg-[#F4F2ED] p-1">
            <button
              type="button"
              onClick={() => cambiarModo(false)}
              disabled={cargando}
              className={`rounded-lg px-3 py-3 text-sm font-medium transition ${
                !modoRegistro
                  ? "bg-white text-[#14243A] shadow-sm"
                  : "text-[#7C8795] hover:text-[#14243A]"
              }`}
            >
              Iniciar sesión
            </button>

            <button
              type="button"
              onClick={() => cambiarModo(true)}
              disabled={cargando}
              className={`rounded-lg px-3 py-3 text-sm font-medium transition ${
                modoRegistro
                  ? "bg-white text-[#14243A] shadow-sm"
                  : "text-[#7C8795] hover:text-[#14243A]"
              }`}
            >
              Crear cuenta
            </button>
          </div>

          <div className="mb-9">
            <p className="mb-3 text-xs font-semibold uppercase tracking-[0.2em] text-[#B7A276]">
              {modoRegistro ? "Únete a Parfums Manager" : "Bienvenido de nuevo"}
            </p>

            <h2 className="text-3xl font-semibold tracking-tight text-[#14243A]">
              {modoRegistro ? "Crear cuenta" : "Iniciar sesión"}
            </h2>

            <p className="mt-3 text-sm leading-6 text-[#7C8795]">
              {modoRegistro
                ? "Registra tu cuenta para comenzar a gestionar tu perfumería."
                : "Ingresa tus datos para acceder a tu espacio de trabajo."}
            </p>
          </div>

          <form onSubmit={handleSubmit} className="space-y-6">
            {modoRegistro && (
              <div>
                <label
                  htmlFor="nombreCompleto"
                  className="mb-2 block text-sm font-medium text-[#263445]"
                >
                  Nombre completo
                </label>

                <input
                  id="nombreCompleto"
                  name="nombreCompleto"
                  type="text"
                  autoComplete="name"
                  placeholder="Tu nombre completo"
                  value={nombreCompleto}
                  onChange={(event) => setNombreCompleto(event.target.value)}
                  disabled={cargando}
                  required
                  minLength={2}
                  maxLength={160}
                  className="h-12 w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 text-sm text-[#263445] outline-none transition placeholder:text-[#A0A8B1] focus:border-[#B7A276] focus:ring-4 focus:ring-[#B7A276]/10 disabled:opacity-60"
                />
              </div>
            )}

            <div>
              <label
                htmlFor="correo"
                className="mb-2 block text-sm font-medium text-[#263445]"
              >
                Correo electrónico
              </label>

              <input
                id="correo"
                name="correo"
                type="email"
                autoComplete="email"
                placeholder="nombre@ejemplo.com"
                value={correo}
                onChange={(event) => setCorreo(event.target.value)}
                disabled={cargando}
                required
                className="h-12 w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 text-sm text-[#263445] outline-none transition placeholder:text-[#A0A8B1] focus:border-[#B7A276] focus:ring-4 focus:ring-[#B7A276]/10 disabled:opacity-60"
              />
            </div>

            <div>
              <label
                htmlFor="password"
                className="mb-2 block text-sm font-medium text-[#263445]"
              >
                Contraseña
              </label>

              <div className="relative">
                <input
                  id="password"
                  name="password"
                  type={mostrarPassword ? "text" : "password"}
                  autoComplete={
                    modoRegistro ? "new-password" : "current-password"
                  }
                  placeholder={
                    modoRegistro
                      ? "Crea una contraseña"
                      : "Ingresa tu contraseña"
                  }
                  value={password}
                  onChange={(event) => setPassword(event.target.value)}
                  disabled={cargando}
                  required
                  className="h-12 w-full rounded-xl border border-[#E5E2DA] bg-[#FAFAF8] px-4 pr-20 text-sm text-[#263445] outline-none transition placeholder:text-[#A0A8B1] focus:border-[#B7A276] focus:ring-4 focus:ring-[#B7A276]/10 disabled:opacity-60"
                />

                <button
                  type="button"
                  onClick={() => setMostrarPassword(!mostrarPassword)}
                  disabled={cargando}
                  className="absolute right-4 top-1/2 -translate-y-1/2 text-xs font-medium text-[#233D5B] transition hover:text-[#B7A276] disabled:opacity-50"
                >
                  {mostrarPassword ? "Ocultar" : "Mostrar"}
                </button>
              </div>

              {modoRegistro && (
                <div className="mt-3 space-y-2">
                  <p className="text-xs text-[#7C8795]">
                    La contraseña debe cumplir:
                  </p>

                  <p
                    className={`text-xs ${
                      password.length >= 8 ? "text-green-700" : "text-[#8994A1]"
                    }`}
                  >
                    {password.length >= 8 ? "✓" : "○"} Al menos 8 caracteres
                  </p>

                  <p
                    className={`text-xs ${
                      /[a-z]/.test(password)
                        ? "text-green-700"
                        : "text-[#8994A1]"
                    }`}
                  >
                    {/[a-z]/.test(password) ? "✓" : "○"} Una letra minúscula
                  </p>

                  <p
                    className={`text-xs ${
                      /\d/.test(password) ? "text-green-700" : "text-[#8994A1]"
                    }`}
                  >
                    {/\d/.test(password) ? "✓" : "○"} Un número
                  </p>
                </div>
              )}
            </div>

            {error && (
              <div
                role="alert"
                className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
              >
                {error}
              </div>
            )}

            <button
              type="submit"
              disabled={cargando}
              className="flex h-12 w-full items-center justify-center rounded-xl bg-[#14243A] px-5 text-sm font-semibold text-white shadow-lg shadow-[#14243A]/10 transition hover:bg-[#233D5B] focus:outline-none focus:ring-4 focus:ring-[#B7A276]/20 disabled:cursor-not-allowed disabled:opacity-60"
            >
              {cargando
                ? modoRegistro
                  ? "Creando cuenta..."
                  : "Verificando..."
                : modoRegistro
                  ? "Crear mi cuenta"
                  : "Ingresar a mi cuenta"}
            </button>
          </form>

          <div className="mt-10 border-t border-[#E5E2DA] pt-6">
            <p className="text-center text-xs leading-6 text-[#8994A1]">
              Parfums Manager
              <span className="mx-2 text-[#B7A276]">·</span>
              Gestión de perfumerías en un solo lugar.
            </p>
          </div>
        </div>
      </section>
    </main>
  );
}
