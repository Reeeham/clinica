"use client";

import { useState, useRef, useEffect, useTransition } from "react";
import { Check, ChevronDown } from "lucide-react";
import {
  bookingStatusLabel,
  type BookingStatus,
  type Locale,
} from "@clinica/core";
import { cn } from "@/lib/cn";
import { L } from "@/lib/i18n";
import { Badge, type Tone } from "@/components/ui/Badge";
import { updateBookingStatusAction } from "@/lib/mutations";

const STATUS_TONE: Record<BookingStatus, Tone> = {
  pending: "warn",
  confirmed: "info",
  checked_in: "brand",
  in_progress: "success",
  completed: "neutral",
  no_show: "danger",
  cancelled: "muted",
};

const DOT_TONE: Record<BookingStatus, string> = {
  pending: "bg-warn",
  confirmed: "bg-info",
  checked_in: "bg-brand",
  in_progress: "bg-success",
  completed: "bg-ink-3",
  no_show: "bg-danger",
  cancelled: "bg-ink-4",
};

const ALL_STATUSES: BookingStatus[] = [
  "pending",
  "confirmed",
  "checked_in",
  "in_progress",
  "completed",
  "no_show",
  "cancelled",
];

export function StatusMenu({
  bookingId,
  status,
  locale,
  size = "sm",
}: {
  bookingId: string;
  status: BookingStatus;
  locale: Locale;
  size?: "sm" | "md";
}) {
  const [open, setOpen] = useState(false);
  const [current, setCurrent] = useState(status);
  const [pending, startTransition] = useTransition();
  const ref = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (!open) return;
    const onClick = (e: MouseEvent) => {
      if (!ref.current?.contains(e.target as Node)) setOpen(false);
    };
    document.addEventListener("mousedown", onClick);
    return () => document.removeEventListener("mousedown", onClick);
  }, [open]);

  const handleChange = (next: BookingStatus) => {
    setOpen(false);
    if (next === current) return;
    setCurrent(next);
    startTransition(async () => {
      const res = await updateBookingStatusAction(bookingId, next);
      if (!res.ok) {
        setCurrent(status);
      }
    });
  };

  return (
    <div ref={ref} className="relative">
      <button
        type="button"
        onClick={() => setOpen(o => !o)}
        disabled={pending}
        className={cn(
          "inline-flex items-center gap-1.5 rounded-md font-medium ring-1 ring-inset transition-colors",
          "hover:brightness-95 active:scale-[0.98]",
          size === "sm" ? "px-1.5 py-0.5 text-2xs" : "px-2 py-1 text-xs",
          pending && "opacity-60",
          TONE_CLASS[STATUS_TONE[current]],
        )}
      >
        <span className={cn("h-1.5 w-1.5 shrink-0 rounded-full", DOT_TONE[current], current === "in_progress" && "animate-pulse-soft")} />
        {L(bookingStatusLabel[current], locale)}
        <ChevronDown className="h-3 w-3 shrink-0 opacity-50" />
      </button>

      {open ? (
        <div className="absolute end-0 z-50 mt-1 w-44 overflow-hidden rounded-lg border border-line bg-surface shadow-pop">
          <ul className="py-1">
            {ALL_STATUSES.map(s => (
              <li key={s}>
                <button
                  type="button"
                  onClick={() => handleChange(s)}
                  className={cn(
                    "flex w-full items-center gap-2 px-3 py-1.5 text-start text-xs transition-colors hover:bg-brand-softer",
                    s === current && "bg-brand-soft",
                  )}
                >
                  <span className={cn("h-1.5 w-1.5 shrink-0 rounded-full", DOT_TONE[s])} />
                  <span className="flex-1 text-ink-2">{L(bookingStatusLabel[s], locale)}</span>
                  {s === current ? <Check className="h-3.5 w-3.5 text-brand" /> : null}
                </button>
              </li>
            ))}
          </ul>
        </div>
      ) : null}
    </div>
  );
}

const TONE_CLASS: Record<Tone, string> = {
  neutral: "bg-ink/[0.055] text-ink-2 ring-ink/[0.06]",
  brand: "bg-brand-soft text-brand-ink ring-brand-line",
  success: "bg-success-soft text-success ring-success-line",
  warn: "bg-warn-soft text-warn ring-warn-line",
  danger: "bg-danger-soft text-danger ring-danger-line",
  info: "bg-info-soft text-info ring-info-line",
  gold: "bg-gold-soft text-gold ring-gold-line",
  muted: "bg-transparent text-ink-3 ring-line-strong",
};
