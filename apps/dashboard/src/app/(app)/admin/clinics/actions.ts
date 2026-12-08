"use server";

import { createClinic, fetchAdminClinics, type AdminClinicData } from "@/lib/api";

export async function fetchAdminClinicsAction(search?: string): Promise<{
  items: AdminClinicData[];
  total: number;
  page: number;
  pageSize: number;
}> {
  return fetchAdminClinics(search);
}

export async function createClinicAction(form: Record<string, unknown>) {
  return createClinic(form);
}
