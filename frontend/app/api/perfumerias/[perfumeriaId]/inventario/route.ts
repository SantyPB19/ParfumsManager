
import { cookies } from "next/headers";
import { NextResponse } from "next/server";

const COOKIE = "parfums_session";

type Contexto = {
  params: Promise<{ perfumeriaId: string }>;
};

const esGuid = (valor: string) =>
  /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(valor);

export async function GET(_: Request, context: Contexto) {
  const { perfumeriaId } = await context.params;

  if (!esGuid(perfumeriaId)) {
    return NextResponse.json({ mensaje: "Identificador de perfumería inválido." }, { status: 400 });
  }

  const token = (await cookies()).get(COOKIE)?.value;

  if (!token) {
    return NextResponse.json({ mensaje: "No hay una sesión activa." }, { status: 401 });
  }

  const base = process.env.API_BASE_URL?.replace(/\/+$/, "");

  if (!base) {
    return NextResponse.json({ mensaje: "La configuración del servidor está incompleta." }, { status: 500 });
  }

  try {
    const response = await fetch(`${base}/api/perfumerias/${perfumeriaId}/inventario`, {
      headers: { Authorization: `Bearer ${token}` },
      cache: "no-store",
    });

    const body = await response.text();

    if (response.status === 401) {
      const result = NextResponse.json({ mensaje: "La sesión ha expirado." }, { status: 401 });
      result.cookies.set(COOKIE, "", { httpOnly: true, path: "/", maxAge: 0 });
      return result;
    }

    return new NextResponse(body, {
      status: response.status,
      headers: { "Content-Type": response.headers.get("content-type") ?? "application/json" },
    });
  } catch {
    return NextResponse.json({ mensaje: "No fue posible conectar con el servidor." }, { status: 503 });
  }
}
