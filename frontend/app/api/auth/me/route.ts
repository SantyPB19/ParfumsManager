
import { cookies } from "next/headers";
import { NextResponse } from "next/server";

type ProfileResponse = {
  id?: string;
  nombreCompleto?: string;
  correo?: string;
};

export async function GET() {
  const cookieStore = await cookies();
  const token = cookieStore.get("parfums_session")?.value;

  if (!token) {
    return NextResponse.json(
      { mensaje: "No hay una sesión activa." },
      { status: 401 },
    );
  }

  const apiBaseUrl = process.env.API_BASE_URL;

  if (!apiBaseUrl) {
    return NextResponse.json(
      { mensaje: "La configuración del servidor está incompleta." },
      { status: 500 },
    );
  }

  let apiResponse: Response;

  try {
    apiResponse = await fetch(`${apiBaseUrl}/api/auth/me`, {
      method: "GET",
      headers: {
        Authorization: `Bearer ${token}`,
      },
      cache: "no-store",
    });
  } catch {
    return NextResponse.json(
      { mensaje: "No fue posible conectar con el servidor." },
      { status: 503 },
    );
  }

  if (apiResponse.status === 401 || apiResponse.status === 404) {
    const response = NextResponse.json(
      { mensaje: "La sesión no es válida o el usuario ya no existe." },
      { status: 401 },
    );

    response.cookies.set({
      name: "parfums_session",
      value: "",
      httpOnly: true,
      secure: process.env.NODE_ENV === "production",
      sameSite: "lax",
      path: "/",
      maxAge: 0,
    });

    return response;
  }

  if (!apiResponse.ok) {
    return NextResponse.json(
      { mensaje: "No fue posible verificar la sesión." },
      { status: apiResponse.status },
    );
  }

  let profile: ProfileResponse;

  try {
    profile = (await apiResponse.json()) as ProfileResponse;
  } catch {
    return NextResponse.json(
      { mensaje: "El servidor devolvió una respuesta no válida." },
      { status: 502 },
    );
  }

  if (
    typeof profile.id !== "string" ||
    typeof profile.nombreCompleto !== "string" ||
    typeof profile.correo !== "string"
  ) {
    return NextResponse.json(
      { mensaje: "La información del usuario está incompleta." },
      { status: 502 },
    );
  }

  return NextResponse.json({
    id: profile.id,
    nombreCompleto: profile.nombreCompleto,
    correo: profile.correo,
  });
}
