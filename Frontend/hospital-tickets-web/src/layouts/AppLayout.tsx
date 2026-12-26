
import type { ReactNode } from "react";
import {
  LayoutDashboard,
  Ticket,
  Users,
  Building2,
  Tags,
  Settings,
  Hospital,
  Bell,
} from "lucide-react";
import { useAuth } from "../context/AuthContext";

interface AppLayoutProps {
  children: ReactNode;
}

function AppLayout({ children }: AppLayoutProps) {
  const { user } = useAuth();

  const menuItems = [
    {
      label: "Dashboard",
      icon: LayoutDashboard,
      path: "/dashboard",
      roles: ["ADMIN", "TECHNICIAN"],
    },
    {
      label: "Tickets",
      icon: Ticket,
      path: "/tickets",
      roles: ["ADMIN", "TECHNICIAN"],
    },
    {
      label: "Usuarios",
      icon: Users,
      path: "/users",
      roles: ["ADMIN"],
    },
    {
      label: "Departamentos",
      icon: Building2,
      path: "/departments",
      roles: ["ADMIN"],
    },
    {
      label: "Categorías",
      icon: Tags,
      path: "/categories",
      roles: ["ADMIN"],
    },
    {
      label: "Configuración",
      icon: Settings,
      path: "/settings",
      roles: ["ADMIN"],
    },
  ];

  const visibleMenuItems = menuItems.filter((item) =>
    item.roles.includes(user?.role ?? "")
  );

  return (
    <div className="flex min-h-screen bg-background">
      {/* Menú lateral */}
      <aside className="hidden w-64 shrink-0 flex-col bg-primary text-white md:flex">
        <div className="flex h-20 items-center gap-3 border-b border-white/10 px-6">
          <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-white/10">
            <Hospital size={25} />
          </div>

          <div>
            <h1 className="font-bold">HospitalTickets</h1>
            <p className="text-xs text-white/60">
              Soporte informático
            </p>
          </div>
        </div>

        <nav className="flex-1 space-y-1 px-4 py-6">
          <p className="mb-4 px-3 text-xs font-semibold uppercase tracking-wider text-white/50">
            Menú principal
          </p>

          {visibleMenuItems.map((item) => {
            const Icon = item.icon;

            return (
              <a
                key={item.path}
                href={item.path}
                className="flex items-center gap-3 rounded-lg px-3 py-3 text-sm text-white/75 transition hover:bg-white/10 hover:text-white"
              >
                <Icon size={19} />
                {item.label}
              </a>
            );
          })}
        </nav>

        <div className="border-t border-white/10 px-6 py-5">
          <p className="text-xs text-white/50">
            HospitalTickets
          </p>
          <p className="mt-1 text-xs text-white/70">
            Sistema de gestión de soporte
          </p>
        </div>
      </aside>

      {/* Contenido principal */}
      <div className="flex min-w-0 flex-1 flex-col">
        {/* Barra superior */}
        <header className="flex h-20 items-center justify-between border-b border-border bg-surface px-6 sm:px-8">
          <div>
            <p className="text-sm text-text-secondary">
              Panel de administración
            </p>
            <p className="font-semibold text-text-primary">
              HospitalTickets
            </p>
          </div>

          <div className="flex items-center gap-4">
            <button
              type="button"
              aria-label="Notificaciones"
              className="relative rounded-lg p-2 text-text-secondary transition hover:bg-background hover:text-primary"
            >
              <Bell size={21} />
            </button>

            <div className="hidden h-8 border-l border-border sm:block" />

            <div className="text-right">
              <p className="text-sm font-semibold text-text-primary">
                {user?.fullName}
              </p>
              <p className="text-xs text-text-secondary">
                {user?.role === "ADMIN" ? "Administrador" : "Técnico"}
              </p>
            </div>

            <div className="flex h-10 w-10 items-center justify-center rounded-full bg-primary text-sm font-bold text-white">
              {user?.fullName?.charAt(0).toUpperCase()}
            </div>
          </div>
        </header>

        {/* Contenido de cada página */}
        <main className="flex-1 p-6 sm:p-8">
          {children}
        </main>
      </div>
    </div>
  );
}

export default AppLayout;
