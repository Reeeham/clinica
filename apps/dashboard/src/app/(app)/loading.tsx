import { StatGridSkeleton, CardSkeleton } from "@/components/ui/TableSkeleton";

export default function Loading() {
  return (
    <>
      <div className="mb-6">
        <div className="skeleton mb-2 h-7 w-40 rounded-lg" />
        <div className="skeleton h-4 w-64 rounded-lg" />
      </div>
      <div className="mb-6">
        <StatGridSkeleton />
      </div>
      <div className="grid gap-4 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <CardSkeleton lines={5} />
        </div>
        <CardSkeleton lines={3} />
      </div>
    </>
  );
}
