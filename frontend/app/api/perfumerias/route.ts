import { cookies } from "next/headers";
import { NextRequest, NextResponse } from "next/server";

const NOMBRE_COOKIE = "parfums_session";

function respuestaError(mensaje: string, status: number) {
  return NextResponse.json({ mensaje }, { status });
}

function validarOrigen(request: NextRequest) {
  const origin = request.headers.get("origin");

  return !origin || origin === request.nextUrl.origin;
}

async function obtenerToken() {
  const cookieStore = await cookies();
  return cookieStore.get(NOMBRE_COOKIE)?.value;
}

function limpiarCookie(response: NextResponse) {
  response.cookies.set({
    name: NOMBRE_COOKIE,
    value: "",
    httpOnly: true,
    secure: process.env.NODE_ENV === "production",
    sameSite: "lax",
    path: "/",
    maxAge: 0,
  });

  return response;
}

async function obtenerUrlApi() {
  const apiBaseUrl = process.env.API_BASE_URL;

  if (!apiBaseUrl) {
    throw new Error("La configuración API_BASE_URL no está definida.");
  }

  return apiBaseUrl.replace(/\/+$/, "");
}

// GET: consultar las perfumerías del usuario autenticado.
export async function GET() {
  const token = await obtenerToken();

  if (!token) {
    return respuestaError("No hay una sesión activa.", 401);
  }

  let apiUrl: string;

  try {
    apiUrl = await obtenerUrlApi();
  } catch {
    return respuestaError("La configuración del servidor está incompleta.", 500);
  }

  let apiResponse: Response;

  try {
    apiResponse = await fetch(
      `${apiUrl}/api/perfumerias/mis-perfumerias`,
      {
        method: "GET",
        headers: {
          Authorization: `Bearer ${token}`,
        },
        cache: "no-store",
      },
    );
  } catch {
    return respuestaError("No fue posible conectar con el servidor.", 503);
  }

  if (apiResponse.status === 401) {
    return limpiarCookie(
      respuestaError("La sesión ha expirado o no es válida.", 401),
    );
  }

  const contenido = await apiResponse.text();

  return new NextResponse(contenido, {
    status: apiResponse.status,
    headers: {
      "Content-Type":
        apiResponse.headers.get("content-type") ?? "application/json",
    },
  });
}

// POST: crear una perfumería para el usuario autenticado.
export async function POST(request: NextRequest) {
  if (!validarOrigen(request)) {
    return respuestaError("Solicitud no permitida.", 403);
  }

  const token = await obtenerToken();

  if (!token) {
    return respuestaError("No hay una sesión activa.", 401);
  }

  let body: { nombreComercial?: unknown; slug?: unknown };

  try {
    body = await request.json();
  } catch {
    return respuestaError("El cuerpo de la solicitud no es válido.", 400);
  }

  if (
    typeof body.nombreComercial !== "string" ||
    typeof body.slug !== "string"
  ) {
    return respuestaError(
      "El nombre comercial y el identificador son obligatorios.",
      400,
    );
  }

  const nombreComercial = body.nombreComercial.trim();
  const slug = body.slug.trim().toLowerCase();

  if (nombreComercial.length < 2 || nombreComercial.length > 150) {
    return respuestaError(
      "El nombre comercial debe tener entre 2 y 150 caracteres.",
      400,
    );
  }

  if (
    slug.length < 2 ||
    slug.length > 160 ||
    !/^[a-zA-Z0-9]+(?:-[a-zA-Z0-9]+)*$/.test(slug)
  ) {
    return respuestaError(
      "El identificador debe tener entre 2 y 160 caracteres y solo puede contener letras, números y guiones.",
      400,
    );
  }

  let apiUrl: string;

  try {
    apiUrl = await obtenerUrlApi();
  } catch {
    return respuestaError("La configuración del servidor está incompleta.", 500);
  }

  let apiResponse: Response;

  try {
    apiResponse = await fetch(`${apiUrl}/api/perfumerias`, {
      method: "POST",
      headers: {
        Authorization: `Bearer ${token}`,
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        NombreComercial: nombreComercial,
        Slug: slug,
      }),
      cache: "no-store",
    });
  } catch {
    return respuestaError("No fue posible conectar con el servidor.", 503);
  }

  if (apiResponse.status === 401) {
    return limpiarCookie(
      respuestaError("La sesión ha expirado o no es válida.", 401),
    );
  }

  const contenido = await apiResponse.text();

  return new NextResponse(contenido, {
    status: apiResponse.status,
    headers: {
      "Content-Type":
        apiResponse.headers.get("content-type") ?? "application/json",
    },
  });
}