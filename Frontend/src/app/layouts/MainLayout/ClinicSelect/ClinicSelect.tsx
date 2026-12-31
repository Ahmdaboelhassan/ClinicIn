import {useMutation, useQuery} from "@tanstack/react-query";
import {api} from "../../../../features/auth/services/api";
import {switchSession} from "../../../../features/auth/services/session";
import {Role, type Session} from "../../../../features/auth/types";
import {useSession} from "../../../../features/auth/hooks/useSession";
import {useI18n} from "../../../../i18n";

// Lets a super admin move between clinics. Nobody else sees it.
function ClinicSelect() {
  const session = useSession();
  const {t} = useI18n();
  const isSuperAdmin = session?.role === Role.SuperAdmin;
  const clinics = useQuery({
    queryKey: ["clinics"],
    queryFn: () => api<{value: number; text: string}[]>("/api/v1/Companies/GetAllSelectList"),
    enabled: isSuperAdmin,
  });
  const select = useMutation({
    mutationFn: (companyId: number) => api<Session>("/api/v1/Auth/SelectCompany", "POST", {companyId}),
    onSuccess: switchSession,
  });

  if (!isSuperAdmin) return null;

  return (
    <select aria-label={t.clinic} value={session.companyId} disabled={select.isPending}
            onChange={(e) => select.mutate(Number(e.target.value))}
            className="rounded-lg border border-line bg-surface px-2.5 py-1.5 text-[15px] text-heading">
      {clinics.data?.map((clinic) => (
        <option key={clinic.value} value={clinic.value}>{clinic.text}</option>
      ))}
    </select>
  );
}

export default ClinicSelect;
