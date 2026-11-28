
import { cookies } from "next/headers";
import { NextRequest, NextResponse } from "next/server";

const NOMBRE_COOKIE = "parfums_session";

type RouteContext = {
  params: Promise<{
    perfumeriaId: string;
  }>;
};

function respuestaError(mensaje: string, status: number) {
  return NextResponse.json({ mensaje }, { status });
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

function obtenerUrlApi() {
  const apiBaseUrl = process.env.API_BASE_URL;

  if (!apiBaseUrl) {
    throw new Error("La configuración API_BASE_URL no está definida.");
  }

  return apiBaseUrl.replace(/\/+$/, "");
}

function validarPerfumeriaId(perfumeriaId: string) {
  return /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(
    perfumeriaId,
  );
}

function validarOrigen(request: NextRequest) {
  const origin = request.headers.get("origin");

  return !origin || origin === request.nextUrl.origin;
}

async function obtenerRespuestaApi(
  apiUrl: string,
  token: string,
  metodo: "POST" | "PUT",
  body: unknown,
) {
  return fetch(apiUrl, {
    method: metodo,
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify(body),
    cache: "no-store",
  });
}

async function reenviarRespuesta(apiResponse: Response) {
  // Estos estados HTTP no permiten devolver un cuerpo.
  if (
    apiResponse.status === 204 ||
    apiResponse.status === 205 ||
    apiResponse.status === 304
  ) {
    return new NextResponse(null, {
      status: apiResponse.status,
    });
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

// GET: consultar el catálogo de una perfumería.
export async function GET(
  request: NextRequest,
  context: RouteContext,
) {
  const { perfumeriaId } = await context.params;

  if (!validarPerfumeriaId(perfumeriaId)) {
    return respuestaError(
      "El identificador de la perfumería no es válido.",
      400,
    );
  }

  const token = await obtenerToken();

  if (!token) {
    return respuestaError("No hay una sesión activa.", 401);
  }

  let apiUrl: string;

  try {
    apiUrl = obtenerUrlApi();
  } catch {
    return respuestaError(
      "La configuración del servidor está incompleta.",
      500,
    );
  }

  const parametros = new URLSearchParams();

  const filtrosPermitidos = [
    "busqueda",
    "tipo",
    "familiaOlfativa",
    "incluirInactivos",
  ];

  for (const filtro of filtrosPermitidos) {
    const valor = request.nextUrl.searchParams.get(filtro);

    if (valor !== null) {
      parametros.set(filtro, valor);
    }
  }

  const queryString = parametros.toString();

  const url =
    `${apiUrl}/api/perfumerias/${perfumeriaId}/productos` +
    (queryString ? `?${queryString}` : "");

  let apiResponse: Response;

  try {
    apiResponse = await fetch(url, {
      method: "GET",
      headers: {
        Authorization: `Bearer ${token}`,
      },
      cache: "no-store",
    });
  } catch {
    return respuestaError(
      "No fue posible conectar con el servidor.",
      503,
    );
  }

  if (apiResponse.status === 401) {
    return limpiarCookie(
      respuestaError("La sesión ha expirado o no es válida.", 401),
    );
  }

  return reenviarRespuesta(apiResponse);
}

// POST: crear un producto.
export async function POST(
  request: NextRequest,
  context: RouteContext,
) {
  if (!validarOrigen(request)) {
    return respuestaError("Solicitud no permitida.", 403);
  }

  const { perfumeriaId } = await context.params;

  if (!validarPerfumeriaId(perfumeriaId)) {
    return respuestaError(
      "El identificador de la perfumería no es válido.",
      400,
    );
  }

  const token = await obtenerToken();

  if (!token) {
    return respuestaError("No hay una sesión activa.", 401);
  }

  let body: unknown;

  try {
    body = await request.json();
  } catch {
    return respuestaError(
      "El cuerpo de la solicitud no es válido.",
      400,
    );
  }

  let apiUrl: string;

  try {
    apiUrl = obtenerUrlApi();
  } catch {
    return respuestaError(
      "La configuración del servidor está incompleta.",
      500,
    );
  }

  let apiResponse: Response;

  try {
    apiResponse = await obtenerRespuestaApi(
      `${apiUrl}/api/perfumerias/${perfumeriaId}/productos`,
      token,
      "POST",
      body,
    );
  } catch {
    return respuestaError(
      "No fue posible conectar con el servidor.",
      503,
    );
  }

  if (apiResponse.status === 401) {
    return limpiarCookie(
      respuestaError("La sesión ha expirado o no es válida.", 401),
    );
  }

  return reenviarRespuesta(apiResponse);
}

// PUT: actualizar un producto.
export async function PUT(
  request: NextRequest,
  context: RouteContext,
) {
  if (!validarOrigen(request)) {
    return respuestaError("Solicitud no permitida.", 403);
  }

  const { perfumeriaId } = await context.params;

  if (!validarPerfumeriaId(perfumeriaId)) {
    return respuestaError(
      "El identificador de la perfumería no es válido.",
      400,
    );
  }

  const productoId = request.nextUrl.searchParams.get("productoId");

  if (!productoId || !validarPerfumeriaId(productoId)) {
    return respuestaError(
      "El identificador del producto no es válido.",
      400,
    );
  }

  const token = await obtenerToken();

  if (!token) {
    return respuestaError("No hay una sesión activa.", 401);
  }

  let body: unknown;

  try {
    body = await request.json();
  } catch {
    return respuestaError(
      "El cuerpo de la solicitud no es válido.",
      400,
    );
  }

  let apiUrl: string;

  try {
    apiUrl = obtenerUrlApi();
  } catch {
    return respuestaError(
      "La configuración del servidor está incompleta.",
      500,
    );
  }

  let apiResponse: Response;

  try {
    apiResponse = await obtenerRespuestaApi(
      `${apiUrl}/api/perfumerias/${perfumeriaId}/productos/${productoId}`,
      token,
      "PUT",
      body,
    );
  } catch {
    return respuestaError(
      "No fue posible conectar con el servidor.",
      503,
    );
  }

  if (apiResponse.status === 401) {
    return limpiarCookie(
      respuestaError("La sesión ha expirado o no es válida.", 401),
    );
  }

  return reenviarRespuesta(apiResponse);
}
