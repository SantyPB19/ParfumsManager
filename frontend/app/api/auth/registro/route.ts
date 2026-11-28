
import { NextRequest, NextResponse } from "next/server";

type RegistroResponse = {
  usuarioId?: string;
  nombreCompleto?: string;
  correo?: string;
  accessToken?: string;
  expiraEn?: string;
  mensaje?: string;
};

export async function POST(request: NextRequest) {
  const origin = request.headers.get("origin");

  if (origin && origin !== request.nextUrl.origin) {
    return NextResponse.json(
      { mensaje: "Solicitud no permitida." },
      { status: 403 },
    );
  }

  let body: {
    NombreCompleto?: string;
    Correo?: string;
    Password?: string;
  };

  try {
    body = await request.json();
  } catch {
    return NextResponse.json(
      { mensaje: "El cuerpo de la solicitud no es válido." },
      { status: 400 },
    );
  }

  if (
    typeof body.NombreCompleto !== "string" ||
    typeof body.Correo !== "string" ||
    typeof body.Password !== "string"
  ) {
    return NextResponse.json(
      { mensaje: "Todos los campos son obligatorios." },
      { status: 400 },
    );
  }

  const nombreCompleto = body.NombreCompleto.trim();
  const correo = body.Correo.trim();
  const password = body.Password;

  if (nombreCompleto.length < 2 || nombreCompleto.length > 160) {
    return NextResponse.json(
      { mensaje: "El nombre debe tener entre 2 y 160 caracteres." },
      { status: 400 },
    );
  }

  if (!correo || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(correo)) {
    return NextResponse.json(
      { mensaje: "Ingresa un correo electrónico válido." },
      { status: 400 },
    );
  }

  if (password.length < 8 || !/[a-z]/.test(password) || !/\d/.test(password)) {
    return NextResponse.json(
      {
        mensaje:
          "La contraseña debe tener al menos 8 caracteres, una minúscula y un número.",
      },
      { status: 400 },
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
    apiResponse = await fetch(`${apiBaseUrl}/api/auth/registro`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        NombreCompleto: nombreCompleto,
        Correo: correo.toLowerCase(),
        Password: password,
      }),
      cache: "no-store",
    });
  } catch {
    return NextResponse.json(
      { mensaje: "No fue posible conectar con el servidor." },
      { status: 503 },
    );
  }

  let result: RegistroResponse;

  try {
    result = (await apiResponse.json()) as RegistroResponse;
  } catch {
    return NextResponse.json(
      { mensaje: "El servidor devolvió una respuesta no válida." },
      { status: 502 },
    );
  }

  if (!apiResponse.ok) {
    return NextResponse.json(
      {
        mensaje:
          result.mensaje ?? "No fue posible crear la cuenta.",
      },
      { status: apiResponse.status },
    );
  }

  if (
    typeof result.accessToken !== "string" ||
    !result.accessToken ||
    typeof result.expiraEn !== "string" ||
    !result.usuarioId ||
    !result.nombreCompleto ||
    !result.correo
  ) {
    return NextResponse.json(
      { mensaje: "La respuesta de autenticación está incompleta." },
      { status: 502 },
    );
  }

  const expiration = new Date(result.expiraEn);

  if (
    Number.isNaN(expiration.getTime()) ||
    expiration.getTime() <= Date.now()
  ) {
    return NextResponse.json(
      { mensaje: "La sesión recibida no tiene una fecha válida." },
      { status: 502 },
    );
  }

  const response = NextResponse.json({
    usuarioId: result.usuarioId,
    nombreCompleto: result.nombreCompleto,
    correo: result.correo,
    expiraEn: result.expiraEn,
  });

  response.cookies.set({
    name: "parfums_session",
    value: result.accessToken,
    httpOnly: true,
    secure: process.env.NODE_ENV === "production",
    sameSite: "lax",
    path: "/",
    expires: expiration,
  });

  return response;
}
