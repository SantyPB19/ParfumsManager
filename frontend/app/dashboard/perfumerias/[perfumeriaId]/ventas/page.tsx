
import { verificarSesion } from "@/app/lib/dal";
import VentasClient from "./ventas-client";

export const instant = false;

type PageProps = {
  params: Promise<{ perfumeriaId: string }>;
};

export default async function VentasPage({ params }: PageProps) {
  await verificarSesion();

  const { perfumeriaId } = await params;

  return <VentasClient perfumeriaId={perfumeriaId} />;
}
