import {useState, type FormEvent} from "react";
import {useMutation, useQuery, useQueryClient} from "@tanstack/react-query";
import {Pencil, Trash2} from "lucide-react";
import {api} from "../../../auth/services/api";
import {Role, type RoleId} from "../../../auth/types";
import {useSession} from "../../../auth/hooks/useSession";
import {useI18n} from "../../../../i18n";
import {Page, type PageId} from "../../../../shared/pages";

// The API has more fields than this form shows. Editing sends them back unchanged.
type User = {
  id: number;
  userName: string;
  fullName: string | null;
  email: string | null;
  isActive: boolean;
  role: RoleId;
  pageIds: PageId[];
};

type Form = Omit<User, "id"> & {id?: number; password: string};

const emptyForm: Form = {userName: "", fullName: "", email: "", password: "", isActive: true, role: Role.Receptionist, pageIds: [Page.Patients]};
const url = "/api/v1/Users";

const pageLabels = [
  {id: Page.Patients, label: "patients"},
  {id: Page.Doctors, label: "doctors"},
  {id: Page.Users, label: "users"},
  {id: Page.Branches, label: "branches"},
] as const;

const roles = [
  {id: Role.Admin, label: "admin"},
  {id: Role.Doctor, label: "doctor"},
  {id: Role.Receptionist, label: "receptionist"},
] as const;

// Ticked when a role is picked. They can be changed per user.
const defaultPages: Partial<Record<RoleId, PageId[]>> = {
  [Role.Doctor]: [Page.Patients],
  [Role.Receptionist]: [Page.Patients],
};

const input = "w-full rounded-lg border border-line bg-surface p-2.5 text-heading";
const button = "cursor-pointer rounded-lg border border-line bg-surface px-3 py-2 text-heading hover:border-accent focus-visible:border-accent disabled:opacity-60";

function Users() {
  const {t} = useI18n();
  const companyId = useSession()?.companyId;
  const queryClient = useQueryClient();
  const [form, setForm] = useState<Form>(emptyForm);
  const users = useQuery({queryKey: ["users", companyId], queryFn: () => api<User[]>(`${url}/GetAll`)});
  // Only the pages this clinic has can be ticked.
  const clinicPages = useQuery({
    queryKey: ["clinic-pages", companyId],
    queryFn: () => api<{value: PageId}[]>(`${url}/GetAllCompanyPages`),
  });
  const availablePages = pageLabels.filter((p) => clinicPages.data?.some((c) => c.value === p.id));

  const change = useMutation({
    mutationFn: (run: () => Promise<unknown>) => run(),
    onSuccess: () => {
      setForm(emptyForm);
      // I may have edited myself, so my own pages are reloaded too.
      return Promise.all([
        queryClient.invalidateQueries({queryKey: ["users"]}),
        queryClient.invalidateQueries({queryKey: ["access"]}),
      ]);
    },
  });
  const error = change.error ?? users.error;

  function save(event: FormEvent) {
    event.preventDefault();
    const {id, ...body} = form;
    change.mutate(() => (id ? api(`${url}/Edit`, "PUT", {id, ...body}) : api(`${url}/Create`, "POST", body)));
  }

  function remove(user: User) {
    if (window.confirm(`${t.confirmDelete} ${user.userName}`)) {
      change.mutate(() => api(`${url}/Delete/${user.id}`, "DELETE"));
    }
  }

  function togglePage(page: PageId) {
    const pageIds = form.pageIds.includes(page) ? form.pageIds.filter((p) => p !== page) : [...form.pageIds, page];
    setForm({...form, pageIds});
  }

  return (
    <div className="container mx-auto px-4 text-start">
      <h1 className="text-center">{t.users}</h1>
      {error && <p role="alert" className="mb-3 text-red-600">{error.message}</p>}

      <div className="grid items-start gap-6 lg:grid-cols-[2fr_1fr]">
        <div className="overflow-x-auto rounded-xl border border-line bg-surface">
          <table className="w-full">
            <thead className="text-heading">
              <tr>
                <th className="p-3 text-start">{t.userName}</th>
                <th className="p-3 text-start">{t.role}</th>
                <th className="p-3 text-start">{t.pages}</th>
                <th className="p-3 text-start">{t.active}</th>
                <th />
              </tr>
            </thead>
            <tbody>
              {users.data?.map((user) => (
                <tr key={user.id} className="border-t border-line">
                  <td className="p-3">{user.userName}</td>
                  <td className="p-3">{t[roles.find((r) => r.id === user.role)?.label ?? "noRole"]}</td>
                  <td className="p-3">
                    {user.role === Role.Admin
                      ? t.allPages
                      : pageLabels.filter((p) => user.pageIds.includes(p.id)).map((p) => t[p.label]).join(", ")}
                  </td>
                  <td className="p-3">{user.isActive ? "✓" : "✗"}</td>
                  <td className="p-3 whitespace-nowrap">
                    <button type="button" className={button} aria-label={t.edit} title={t.edit}
                            onClick={() => setForm({...user, password: ""})}>
                      <Pencil size={16} aria-hidden="true" />
                    </button>{" "}
                    <button type="button" className={button} aria-label={t.delete} title={t.delete} disabled={change.isPending}
                            onClick={() => remove(user)}>
                      <Trash2 size={16} aria-hidden="true" />
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        <form onSubmit={save} className="flex flex-col gap-3 rounded-xl border border-line bg-surface p-4">
          <strong className="text-heading">{form.id ? t.editUser : t.newUser}</strong>
          <input className={input} placeholder={t.userName} aria-label={t.userName} required autoComplete="off"
                 value={form.userName} onChange={(e) => setForm({...form, userName: e.target.value})} />
          <input className={input} placeholder={t.fullName} aria-label={t.fullName} autoComplete="off"
                 value={form.fullName ?? ""} onChange={(e) => setForm({...form, fullName: e.target.value})} />
          <input className={input} type="email" placeholder={t.email} aria-label={t.email} autoComplete="off"
                 value={form.email ?? ""} onChange={(e) => setForm({...form, email: e.target.value || null})} />
          <input className={input} type="password" aria-label={t.password} autoComplete="new-password"
                 placeholder={form.id ? t.passwordKeep : t.password} required={!form.id}
                 value={form.password} onChange={(e) => setForm({...form, password: e.target.value})} />
          <label className="flex items-center gap-2">
            <input type="checkbox" checked={form.isActive} onChange={(e) => setForm({...form, isActive: e.target.checked})} />
            {t.active}
          </label>
          <label className="flex flex-col gap-1">
            <span className="text-heading">{t.role}</span>
            <select className={input} required value={form.role}
                    onChange={(e) => {
                      const role = Number(e.target.value) as RoleId;
                      setForm({...form, role, pageIds: defaultPages[role] ?? []});
                    }}>
              {roles.map((role) => (
                <option key={role.id} value={role.id}>{t[role.label]}</option>
              ))}
            </select>
          </label>
          <fieldset disabled={form.role === Role.Admin} className="flex flex-col gap-1 disabled:opacity-60">
            <legend className="mb-1 text-heading">{t.pages}</legend>
            {availablePages.map((page) => (
              <label key={page.id} className="flex items-center gap-2">
                <input type="checkbox" checked={form.role === Role.Admin || form.pageIds.includes(page.id)} onChange={() => togglePage(page.id)} />
                {t[page.label]}
              </label>
            ))}
          </fieldset>
          <div className="flex gap-2">
            <button type="submit" className={button} disabled={change.isPending}>{t.save}</button>
            {form.id && <button type="button" className={button} onClick={() => setForm(emptyForm)}>{t.cancel}</button>}
          </div>
        </form>
      </div>
    </div>
  );
}

export default Users;
