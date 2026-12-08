import { TableWrap, THead, TH, TBody, TR, TD } from "./Table";

export function TableSkeleton({ columns = 5, rows = 8 }: { columns?: number; rows?: number }) {
  return (
    <TableWrap>
      <THead>
        {Array.from({ length: columns }).map((_, i) => (
          <TH key={i}>
            <div className="skeleton h-3 w-16" />
          </TH>
        ))}
      </THead>
      <TBody>
        {Array.from({ length: rows }).map((_, r) => (
          <TR key={r}>
            {Array.from({ length: columns }).map((_, c) => (
              <TD key={c}>
                <div className="skeleton h-4 w-full" style={{ maxWidth: `${60 + ((r + c) % 4) * 20}%` }} />
              </TD>
            ))}
          </TR>
        ))}
      </TBody>
    </TableWrap>
  );
}

export function PageSkeleton({ title = true }: { title?: boolean }) {
  return (
    <>
      {title ? (
        <div className="mb-6">
          <div className="skeleton mb-2 h-7 w-48 rounded-lg" />
          <div className="skeleton h-4 w-72 rounded-lg" />
        </div>
      ) : null}
      <div className="rounded-xl border border-line bg-surface">
        <TableSkeleton />
      </div>
    </>
  );
}

export function CardSkeleton({ lines = 4 }: { lines?: number }) {
  return (
    <div className="rounded-xl border border-line bg-surface p-4">
      {Array.from({ length: lines }).map((_, i) => (
        <div key={i} className="mb-3 flex items-center gap-3 last:mb-0">
          <div className="skeleton h-8 w-8 rounded-full" />
          <div className="flex-1 space-y-1.5">
            <div className="skeleton h-3 w-32 rounded-lg" />
            <div className="skeleton h-2.5 w-20 rounded-lg" />
          </div>
          <div className="skeleton h-3 w-12 rounded-lg" />
        </div>
      ))}
    </div>
  );
}

export function StatGridSkeleton({ count = 4 }: { count?: number }) {
  return (
    <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
      {Array.from({ length: count }).map((_, i) => (
        <div key={i} className="rounded-xl border border-line bg-surface p-4">
          <div className="skeleton mb-3 h-3 w-20 rounded-lg" />
          <div className="skeleton h-7 w-28 rounded-lg" />
        </div>
      ))}
    </div>
  );
}
