import type {FormEvent} from "react";
import {useMutation} from "@tanstack/react-query";
import {Navigate} from "react-router";
import {login} from "../../services/api";
import {useSession} from "../../hooks/useSession";
import {useI18n} from "../../../../i18n";

const input = "w-full rounded-lg border border-line bg-surface p-2.5 text-heading";

function Login() {
  const session = useSession();
  const {t} = useI18n();
  const signIn = useMutation({
    mutationFn: (form: FormData) =>
      login(String(form.get("clinic")).trim(), String(form.get("userName")).trim(), String(form.get("password"))),
  });

  if (session) return <Navigate to="/" replace />;

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    signIn.mutate(new FormData(event.currentTarget));
  }

  return (
    <form className="flex flex-col gap-3 text-start" onSubmit={submit}>
      <h1 className="text-center">{t.logIn}</h1>
      <input className={input} name="clinic" placeholder={t.clinicCode} aria-label={t.clinicCode} required />
      <input className={input} name="userName" placeholder={t.userName} aria-label={t.userName} autoComplete="username" required />
      <input className={input} name="password" type="password" placeholder={t.password} aria-label={t.password} autoComplete="current-password" required />
      {signIn.error && <p role="alert" className="text-red-600">{signIn.error.message}</p>}
      <button type="submit" disabled={signIn.isPending} className="w-full cursor-pointer rounded-lg bg-accent p-2.5 text-page disabled:opacity-60">
        {t.logIn}
      </button>
    </form>
  );
}

export default Login;
