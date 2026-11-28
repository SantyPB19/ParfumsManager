
import "server-only";

import { cache } from "react";
import { cookies } from "next/headers";
import { redirect } from "next/navigation";

export type UsuarioAutenticado = {
  id: string;
  nombreCompleto: string;
  correo: string;
};

export const verificarSesion = cache(
  async (): Promise<UsuarioAutenticado> => {
    const cookieStore = await cookies();
    const token = cookieStore.get("parfums_session")?.value;

    if (!token) {
      redirect("/");
    }

    const apiBaseUrl = process.env.API_BASE_URL;

    if (!apiBaseUrl) {
      throw new Error(
        "La configuración API_BASE_URL no está definida.",
      );
    }

    let response: Response;

    try {
      response = await fetch(
        `${apiBaseUrl.replace(/\/+$/, "")}/api/auth/me`,
        {
          method: "GET",
          headers: {
            Authorization: `Bearer ${token}`,
          },
          cache: "no-store",
        },
      );
    } catch {
      redirect("/");
    }

    if (!response.ok) {
      redirect("/");
    }

    let usuario: UsuarioAutenticado;

    try {
      usuario = (await response.json()) as UsuarioAutenticado;
    } catch {
      redirect("/");
    }

    if (
      typeof usuario.id !== "string" ||
      typeof usuario.nombreCompleto !== "string" ||
      typeof usuario.correo !== "string"
    ) {
      redirect("/");
    }

    return usuario;
  },
);
