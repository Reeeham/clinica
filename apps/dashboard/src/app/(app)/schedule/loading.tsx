import { CardSkeleton } from "@/components/ui/TableSkeleton";

export default function Loading() {
  return (
    <>
      <div className="mb-6">
        <div className="skeleton mb-2 h-7 w-40 rounded-lg" />
        <div className="skeleton h-4 w-56 rounded-lg" />
      </div>
      <div className="grid gap-4 lg:grid-cols-[1fr_280px]">
        <CardSkeleton lines={6} />
        <CardSkeleton lines={4} />
      </div>
    </>
  );
}
