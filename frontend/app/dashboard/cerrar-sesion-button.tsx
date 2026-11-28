
"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";

export default function CerrarSesionButton() {
  const router = useRouter();
  const [cargando, setCargando] = useState(false);
  const [error, setError] = useState("");

  async function cerrarSesion() {
    setCargando(true);
    setError("");

    try {
      const response = await fetch("/api/auth/logout", {
        method: "POST",
      });

      if (!response.ok) {
        setError("No fue posible cerrar la sesión. Inténtalo nuevamente.");
        return;
      }

      router.replace("/");
      router.refresh();
    } catch {
      setError("No fue posible conectar con el servidor.");
    } finally {
      setCargando(false);
    }
  }

  return (
    <div>
      <button
        type="button"
        onClick={cerrarSesion}
        disabled={cargando}
        className="flex w-full items-center justify-center gap-2 rounded-xl border border-[#eadfe0] px-4 py-3 text-sm font-semibold text-[#76535d] transition hover:bg-[#f8f1f2] disabled:cursor-not-allowed disabled:opacity-60"
      >
        <span aria-hidden="true">↪</span>
        {cargando ? "Cerrando sesión..." : "Cerrar sesión"}
      </button>

      {error && (
        <p role="alert" className="mt-2 text-center text-xs text-red-600">
          {error}
        </p>
      )}
    </div>
  );
}
