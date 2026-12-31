import {useQuery} from "@tanstack/react-query";
import {api} from "../../../../features/auth/services/api";
import {openClinic} from "../../../../features/auth/services/session";
import {Role} from "../../../../features/auth/types";
import {useSession} from "../../../../features/auth/hooks/useSession";
import {useI18n} from "../../../../i18n";

// Lets a super admin move between clinics. Nobody else sees it.
function ClinicSelect() {
  const session = useSession();
  const {t} = useI18n();
  const isSuperAdmin = session?.role === Role.SuperAdmin;
  const clinics = useQuery({
    queryKey: ["clinics"],
    queryFn: () => api<{id: string; name: string}[]>("/api/app/auth/clinics"),
    enabled: isSuperAdmin,
  });

  if (!isSuperAdmin) return null;

  return (
    <select aria-label={t.clinic} value={session.openClinic ?? ""} onChange={(e) => openClinic(e.target.value)}
            className="rounded-lg border border-line bg-surface px-2.5 py-1.5 text-[15px] text-heading">
      <option value="">{t.mainClinic}</option>
      {clinics.data?.map((clinic) => (
        <option key={clinic.id} value={clinic.name}>{clinic.name}</option>
      ))}
    </select>
  );
}

export default ClinicSelect;
