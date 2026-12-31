import {useState, type FormEvent} from "react";
import {useMutation, useQuery, useQueryClient} from "@tanstack/react-query";
import {Pencil, Trash2} from "lucide-react";
import {api} from "../../../auth/services/api";
import {Role} from "../../../auth/types";
import {useSession} from "../../../auth/hooks/useSession";
import {useI18n} from "../../../../i18n";
import {Page, type PageId} from "../../../../shared/pages";

type StaffUser = {
  id: string;
  userName: string;
  email: string;
  isActive: boolean;
  role: string;
  pages: PageId[];
};

type Form = Omit<StaffUser, "id"> & {id?: string; password: string};

const emptyForm: Form = {userName: "", email: "", password: "", isActive: true, role: Role.Receptionist, pages: [Page.Patients]};
const url = "/api/app/staff-user";

const pageLabels = [
  {id: Page.Patients, label: "patients"},
  {id: Page.Doctors, label: "doctors"},
  {id: Page.Users, label: "users"},
] as const;

const roles = [
  {name: Role.Admin, label: "admin"},
  {name: Role.Doctor, label: "doctor"},
  {name: Role.Receptionist, label: "receptionist"},
] as const;

// Ticked when a role is picked. They can be changed per user.
const defaultPages: Record<string, PageId[]> = {
  [Role.Doctor]: [Page.Patients],
  [Role.Receptionist]: [Page.Patients],
};

const input = "w-full rounded-lg border border-line bg-surface p-2.5 text-heading";
const button = "cursor-pointer rounded-lg border border-line bg-surface px-3 py-2 text-heading hover:border-accent focus-visible:border-accent disabled:opacity-60";

function Users() {
  const {t} = useI18n();
  const openClinic = useSession()?.openClinic;
  const queryClient = useQueryClient();
  const [form, setForm] = useState<Form>(emptyForm);
  const users = useQuery({queryKey: ["users", openClinic], queryFn: () => api<StaffUser[]>(url)});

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
    change.mutate(() => (id ? api(`${url}/${id}`, "PUT", body) : api(url, "POST", body)));
  }

  function remove(user: StaffUser) {
    if (window.confirm(`${t.confirmDelete} ${user.userName}`)) {
      change.mutate(() => api(`${url}/${user.id}`, "DELETE"));
    }
  }

  function togglePage(page: PageId) {
    const pages = form.pages.includes(page) ? form.pages.filter((p) => p !== page) : [...form.pages, page];
    setForm({...form, pages});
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
                  <td className="p-3">{t[roles.find((r) => r.name === user.role)?.label ?? "noRole"]}</td>
                  <td className="p-3">
                    {user.role === Role.Admin
                      ? t.allPages
                      : pageLabels.filter((p) => user.pages.includes(p.id)).map((p) => t[p.label]).join(", ")}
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
          <input className={input} type="email" placeholder={t.email} aria-label={t.email} required autoComplete="off"
                 value={form.email} onChange={(e) => setForm({...form, email: e.target.value})} />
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
                    onChange={(e) => setForm({...form, role: e.target.value, pages: defaultPages[e.target.value] ?? []})}>
              <option value="" disabled>{t.noRole}</option>
              {roles.map((role) => (
                <option key={role.name} value={role.name}>{t[role.label]}</option>
              ))}
            </select>
          </label>
          <fieldset disabled={form.role === Role.Admin} className="flex flex-col gap-1 disabled:opacity-60">
            <legend className="mb-1 text-heading">{t.pages}</legend>
            {pageLabels.map((page) => (
              <label key={page.id} className="flex items-center gap-2">
                <input type="checkbox" checked={form.role === Role.Admin || form.pages.includes(page.id)} onChange={() => togglePage(page.id)} />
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
