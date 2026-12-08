import { getBookings, getEmployees, getClinicSettings, getCustomers, getServices } from "@/lib/data";
import { ScheduleView } from "./ScheduleView";
import { todayISO, startOfWeek, addDays, toISODate, parseISO } from "@clinica/core";
import { getTranslator } from "@/lib/locale";

export default async function SchedulePage({
  searchParams,
}: {
  searchParams: Promise<Record<string, string | string[] | undefined>>;
}) {
  const { locale, t } = await getTranslator();
  const params = await searchParams;

  const date = typeof params.date === "string" ? params.date : todayISO();
  const mode = typeof params.mode === "string" ? params.mode : "room";
  const view = typeof params.view === "string" ? params.view : "day";

  const weekStart = view === "week" ? startOfWeek(parseISO(date)) : null;
  const bookingsParams: Record<string, string | number | undefined> = { pageSize: 200 };
  if (view === "week" && weekStart) {
    bookingsParams.from = toISODate(weekStart);
    bookingsParams.to = toISODate(addDays(weekStart, 7));
  } else {
    bookingsParams.date = date;
  }

  const [bookingsData, employeesData, clinic, customersData, servicesData] = await Promise.all([
    getBookings(bookingsParams),
    getEmployees(),
    getClinicSettings(),
    getCustomers(),
    getServices(),
  ]);

  const rooms = clinic?.rooms ?? [];
  const employees = employeesData.items.filter(
    (e) => e.role !== "receptionist" && e.status === "active",
  );

  const customerMap = new Map(customersData.items.map((c) => [c.id, c]));
  const serviceMap = new Map(servicesData.items.map((s) => [s.id, s]));

  return (
    <ScheduleView
      locale={locale}
      date={date}
      mode={mode}
      view={view}
      bookings={bookingsData.items}
      rooms={rooms}
      employees={employees}
      clinicHours={clinic?.hours ?? []}
      customerMap={customerMap}
      serviceMap={serviceMap}
    />
  );
}
