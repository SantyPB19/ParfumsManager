
import { verificarSesion } from "@/app/lib/dal";
import InventarioClient from "./inventario-client";

export const instant = false;

type PageProps = {
  params: Promise<{ perfumeriaId: string }>;
};

export default async function InventarioPage({ params }: PageProps) {
  await verificarSesion();
  const { perfumeriaId } = await params;

  return <InventarioClient perfumeriaId={perfumeriaId} />;
}
