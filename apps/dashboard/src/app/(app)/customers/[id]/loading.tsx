import { CardSkeleton, StatGridSkeleton } from "@/components/ui/TableSkeleton";

export default function Loading() {
  return (
    <>
      <div className="mb-6">
        <div className="skeleton mb-2 h-7 w-48 rounded-lg" />
        <div className="skeleton h-4 w-72 rounded-lg" />
      </div>
      <div className="mb-6">
        <StatGridSkeleton count={4} />
      </div>
      <div className="grid gap-4 lg:grid-cols-3">
        <div className="lg:col-span-2 space-y-4">
          <CardSkeleton lines={4} />
          <CardSkeleton lines={3} />
        </div>
        <CardSkeleton lines={3} />
      </div>
    </>
  );
}
