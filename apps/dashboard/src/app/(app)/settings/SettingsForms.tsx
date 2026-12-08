"use client";

import { useState, useEffect } from "react";
import {
  formatPhone,
  type ServiceCategory,
} from "@clinica/core";
import { Star, MapPin, BadgeCheck, Globe, Bell, Send } from "lucide-react";
import { Card, CardBody, CardHeader } from "@/components/ui/Card";
import { Badge } from "@/components/ui/Badge";
import { Field, Input, Textarea, Switch } from "@/components/ui/Field";
import { Button } from "@/components/ui/Button";
import { CategoryBadge } from "@/components/domain/StatusBadge";
import { useLocale } from "@/lib/locale-client";
import {
  updateSettingsProfile,
  updateSettingsHours,
  createRoom,
  deleteRoom,
  fetchReminderSettings,
  updateReminderSettings,
  dispatchReminders,
  type ReminderSettingsData,
} from "@/lib/api";
import type { ClinicData } from "@/lib/data";

const DAYS_EN = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
const DAYS_AR = ["الأحد", "الإثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة", "السبت"];

interface SettingsFormsProps {
  tab: string;
  clinic: ClinicData;
}

export function SettingsForms({ tab, clinic }: SettingsFormsProps) {
  const { locale, t } = useLocale();
  if (tab === "profile") return <ProfileForm clinic={clinic} t={t} />;
  if (tab === "hours") return <HoursForm clinic={clinic} locale={locale} t={t} />;
  if (tab === "rooms") return <RoomsManager clinic={clinic} locale={locale} t={t} />;
  if (tab === "app") return <AppPreview clinic={clinic} locale={locale} t={t} />;
  if (tab === "reminders") return <ReminderSettings t={t} />;
  if (tab === "plan") return <PlanInfo clinic={clinic} t={t} />;
  return null;
}

// ─── Profile Form ───

function ProfileForm({ clinic, t }: { clinic: ClinicData; t: ReturnType<typeof useLocale>["t"] }) {
  const [saving, setSaving] = useState(false);
  const [saved, setSaved] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleSave = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setSaving(true);
    setError(null);
    setSaved(false);
    try {
      const formData = new FormData(e.currentTarget);
      const body = {
        nameEn: formData.get("nameEn"),
        nameAr: formData.get("nameAr"),
        taglineEn: formData.get("taglineEn"),
        taglineAr: formData.get("taglineAr"),
        aboutEn: formData.get("aboutEn"),
        aboutAr: formData.get("aboutAr"),
        addressEn: formData.get("addressEn"),
        addressAr: formData.get("addressAr"),
        areaEn: formData.get("areaEn"),
        areaAr: formData.get("areaAr"),
        cityEn: formData.get("cityEn"),
        cityAr: formData.get("cityAr"),
        phone: formData.get("phone"),
        whatsapp: formData.get("whatsapp"),
      };
      await updateSettingsProfile(body);
      setSaved(true);
      setTimeout(() => setSaved(false), 3000);
    } catch (e: any) {
      setError(e.message ?? "Failed to save");
    } finally {
      setSaving(false);
    }
  };

  return (
    <form onSubmit={handleSave} className="grid gap-5 lg:grid-cols-2">
      <Card>
        <CardHeader title={t("settings.english")} dense />
        <CardBody dense className="space-y-4">
          <Field label={t("settings.name")}>
            <Input name="nameEn" defaultValue={clinic.nameEn} />
          </Field>
          <Field label={t("settings.tagline")}>
            <Input name="taglineEn" defaultValue={clinic.taglineEn} />
          </Field>
          <Field label={t("settings.about")}>
            <Textarea name="aboutEn" rows={4} defaultValue={clinic.aboutEn} />
          </Field>
          <Field label={t("settings.address")}>
            <Input name="addressEn" defaultValue={clinic.addressEn} />
          </Field>
          <div className="grid grid-cols-2 gap-3">
            <Field label={t("settings.area")}>
              <Input name="areaEn" defaultValue={clinic.areaEn} />
            </Field>
            <Field label={t("settings.city")}>
              <Input name="cityEn" defaultValue={clinic.cityEn} />
            </Field>
          </div>
        </CardBody>
      </Card>

      <Card>
        <CardHeader title={t("settings.arabic")} dense />
        <CardBody dense className="space-y-4">
          <Field label={t("settings.name")}>
            <Input dir="rtl" name="nameAr" defaultValue={clinic.nameAr} />
          </Field>
          <Field label={t("settings.tagline")}>
            <Input dir="rtl" name="taglineAr" defaultValue={clinic.taglineAr} />
          </Field>
          <Field label={t("settings.about")}>
            <Textarea dir="rtl" name="aboutAr" rows={4} defaultValue={clinic.aboutAr} />
          </Field>
          <Field label={t("settings.address")}>
            <Input dir="rtl" name="addressAr" defaultValue={clinic.addressAr} />
          </Field>
          <div className="grid grid-cols-2 gap-3">
            <Field label={t("settings.area")}>
              <Input dir="rtl" name="areaAr" defaultValue={clinic.areaAr} />
            </Field>
            <Field label={t("settings.city")}>
              <Input dir="rtl" name="cityAr" defaultValue={clinic.cityAr} />
            </Field>
          </div>
        </CardBody>
      </Card>

      <Card className="lg:col-span-2">
        <CardHeader title="Contact" dense />
        <CardBody dense className="grid gap-4 sm:grid-cols-2">
          <Field label={t("common.phone")}>
            <Input name="phone" defaultValue={formatPhone(clinic.phone)} />
          </Field>
          <Field label="WhatsApp">
            <Input name="whatsapp" defaultValue={formatPhone(clinic.whatsapp)} />
          </Field>
        </CardBody>
      </Card>

      <div className="lg:col-span-2 flex items-center justify-end gap-3">
        {error && <span className="text-xs font-medium text-danger">{error}</span>}
        {saved && <span className="text-xs font-medium text-success">Saved!</span>}
        <Button variant="primary" size="md" type="submit" disabled={saving}>
          {saving ? "…" : t("action.saveChanges")}
        </Button>
      </div>
    </form>
  );
}

// ─── Hours Form ───

function HoursForm({ clinic, locale, t }: { clinic: ClinicData; locale: "en" | "ar"; t: ReturnType<typeof useLocale>["t"] }) {
  const [hours, setHours] = useState(() => {
    const existing = clinic.hours ?? [];
    const map = new Map(existing.map((h) => [h.day, h]));
    return Array.from({ length: 7 }, (_, day) => {
      const found = map.get(day);
      return found ?? { day, open: null as string | null, close: null as string | null };
    });
  });
  const [saving, setSaving] = useState(false);
  const [saved, setSaved] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const dayLabels = locale === "ar" ? DAYS_AR : DAYS_EN;

  const toggleDay = (day: number, enabled: boolean) => {
    setHours(hours.map((h) =>
      h.day === day
        ? enabled
          ? { ...h, open: h.open ?? "10:00", close: h.close ?? "20:00" }
          : { ...h, open: null, close: null }
        : h,
    ));
  };

  const updateTime = (day: number, field: "open" | "close", value: string) => {
    setHours(hours.map((h) => (h.day === day ? { ...h, [field]: value } : h)));
  };

  const handleSave = async () => {
    setSaving(true);
    setError(null);
    setSaved(false);
    try {
      await updateSettingsHours(hours);
      setSaved(true);
      setTimeout(() => setSaved(false), 3000);
    } catch (e: any) {
      setError(e.message ?? "Failed to save");
    } finally {
      setSaving(false);
    }
  };

  return (
    <Card>
      <CardHeader title={t("settings.tab.hours")} hint={t("settings.hoursHint")} dense />
      <CardBody dense>
        <div className="space-y-2">
          {hours.map((h) => (
            <div
              key={h.day}
              className="flex items-center justify-between gap-4 rounded-lg border border-line px-4 py-3"
            >
              <span className="text-sm font-medium text-ink">{dayLabels[h.day]}</span>
              {h.open ? (
                <div className="flex items-center gap-3">
                  <input
                    type="time"
                    value={h.open}
                    onChange={(e) => updateTime(h.day, "open", e.target.value)}
                    className="rounded border border-line bg-surface px-2 py-1 text-sm tabular-nums text-ink-2"
                  />
                  <span className="text-sm text-ink-4">—</span>
                  <input
                    type="time"
                    value={h.close ?? ""}
                    onChange={(e) => updateTime(h.day, "close", e.target.value)}
                    className="rounded border border-line bg-surface px-2 py-1 text-sm tabular-nums text-ink-2"
                  />
                  <Switch checked onChange={(v) => toggleDay(h.day, v)} />
                </div>
              ) : (
                <div className="flex items-center gap-3">
                  <Badge tone="muted" size="sm">
                    {t("settings.closed")}
                  </Badge>
                  <Switch checked={false} onChange={(v) => toggleDay(h.day, v)} />
                </div>
              )}
            </div>
          ))}
        </div>
      </CardBody>
      <div className="flex items-center justify-end gap-3 border-t border-line px-5 py-3">
        {error && <span className="text-xs font-medium text-danger">{error}</span>}
        {saved && <span className="text-xs font-medium text-success">Saved!</span>}
        <Button variant="primary" size="md" onClick={handleSave} disabled={saving}>
          {saving ? "…" : t("action.saveChanges")}
        </Button>
      </div>
    </Card>
  );
}

// ─── Rooms Manager ───

function RoomsManager({ clinic, locale, t }: { clinic: ClinicData; locale: "en" | "ar"; t: ReturnType<typeof useLocale>["t"] }) {
  const [rooms, setRooms] = useState(clinic.rooms);
  const [showForm, setShowForm] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleDelete = async (id: string) => {
    if (!confirm("Delete this room?")) return;
    try {
      await deleteRoom(id);
      setRooms(rooms.filter((r) => r.id !== id));
    } catch (e: any) {
      alert(e.message ?? "Failed to delete room");
    }
  };

  const handleCreate = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setSaving(true);
    setError(null);
    try {
      const formData = new FormData(e.currentTarget);
      const body = {
        nameEn: formData.get("nameEn"),
        nameAr: formData.get("nameAr") || formData.get("nameEn"),
        supports: (formData.get("supports") as string)
          .split(",")
          .map((s) => s.trim())
          .filter(Boolean),
      };
      const created = await createRoom(body);
      setRooms([...rooms, created]);
      setShowForm(false);
      (e.target as HTMLFormElement).reset();
    } catch (e: any) {
      setError(e.message ?? "Failed to create room");
    } finally {
      setSaving(false);
    }
  };

  return (
    <Card flush>
      <CardHeader
        title={t("settings.tab.rooms")}
        dense
        action={
          <Button variant="soft" size="sm" onClick={() => setShowForm(!showForm)}>
            {showForm ? "Cancel" : "Add Room"}
          </Button>
        }
      />
      {showForm && (
        <form onSubmit={handleCreate} className="space-y-3 border-b border-line px-5 py-4">
          <div className="grid gap-3 sm:grid-cols-2">
            <Field label="Name (English)">
              <Input name="nameEn" required />
            </Field>
            <Field label="Name (Arabic)">
              <Input name="nameAr" dir="rtl" />
            </Field>
          </div>
          <Field label="Supports (comma-separated categories)">
            <Input name="supports" placeholder="Laser, Skin, Injectables" />
          </Field>
          {error && <p className="text-xs text-danger">{error}</p>}
          <Button variant="primary" size="sm" type="submit" disabled={saving}>
            {saving ? "…" : "Create Room"}
          </Button>
        </form>
      )}
      <div className="divide-y divide-line">
        {rooms.map((room) => (
          <div key={room.id} className="flex items-center justify-between gap-4 px-5 py-4">
            <div>
              <p className="text-sm font-semibold text-ink">
                {locale === "ar" ? room.nameAr : room.nameEn}
              </p>
              <div className="mt-1.5 flex flex-wrap gap-1.5">
                {room.supports.map((cat) => (
                  <CategoryBadge key={cat} category={cat as ServiceCategory} locale={locale} />
                ))}
              </div>
            </div>
            <div className="flex items-center gap-3">
              <Badge tone="success" size="sm">Active</Badge>
              <button
                onClick={() => handleDelete(room.id)}
                className="text-xs text-danger hover:underline"
              >
                Delete
              </button>
            </div>
          </div>
        ))}
        {rooms.length === 0 && (
          <div className="px-5 py-8 text-center text-sm text-ink-3">No rooms configured.</div>
        )}
      </div>
    </Card>
  );
}

// ─── App Preview (read-only) ───

function AppPreview({ clinic, locale, t }: { clinic: ClinicData; locale: "en" | "ar"; t: ReturnType<typeof useLocale>["t"] }) {
  return (
    <div className="grid gap-5 lg:grid-cols-2">
      <Card>
        <CardHeader title={t("catalog.appPreview")} hint={t("catalog.appPreviewHint")} dense />
        <CardBody dense className="space-y-4">
          <div
            className="rounded-xl p-5 text-white"
            style={{
              background: `linear-gradient(135deg, ${clinic.palette[0]}, ${clinic.palette[1]})`,
            }}
          >
            <div className="flex items-start justify-between gap-3">
              <div>
                <p className="text-lg font-bold">
                  {locale === "ar" ? clinic.nameAr : clinic.nameEn}
                </p>
                <p className="mt-0.5 text-sm text-white/80">
                  {locale === "ar" ? clinic.taglineAr : clinic.taglineEn}
                </p>
              </div>
              {clinic.verified ? (
                <BadgeCheck className="h-5 w-5 shrink-0 text-white/90" />
              ) : null}
            </div>
            <div className="mt-4 flex items-center gap-4 text-sm">
              <span className="flex items-center gap-1">
                <Star className="h-4 w-4 fill-current" />
                {clinic.rating.toFixed(1)}
              </span>
              <span className="text-white/70">
                {t("settings.reviews", { count: clinic.reviewCount })}
              </span>
            </div>
            <div className="mt-3 flex items-center gap-2 text-sm text-white/80">
              <MapPin className="h-4 w-4" />
              {locale === "ar" ? clinic.areaAr : clinic.areaEn}, {locale === "ar" ? clinic.cityAr : clinic.cityEn}
            </div>
          </div>

          <div>
            <p className="mb-2 text-xs font-semibold text-ink-3">{t("settings.amenities")}</p>
            <div className="flex flex-wrap gap-1.5">
              {clinic.specialties.map((amenity, i) => (
                <Badge key={i} tone="neutral" size="sm">
                  {amenity}
                </Badge>
              ))}
            </div>
          </div>
        </CardBody>
      </Card>

      <Card>
        <CardHeader title={t("settings.language")} hint={t("settings.languageHint")} dense />
        <CardBody dense className="space-y-4">
          <Field label={t("settings.language")}>
            <div className="flex items-center gap-2">
              <Button variant="soft" size="sm">
                <Globe className="h-4 w-4" />
                English
              </Button>
              <Button variant="secondary" size="sm">
                <Globe className="h-4 w-4" />
                العربية
              </Button>
            </div>
          </Field>
          <Field label={t("common.phone")}>
            <Input defaultValue={formatPhone(clinic.phone)} readOnly />
          </Field>
          <Field label="WhatsApp">
            <Input defaultValue={formatPhone(clinic.whatsapp)} readOnly />
          </Field>
        </CardBody>
      </Card>
    </div>
  );
}

// ─── Plan Info (read-only) ───

function PlanInfo({ clinic, t }: { clinic: ClinicData; t: ReturnType<typeof useLocale>["t"] }) {
  return (
    <div className="grid gap-5 lg:grid-cols-2">
      <Card>
        <CardHeader title={t("settings.plan")} hint={t("settings.planHint")} dense />
        <CardBody dense className="space-y-4">
          <div className="flex items-center justify-between gap-3">
            <span className="text-sm font-semibold text-ink">
              {clinic.plan === "growth"
                ? "Growth"
                : clinic.plan === "enterprise"
                  ? "Enterprise"
                  : "Starter"}
            </span>
            <Badge tone="brand" size="sm">
              {clinic.plan}
            </Badge>
          </div>
          <div className="flex items-center justify-between gap-3 border-t border-line pt-3">
            <span className="text-xs text-ink-3">{t("settings.feeRate")}</span>
            <span className="text-sm font-semibold text-ink-2">2%</span>
          </div>
          <div className="flex items-center justify-between gap-3">
            <span className="text-xs text-ink-3">{t("settings.rating")}</span>
            <span className="flex items-center gap-1 text-sm font-semibold text-ink-2">
              <Star className="h-4 w-4 text-gold" />
              {clinic.rating.toFixed(1)}
            </span>
          </div>
        </CardBody>
      </Card>

      <Card>
        <CardHeader title={t("settings.tab.plan")} dense />
        <CardBody dense className="space-y-3">
          <Button variant="secondary" size="md" className="w-full">
            {t("action.copyLink")}
          </Button>
        </CardBody>
      </Card>
    </div>
  );
}

// ─── Reminder Settings ───

function ReminderSettings({ t }: { t: ReturnType<typeof useLocale>["t"] }) {
  const [settings, setSettings] = useState<ReminderSettingsData | null>(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [saved, setSaved] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [dispatching, setDispatching] = useState(false);
  const [dispatchResult, setDispatchResult] = useState<string | null>(null);

  useEffect(() => {
    fetchReminderSettings()
      .then((data) => { setSettings(data); setLoading(false); })
      .catch(() => { setError("Failed to load reminder settings"); setLoading(false); });
  }, []);

  const handleSave = async () => {
    if (!settings) return;
    setSaving(true);
    setError(null);
    setSaved(false);
    try {
      await updateReminderSettings(settings);
      setSaved(true);
      setTimeout(() => setSaved(false), 2000);
    } catch (e: any) {
      setError(e.message ?? "Failed to save settings");
    } finally {
      setSaving(false);
    }
  };

  const handleDispatch = async () => {
    setDispatching(true);
    setDispatchResult(null);
    setError(null);
    try {
      const result = await dispatchReminders();
      setDispatchResult(`${result.sent} sent, ${result.skipped} skipped, ${result.failed} failed`);
    } catch (e: any) {
      setError(e.message ?? "Failed to dispatch reminders");
    } finally {
      setDispatching(false);
    }
  };

  if (loading) {
    return (
      <Card>
        <CardBody dense>
          <p className="text-sm text-ink-3">Loading reminder settings…</p>
        </CardBody>
      </Card>
    );
  }

  if (!settings) {
    return (
      <Card>
        <CardBody dense>
          <p className="text-sm text-ink-3">Unable to load reminder settings.</p>
        </CardBody>
      </Card>
    );
  }

  return (
    <div className="space-y-5">
      <Card>
        <CardHeader title="WhatsApp Auto-Reminders" dense />
        <CardBody dense className="space-y-4">
          {error ? (
            <p className="rounded-lg bg-danger/10 px-3 py-2 text-xs font-medium text-danger">{error}</p>
          ) : null}
          {saved ? (
            <p className="rounded-lg bg-success/10 px-3 py-2 text-xs font-medium text-success">Settings saved successfully.</p>
          ) : null}

          <div className="flex items-center justify-between gap-3">
            <div className="flex items-center gap-2">
              <Bell className="h-4 w-4 text-ink-4" />
              <span className="text-sm font-medium text-ink">Enable auto reminders</span>
            </div>
            <Switch
              checked={settings.remindersEnabled}
              onChange={(val) => setSettings({ ...settings, remindersEnabled: val })}
            />
          </div>

          <Field label="Send reminders at (hour, 24h format)">
            <Input
              type="number"
              min={0}
              max={23}
              value={settings.reminderHour}
              onChange={(e) => setSettings({ ...settings, reminderHour: +e.target.value })}
            />
            <p className="mt-1 text-2xs text-ink-4">
              Reminders are sent the day before the appointment at this hour.
            </p>
          </Field>

          <div className="flex items-center gap-2 pt-2">
            <Button variant="primary" size="md" onClick={handleSave} disabled={saving}>
              {saving ? "Saving…" : "Save Settings"}
            </Button>
            <Button
              variant="secondary"
              size="md"
              onClick={handleDispatch}
              disabled={dispatching || !settings.remindersEnabled}
            >
              <Send className="h-4 w-4" />
              {dispatching ? "Sending…" : "Send Now"}
            </Button>
            {dispatchResult ? (
              <span className="text-xs font-medium text-ink-2">{dispatchResult}</span>
            ) : null}
          </div>
        </CardBody>
      </Card>

      <Card>
        <CardHeader title="Message Template (English)" dense />
        <CardBody dense>
          <Textarea
            rows={8}
            value={settings.reminderTemplateEn}
            onChange={(e) => setSettings({ ...settings, reminderTemplateEn: e.target.value })}
          />
          <p className="mt-2 text-2xs text-ink-4">
            Placeholders: {"{client_name}, {date}, {time}, {service}, {employee}, {clinic_name}"}
          </p>
        </CardBody>
      </Card>

      <Card>
        <CardHeader title="Message Template (Arabic)" dense />
        <CardBody dense>
          <Textarea
            rows={8}
            value={settings.reminderTemplateAr}
            onChange={(e) => setSettings({ ...settings, reminderTemplateAr: e.target.value })}
            dir="rtl"
          />
          <p className="mt-2 text-2xs text-ink-4">
            المتغيرات: {"{client_name}, {date}, {time}, {service}, {employee}, {clinic_name}"}
          </p>
        </CardBody>
      </Card>

      <Card>
        <CardHeader title="How it works" dense />
        <CardBody dense className="space-y-2">
          <p className="text-xs text-ink-3">
            <span className="font-medium text-ink-2">1.</span> The system checks every 30 minutes for bookings happening tomorrow.
          </p>
          <p className="text-xs text-ink-3">
            <span className="font-medium text-ink-2">2.</span> A WhatsApp message is sent automatically to each client with a reminder.
          </p>
          <p className="text-xs text-ink-3">
            <span className="font-medium text-ink-2">3.</span> Clients reply <span className="font-medium text-ink-2">1</span> to confirm or <span className="font-medium text-ink-2">2</span> to cancel.
          </p>
          <p className="text-xs text-ink-3">
            <span className="font-medium text-ink-2">4.</span> The booking status updates automatically — no employee action needed.
          </p>
        </CardBody>
      </Card>
    </div>
  );
}
