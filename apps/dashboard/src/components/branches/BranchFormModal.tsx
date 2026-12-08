"use client";

import { useState, useEffect } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { Modal } from "@/components/ui/Modal";
import { Field, Input } from "@/components/ui/Field";
import { Button } from "@/components/ui/Button";
import { createBranchAction, updateBranchAction } from "@/lib/mutations";
import type { BranchData } from "@/lib/api";

export function BranchFormModal({ branches }: { branches: BranchData[] }) {
  const router = useRouter();
  const searchParams = useSearchParams();
  const open = searchParams.get("new") === "1" || searchParams.get("edit") !== null;
  const editId = searchParams.get("edit");
  const editing = editId ? branches.find((b) => b.id === editId) : undefined;

  const [form, setForm] = useState({
    nameEn: "",
    nameAr: "",
    cityEn: "",
    cityAr: "",
    areaEn: "",
    areaAr: "",
    addressEn: "",
    addressAr: "",
    phone: "",
  });
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!open) return;
    if (editing) {
      setForm({
        nameEn: editing.nameEn,
        nameAr: editing.nameAr,
        cityEn: editing.cityEn ?? "",
        cityAr: editing.cityAr ?? "",
        areaEn: editing.areaEn ?? "",
        areaAr: editing.areaAr ?? "",
        addressEn: editing.addressEn ?? "",
        addressAr: editing.addressAr ?? "",
        phone: editing.phone ?? "",
      });
    } else {
      setForm({
        nameEn: "", nameAr: "", cityEn: "", cityAr: "",
        areaEn: "", areaAr: "", addressEn: "", addressAr: "", phone: "",
      });
    }
    setError(null);
  }, [open, editing]);

  const handleClose = () => {
    const params = new URLSearchParams(searchParams.toString());
    params.delete("new");
    params.delete("edit");
    const qs = params.toString();
    router.push(qs ? `/branches?${qs}` : "/branches");
  };

  const handleSubmit = async () => {
    setError(null);
    if (!form.nameEn.trim()) {
      setError("Branch name (English) is required");
      return;
    }
    setSaving(true);
    try {
      const body = {
        nameEn: form.nameEn,
        nameAr: form.nameAr || form.nameEn,
        cityEn: form.cityEn || null,
        cityAr: form.cityAr || null,
        areaEn: form.areaEn || null,
        areaAr: form.areaAr || null,
        addressEn: form.addressEn || null,
        addressAr: form.addressAr || null,
        phone: form.phone || null,
      };
      const result = editing
        ? await updateBranchAction(editing.id, body)
        : await createBranchAction(body);
      if (!result.ok) {
        setError(result.error ?? "Failed to save branch");
        return;
      }
      router.refresh();
      handleClose();
    } catch (e: any) {
      setError(e.message ?? "Failed to save branch");
    } finally {
      setSaving(false);
    }
  };

  return (
    <Modal
      open={open}
      onClose={handleClose}
      title={editing ? "Edit branch" : "New branch"}
      size="lg"
      footer={
        <>
          <Button variant="ghost" onClick={handleClose}>Cancel</Button>
          <Button variant="primary" onClick={handleSubmit} disabled={saving}>
            {saving ? "Saving…" : "Save"}
          </Button>
        </>
      }
    >
      {error ? (
        <p className="mb-4 rounded-lg bg-danger/10 px-3 py-2 text-xs font-medium text-danger">{error}</p>
      ) : null}
      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="Name (English)" required>
          <Input value={form.nameEn} onChange={e => setForm({ ...form, nameEn: e.target.value })} />
        </Field>
        <Field label="Name (Arabic)">
          <Input value={form.nameAr} onChange={e => setForm({ ...form, nameAr: e.target.value })} dir="rtl" />
        </Field>
        <Field label="City (English)">
          <Input value={form.cityEn} onChange={e => setForm({ ...form, cityEn: e.target.value })} />
        </Field>
        <Field label="City (Arabic)">
          <Input value={form.cityAr} onChange={e => setForm({ ...form, cityAr: e.target.value })} dir="rtl" />
        </Field>
        <Field label="Area (English)">
          <Input value={form.areaEn} onChange={e => setForm({ ...form, areaEn: e.target.value })} />
        </Field>
        <Field label="Area (Arabic)">
          <Input value={form.areaAr} onChange={e => setForm({ ...form, areaAr: e.target.value })} dir="rtl" />
        </Field>
        <Field label="Address (English)" className="sm:col-span-2">
          <Input value={form.addressEn} onChange={e => setForm({ ...form, addressEn: e.target.value })} />
        </Field>
        <Field label="Address (Arabic)" className="sm:col-span-2">
          <Input value={form.addressAr} onChange={e => setForm({ ...form, addressAr: e.target.value })} dir="rtl" />
        </Field>
        <Field label="Phone">
          <Input value={form.phone} onChange={e => setForm({ ...form, phone: e.target.value })} placeholder="+20..." />
        </Field>
      </div>
    </Modal>
  );
}
