"use client";

import { useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { deleteBranchAction } from "@/lib/mutations";
import { buttonClass } from "@/components/ui/Button";
import Link from "next/link";

export function BranchActions({ id, hasClients }: { id: string; hasClients: boolean }) {
  const router = useRouter();
  const searchParams = useSearchParams();
  const [deleting, setDeleting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleEdit = () => {
    const params = new URLSearchParams(searchParams.toString());
    params.set("edit", id);
    router.push(`/branches?${params.toString()}`);
  };

  const handleDelete = async () => {
    setError(null);
    if (!confirm("Delete this branch? Reassign or remove its clients first.")) return;
    setDeleting(true);
    const result = await deleteBranchAction(id);
    if (!result.ok) {
      setError(result.error ?? "Failed to delete branch");
    }
    setDeleting(false);
  };

  return (
    <div className="flex items-center gap-2">
      {error ? (
        <span className="text-2xs text-danger">{error}</span>
      ) : null}
      <button
        type="button"
        onClick={handleEdit}
        className="text-xs font-medium text-ink-3 transition-colors hover:text-brand"
      >
        Edit
      </button>
      <button
        type="button"
        onClick={handleDelete}
        disabled={deleting || hasClients}
        title={hasClients ? "Reassign clients before deleting" : "Delete branch"}
        className="text-xs font-medium text-ink-3 transition-colors hover:text-danger disabled:opacity-40 disabled:hover:text-ink-3"
      >
        {deleting ? "…" : "Delete"}
      </button>
    </div>
  );
}

export function ViewClientsLink({ branchId }: { branchId: string }) {
  return (
    <Link
      href={`/customers?branch=${branchId}`}
      className="text-xs font-medium text-brand transition-colors hover:underline"
    >
      View clients
    </Link>
  );
}
