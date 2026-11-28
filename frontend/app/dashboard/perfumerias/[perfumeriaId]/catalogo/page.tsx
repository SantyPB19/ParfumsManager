import { verificarSesion } from "@/app/lib/dal";
import CatalogoProductos from "./catalogo-productos";

export const instant = false;

type PageProps = {
  params: Promise<{
    perfumeriaId: string;
  }>;
};

export default async function CatalogoPage({ params }: PageProps) {
  await verificarSesion();

  const { perfumeriaId } = await params;

  return <CatalogoProductos perfumeriaId={perfumeriaId} />;
}