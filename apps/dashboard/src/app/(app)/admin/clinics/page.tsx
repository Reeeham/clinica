"use client";

import { useState, useEffect } from "react";
import { useRouter } from "next/navigation";
import { Plus, Search, CheckCircle2, X } from "lucide-react";
import { PageHeader } from "@/components/ui/PageHeader";
import { Card, CardBody } from "@/components/ui/Card";
import { Badge } from "@/components/ui/Badge";
import { Button } from "@/components/ui/Button";
import { Field, Input } from "@/components/ui/Field";
import { Modal } from "@/components/ui/Modal";
import { Avatar } from "@/components/ui/Avatar";
import { fetchAdminClinicsAction, createClinicAction } from "./actions";
import type { AdminClinicData } from "@/lib/api";

export default function AdminClinicsPage() {
  const [clinics, setClinics] = useState<AdminClinicData[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState("");
  const [showForm, setShowForm] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const router = useRouter();

  useEffect(() => {
    loadClinics();
  }, []);

  const loadClinics = async () => {
    setLoading(true);
    try {
      const data = await fetchAdminClinicsAction();
      setClinics(data.items);
    } catch (e: any) {
      setError(e.message ?? "Failed to load clinics");
    } finally {
      setLoading(false);
    }
  };

  const handleSearch = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const data = await fetchAdminClinicsAction(search || undefined);
      setClinics(data.items);
    } catch {
      setClinics([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <>
      <PageHeader
        title="Clinics"
        subtitle="Manage all clinics on the platform"
      />

      <div className="mb-4 flex items-center justify-between gap-3">
        <form onSubmit={handleSearch} className="flex items-center gap-2">
          <div className="relative">
            <Search className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-ink-4" />
            <Input
              type="text"
              placeholder="Search clinics..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              className="w-64 pl-9"
            />
          </div>
          <Button variant="secondary" size="md" type="submit">
            Search
          </Button>
        </form>
        <Button variant="primary" size="md" onClick={() => setShowForm(true)}>
          <Plus className="h-4 w-4" />
          New Clinic
        </Button>
      </div>

      {error ? (
        <Card>
          <CardBody dense>
            <p className="text-sm text-danger">{error}</p>
          </CardBody>
        </Card>
      ) : null}

      {loading ? (
        <Card>
          <CardBody dense>
            <p className="text-sm text-ink-3">Loading clinics…</p>
          </CardBody>
        </Card>
      ) : clinics.length === 0 ? (
        <Card>
          <CardBody dense>
            <p className="text-sm text-ink-3">No clinics found.</p>
          </CardBody>
        </Card>
      ) : (
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {clinics.map((clinic) => (
            <Card key={clinic.id}>
              <CardBody dense className="space-y-3">
                <div className="flex items-start justify-between gap-2">
                  <div className="flex items-center gap-2.5">
                    <Avatar
                      initials={clinic.nameEn.slice(0, 2).toUpperCase()}
                      color={clinic.plan === "growth" ? "#7A2F5F" : "#2B5FA8"}
                      size="sm"
                    />
                    <div className="min-w-0">
                      <p className="truncate text-sm font-semibold text-ink">
                        {clinic.nameEn}
                      </p>
                      <p className="truncate text-2xs text-ink-4">
                        {clinic.slug} · {clinic.areaEn}, {clinic.cityEn}
                      </p>
                    </div>
                  </div>
                  {clinic.verified ? (
                    <CheckCircle2 className="h-4 w-4 shrink-0 text-success" />
                  ) : null}
                </div>

                <div className="flex flex-wrap items-center gap-1.5">
                  <Badge tone="brand" size="sm">
                    {clinic.plan}
                  </Badge>
                  <Badge tone="neutral" size="sm">
                    {clinic.customerCount} clients
                  </Badge>
                  <Badge tone="neutral" size="sm">
                    {clinic.bookingCount} bookings
                  </Badge>
                </div>

                <div className="flex items-center gap-2 text-2xs text-ink-4">
                  <span>{clinic.phone}</span>
                  <span className="h-1 w-1 rounded-full bg-ink-4" />
                  <span>{clinic.ownerCount} owner(s)</span>
                </div>

                <div className="pt-1">
                  <Button
                    variant="secondary"
                    size="sm"
                    onClick={async () => {
                      // set cookie to scope subsequent requests via X-Clinic-Id
                      document.cookie = `admin_active_clinic=${clinic.id}; path=/; SameSite=Lax`;
                      router.push("/");
                    }}
                  >
                    Manage this clinic
                  </Button>
                </div>
              </CardBody>
            </Card>
          ))}
        </div>
      )}

      {showForm ? (
        <CreateClinicModal
          onClose={() => setShowForm(false)}
          onCreated={() => {
            setShowForm(false);
            loadClinics();
          }}
        />
      ) : null}
    </>
  );
}

function CreateClinicModal({
  onClose,
  onCreated,
}: {
  onClose: () => void;
  onCreated: () => void;
}) {
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [form, setForm] = useState({
    slug: "",
    nameEn: "",
    nameAr: "",
    taglineEn: "",
    taglineAr: "",
    cityEn: "Cairo",
    cityAr: "القاهرة",
    areaEn: "",
    areaAr: "",
    addressEn: "",
    addressAr: "",
    phone: "",
    whatsapp: "",
    ownerNameEn: "",
    ownerNameAr: "",
    ownerPhone: "",
    ownerEmail: "",
    ownerPassword: "",
  });

  const set = (key: string, value: string) =>
    setForm((prev) => ({ ...prev, [key]: value }));

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSaving(true);
    setError(null);
    try {
      await createClinicAction(form);
      onCreated();
    } catch (err: any) {
      setError(err.message ?? "Failed to create clinic");
    } finally {
      setSaving(false);
    }
  };

  return (
    <Modal open onClose={onClose} title="Create New Clinic" size="lg">
      <form onSubmit={handleSubmit} className="space-y-4">
        {error ? (
          <p className="rounded-lg bg-danger/10 px-3 py-2 text-xs font-medium text-danger">
            {error}
          </p>
        ) : null}

        <div className="grid gap-4 sm:grid-cols-2">
          <Field label="Clinic Slug">
            <Input
              required
              placeholder="nour-aesthetics"
              value={form.slug}
              onChange={(e) => set("slug", e.target.value)}
            />
          </Field>
          <Field label="Phone">
            <Input
              required
              placeholder="0223030404"
              value={form.phone}
              onChange={(e) => set("phone", e.target.value)}
            />
          </Field>
        </div>

        <div className="grid gap-4 sm:grid-cols-2">
          <Field label="Clinic Name (EN)">
            <Input
              required
              value={form.nameEn}
              onChange={(e) => set("nameEn", e.target.value)}
            />
          </Field>
          <Field label="Clinic Name (AR)">
            <Input
              required
              dir="rtl"
              value={form.nameAr}
              onChange={(e) => set("nameAr", e.target.value)}
            />
          </Field>
        </div>

        <div className="grid gap-4 sm:grid-cols-2">
          <Field label="Tagline (EN)">
            <Input
              value={form.taglineEn}
              onChange={(e) => set("taglineEn", e.target.value)}
            />
          </Field>
          <Field label="Tagline (AR)">
            <Input
              dir="rtl"
              value={form.taglineAr}
              onChange={(e) => set("taglineAr", e.target.value)}
            />
          </Field>
        </div>

        <div className="grid gap-4 sm:grid-cols-2">
          <Field label="Area (EN)">
            <Input
              required
              value={form.areaEn}
              onChange={(e) => set("areaEn", e.target.value)}
            />
          </Field>
          <Field label="Area (AR)">
            <Input
              required
              dir="rtl"
              value={form.areaAr}
              onChange={(e) => set("areaAr", e.target.value)}
            />
          </Field>
        </div>

        <div className="grid gap-4 sm:grid-cols-2">
          <Field label="Address (EN)">
            <Input
              value={form.addressEn}
              onChange={(e) => set("addressEn", e.target.value)}
            />
          </Field>
          <Field label="Address (AR)">
            <Input
              dir="rtl"
              value={form.addressAr}
              onChange={(e) => set("addressAr", e.target.value)}
            />
          </Field>
        </div>

        <div className="border-t border-line pt-4">
          <p className="mb-3 text-sm font-semibold text-ink">Owner Account</p>
          <div className="grid gap-4 sm:grid-cols-2">
            <Field label="Owner Name (EN)">
              <Input
                required
                value={form.ownerNameEn}
                onChange={(e) => set("ownerNameEn", e.target.value)}
              />
            </Field>
            <Field label="Owner Name (AR)">
              <Input
                required
                dir="rtl"
                value={form.ownerNameAr}
                onChange={(e) => set("ownerNameAr", e.target.value)}
              />
            </Field>
          </div>
          <div className="mt-4 grid gap-4 sm:grid-cols-2">
            <Field label="Owner Phone">
              <Input
                required
                value={form.ownerPhone}
                onChange={(e) => set("ownerPhone", e.target.value)}
              />
            </Field>
            <Field label="Owner Email">
              <Input
                required
                type="email"
                value={form.ownerEmail}
                onChange={(e) => set("ownerEmail", e.target.value)}
              />
            </Field>
          </div>
          <div className="mt-4">
            <Field label="Owner Password">
              <Input
                required
                type="password"
                value={form.ownerPassword}
                onChange={(e) => set("ownerPassword", e.target.value)}
              />
            </Field>
          </div>
        </div>

        <div className="flex items-center justify-end gap-2 pt-2">
          <Button variant="secondary" size="md" type="button" onClick={onClose}>
            Cancel
          </Button>
          <Button variant="primary" size="md" type="submit" disabled={saving}>
            {saving ? "Creating…" : "Create Clinic"}
          </Button>
        </div>
      </form>
    </Modal>
  );
}
