
import { cookies } from "next/headers";
import { NextRequest, NextResponse } from "next/server";

const COOKIE = "parfums_session";

type Contexto = {
  params: Promise<{
    perfumeriaId: string;
    presentacionId: string;
    accion: string;
  }>;
};

const esGuid = (valor: string) =>
  /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(valor);

function error(mensaje: string, status: number) {
  return NextResponse.json({ mensaje }, { status });
}

async function reenviar(response: Response) {
  const body = await response.text();
  return new NextResponse(body, {
    status: response.status,
    headers: { "Content-Type": response.headers.get("content-type") ?? "application/json" },
  });
}

async function ejecutar(
  request: NextRequest,
  context: Contexto,
  metodo: "GET" | "POST" | "PUT",
) {
  const { perfumeriaId, presentacionId, accion } = await context.params;

  if (!esGuid(perfumeriaId) || !esGuid(presentacionId)) {
    return error("Los identificadores no son válidos.", 400);
  }

  const rutas: Record<string, string> = {
    movimientos: "movimientos",
    entradas: "entradas",
    salidas: "salidas",
    existencias: "existencias",
  };

  if (!rutas[accion]) return error("Operación de inventario no válida.", 404);

  if (metodo === "GET" && accion !== "movimientos") {
    return error("Método no permitido.", 405);
  }

  if (metodo === "POST" && !["entradas", "salidas"].includes(accion)) {
    return error("Método no permitido.", 405);
  }

  if (metodo === "PUT" && accion !== "existencias") {
    return error("Método no permitido.", 405);
  }

  if (metodo !== "GET" && request.headers.get("origin") &&
      request.headers.get("origin") !== request.nextUrl.origin) {
    return error("Solicitud no permitida.", 403);
  }

  const token = (await cookies()).get(COOKIE)?.value;
  if (!token) return error("No hay una sesión activa.", 401);

  const base = process.env.API_BASE_URL?.replace(/\/+$/, "");
  if (!base) return error("La configuración del servidor está incompleta.", 500);

  let body: string | undefined;

  if (metodo !== "GET") {
    try {
      body = JSON.stringify(await request.json());
    } catch {
      return error("El cuerpo de la solicitud no es válido.", 400);
    }
  }

  try {
    const response = await fetch(
      `${base}/api/perfumerias/${perfumeriaId}/inventario/${presentacionId}/${rutas[accion]}`,
      {
        method: metodo,
        headers: {
          Authorization: `Bearer ${token}`,
          ...(body ? { "Content-Type": "application/json" } : {}),
        },
        body,
        cache: "no-store",
      },
    );

    if (response.status === 401) {
      const result = error("La sesión ha expirado.", 401);
      result.cookies.set(COOKIE, "", { httpOnly: true, path: "/", maxAge: 0 });
      return result;
    }

    return reenviar(response);
  } catch {
    return error("No fue posible conectar con el servidor.", 503);
  }
}

export async function GET(request: NextRequest, context: Contexto) {
  return ejecutar(request, context, "GET");
}

export async function POST(request: NextRequest, context: Contexto) {
  return ejecutar(request, context, "POST");
}

export async function PUT(request: NextRequest, context: Contexto) {
  return ejecutar(request, context, "PUT");
}
