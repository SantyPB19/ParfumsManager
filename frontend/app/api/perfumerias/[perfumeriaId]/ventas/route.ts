
import { cookies } from "next/headers";
import { NextResponse } from "next/server";

const COOKIE = "parfums_session";

type Contexto = {
  params: Promise<{ perfumeriaId: string }>;
};

const esGuid = (valor: string) =>
  /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(valor);

async function obtenerConfiguracion(perfumeriaId: string) {
  if (!esGuid(perfumeriaId)) {
    return { error: NextResponse.json({ mensaje: "Identificador de perfumería inválido." }, { status: 400 }) };
  }

  const token = (await cookies()).get(COOKIE)?.value;

  if (!token) {
    return { error: NextResponse.json({ mensaje: "No hay una sesión activa." }, { status: 401 }) };
  }

  const base = process.env.API_BASE_URL?.replace(/\/+$/, "");

  if (!base) {
    return { error: NextResponse.json({ mensaje: "La configuración del servidor está incompleta." }, { status: 500 }) };
  }

  return { token, base };
}

function respuestaExpirada() {
  const response = NextResponse.json(
    { mensaje: "La sesión ha expirado. Inicia sesión nuevamente." },
    { status: 401 }
  );

  response.cookies.set(COOKIE, "", {
    httpOnly: true,
    path: "/",
    maxAge: 0,
  });

  return response;
}

export async function GET(request: Request, context: Contexto) {
  const { perfumeriaId } = await context.params;
  const config = await obtenerConfiguracion(perfumeriaId);

  if ("error" in config) return config.error;

  const url = new URL(`${config.base}/api/perfumerias/${perfumeriaId}/ventas`);
  const parametros = new URL(request.url).searchParams;

  if (parametros.has("desde")) url.searchParams.set("desde", parametros.get("desde")!);
  if (parametros.has("hasta")) url.searchParams.set("hasta", parametros.get("hasta")!);

  try {
    const response = await fetch(url, {
      headers: { Authorization: `Bearer ${config.token}` },
      cache: "no-store",
    });

    if (response.status === 401) return respuestaExpirada();

    const body = await response.text();

    return new NextResponse(body, {
      status: response.status,
      headers: {
        "Content-Type": response.headers.get("content-type") ?? "application/json",
      },
    });
  } catch {
    return NextResponse.json(
      { mensaje: "No fue posible conectar con el servidor." },
      { status: 503 }
    );
  }
}

export async function POST(request: Request, context: Contexto) {
  const { perfumeriaId } = await context.params;
  const config = await obtenerConfiguracion(perfumeriaId);

  if ("error" in config) return config.error;

  const origen = request.headers.get("origin");
  const origenEsperado = new URL(request.url).origin;

  if (origen && origen !== origenEsperado) {
    return NextResponse.json({ mensaje: "Origen de solicitud no válido." }, { status: 403 });
  }

  let body: unknown;

  try {
    body = await request.json();
  } catch {
    return NextResponse.json({ mensaje: "El cuerpo de la solicitud no es válido." }, { status: 400 });
  }

  try {
    const response = await fetch(
      `${config.base}/api/perfumerias/${perfumeriaId}/ventas`,
      {
        method: "POST",
        headers: {
          Authorization: `Bearer ${config.token}`,
          "Content-Type": "application/json",
        },
        body: JSON.stringify(body),
        cache: "no-store",
      }
    );

    if (response.status === 401) return respuestaExpirada();

    const responseBody = await response.text();

    return new NextResponse(responseBody, {
      status: response.status,
      headers: {
        "Content-Type": response.headers.get("content-type") ?? "application/json",
      },
    });
  } catch {
    return NextResponse.json(
      { mensaje: "No fue posible conectar con el servidor." },
      { status: 503 }
    );
  }
}
