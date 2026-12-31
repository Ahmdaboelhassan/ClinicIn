import {Outlet} from "react-router";
import ThemeToggle from "../../../shared/components/ThemeToggle/ThemeToggle";

function AuthLayout() {
  return (
    <main className="relative grid flex-1 place-items-center p-6">
      <div className="absolute end-4 top-4">
        <ThemeToggle />
      </div>
      <div className="w-full max-w-[400px] rounded-xl border border-line bg-logo-bg p-8 shadow-card">
        <div className="mx-auto aspect-square w-[280px] max-w-full bg-(image:--logo) bg-[length:155%] bg-center bg-no-repeat" role="img" aria-label="ClinicIn" />
        <Outlet />
      </div>
    </main>
  );
}

export default AuthLayout;
