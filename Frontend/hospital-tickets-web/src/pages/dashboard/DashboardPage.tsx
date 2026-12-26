
import {
  Ticket,
  Clock3,
  LoaderCircle,
  CheckCircle2,
  Plus,
  ArrowRight,
} from "lucide-react";

function DashboardPage() {
  const statistics = [
    {
      title: "Total de tickets",
      value: "0",
      description: "Tickets registrados",
      icon: Ticket,
      color: "text-primary",
      background: "bg-primary/10",
    },
    {
      title: "Nuevos",
      value: "0",
      description: "Esperando atención",
      icon: Clock3,
      color: "text-info",
      background: "bg-info/10",
    },
    {
      title: "En proceso",
      value: "0",
      description: "Actualmente atendidos",
      icon: LoaderCircle,
      color: "text-warning",
      background: "bg-warning/10",
    },
    {
      title: "Resueltos",
      value: "0",
      description: "Pendientes de cierre",
      icon: CheckCircle2,
      color: "text-success",
      background: "bg-success/10",
    },
  ];

  return (
    <div className="space-y-8">
      {/* Encabezado */}
      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">
        <div>
          <h1 className="text-2xl font-bold text-text-primary">
            Dashboard
          </h1>
          <p className="mt-1 text-sm text-text-secondary">
            Resumen general de la gestión de soporte informático.
          </p>
        </div>

        <button
          type="button"
          className="flex items-center justify-center gap-2 rounded-lg bg-primary px-4 py-3 text-sm font-semibold text-white transition hover:bg-primary-hover"
        >
          <Plus size={19} />
          Crear ticket
        </button>
      </div>

      {/* Estadísticas */}
      <section>
        <h2 className="mb-4 text-lg font-semibold text-text-primary">
          Resumen de tickets
        </h2>

        <div className="grid gap-5 sm:grid-cols-2 xl:grid-cols-4">
          {statistics.map((statistic) => {
            const Icon = statistic.icon;

            return (
              <article
                key={statistic.title}
                className="rounded-xl border border-border bg-surface p-5 shadow-sm"
              >
                <div className="flex items-center justify-between">
                  <p className="text-sm font-medium text-text-secondary">
                    {statistic.title}
                  </p>

                  <div
                    className={`flex h-10 w-10 items-center justify-center rounded-lg ${statistic.background} ${statistic.color}`}
                  >
                    <Icon size={21} />
                  </div>
                </div>

                <p className="mt-5 text-3xl font-bold text-text-primary">
                  {statistic.value}
                </p>

                <p className="mt-1 text-xs text-text-secondary">
                  {statistic.description}
                </p>
              </article>
            );
          })}
        </div>
      </section>

      {/* Actividad reciente */}
      <section className="rounded-xl border border-border bg-surface">
        <div className="flex items-center justify-between border-b border-border px-6 py-5">
          <div>
            <h2 className="font-semibold text-text-primary">
              Tickets recientes
            </h2>
            <p className="mt-1 text-sm text-text-secondary">
              Últimas solicitudes registradas en el sistema.
            </p>
          </div>

          <button
            type="button"
            className="flex items-center gap-2 text-sm font-semibold text-primary transition hover:text-primary-hover"
          >
            Ver todos
            <ArrowRight size={17} />
          </button>
        </div>

        <div className="flex flex-col items-center justify-center px-6 py-16 text-center">
          <div className="mb-4 flex h-14 w-14 items-center justify-center rounded-full bg-background text-text-secondary">
            <Ticket size={27} />
          </div>

          <h3 className="font-semibold text-text-primary">
            Todavía no hay tickets
          </h3>

          <p className="mt-2 max-w-sm text-sm text-text-secondary">
            Cuando se registren solicitudes de soporte técnico,
            aparecerán aquí para facilitar su seguimiento.
          </p>
        </div>
      </section>
    </div>
  );
}

export default DashboardPage;
