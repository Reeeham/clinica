import { Building2 } from "lucide-react";
import { PageHeader } from "@/components/ui/PageHeader";
import { Card } from "@/components/ui/Card";
import { TableWrap, THead, TH, TBody, TR, TD } from "@/components/ui/Table";
import { EmptyState } from "@/components/ui/EmptyState";
import { Badge, Dot } from "@/components/ui/Badge";
import { buttonClass } from "@/components/ui/Button";
import { getTranslator } from "@/lib/locale";
import Link from "next/link";
import { getBranches } from "@/lib/data";
import { BranchFormModal } from "@/components/branches/BranchFormModal";
import { BranchActions } from "@/components/branches/BranchActions";

export default async function BranchesPage() {
  const { locale, t } = await getTranslator();
  const branchesData = await getBranches();
  const rows = branchesData.items;

  return (
    <>
      <PageHeader
        title={t("branches.title")}
        subtitle={t("branches.subtitle")}
        actions={
          <Link href="/branches?new=1" className={buttonClass({ variant: "primary", size: "md" })}>
            {t("branches.new")}
          </Link>
        }
      />

      <Card flush>
        {rows.length === 0 ? (
          <EmptyState
            icon={<Building2 className="h-5 w-5" />}
            title={t("branches.empty")}
            hint={t("branches.emptyHint")}
          />
        ) : (
          <TableWrap>
            <THead>
              <TH>{t("branches.name")}</TH>
              <TH className="hidden md:table-cell">{t("branches.col.location")}</TH>
              <TH className="hidden sm:table-cell">{t("branches.phone")}</TH>
              <TH align="end" className="hidden md:table-cell">{t("branches.col.clients")}</TH>
              <TH align="end" className="hidden lg:table-cell">{t("branches.col.bookings")}</TH>
              <TH className="hidden sm:table-cell">{t("branches.col.status")}</TH>
              <TH align="end">{t("action.edit")}</TH>
            </THead>
            <TBody>
              {rows.map((branch) => {
                const location = locale === "ar"
                  ? [branch.areaAr, branch.cityAr].filter(Boolean).join("، ")
                  : [branch.areaEn, branch.cityEn].filter(Boolean).join(", ");
                return (
                  <TR key={branch.id}>
                    <TD>
                      <p className="text-[0.8125rem] font-medium text-ink">
                        {locale === "ar" ? branch.nameAr : branch.nameEn}
                      </p>
                      {branch.addressEn || branch.addressAr ? (
                        <p className="truncate text-2xs text-ink-4">
                          {locale === "ar" ? branch.addressAr : branch.addressEn}
                        </p>
                      ) : null}
                    </TD>
                    <TD className="hidden md:table-cell">
                      <span className="text-xs text-ink-3">{location || "—"}</span>
                    </TD>
                    <TD className="hidden sm:table-cell">
                      <span className="text-xs tabular-nums text-ink-3">{branch.phone ?? "—"}</span>
                    </TD>
                    <TD align="end" className="hidden md:table-cell">
                      <Link
                        href={`/customers?branch=${branch.id}`}
                        className="text-[0.8125rem] font-semibold tabular-nums text-brand transition-colors hover:underline"
                      >
                        {branch.customerCount ?? 0}
                      </Link>
                    </TD>
                    <TD align="end" className="hidden lg:table-cell">
                      <span className="text-[0.8125rem] tabular-nums text-ink-2">
                        {branch.bookingCount ?? 0}
                      </span>
                    </TD>
                    <TD className="hidden sm:table-cell">
                      <div className="flex items-center gap-1.5">
                        <Dot tone={branch.active ? "success" : "muted"} />
                        <span className="text-xs text-ink-2">
                          {branch.active ? t("branches.active") : t("branches.inactive")}
                        </span>
                      </div>
                    </TD>
                    <TD align="end">
                      <BranchActions id={branch.id} hasClients={(branch.customerCount ?? 0) > 0} />
                    </TD>
                  </TR>
                );
              })}
            </TBody>
          </TableWrap>
        )}
      </Card>

      {rows.length > 0 ? (
        <p className="mt-3 text-xs text-ink-4">
          {t("common.showing")} {rows.length} {t("common.results")}
        </p>
      ) : null}

      <BranchFormModal branches={rows} />
    </>
  );
}
