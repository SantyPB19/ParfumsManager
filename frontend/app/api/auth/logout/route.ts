
import { NextRequest, NextResponse } from "next/server";

export async function POST(request: NextRequest) {
  const origin = request.headers.get("origin");

  if (origin && origin !== request.nextUrl.origin) {
    return NextResponse.json(
      { mensaje: "Solicitud no permitida." },
      { status: 403 },
    );
  }

  const response = NextResponse.json({
    mensaje: "Sesión cerrada correctamente.",
  });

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
