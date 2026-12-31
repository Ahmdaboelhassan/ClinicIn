import {Outlet} from "react-router";
import Brand from "../../../shared/components/Brand/Brand";
import ThemeToggle from "../../../shared/components/ThemeToggle/ThemeToggle";
import {useI18n} from "../../../i18n";

function PatientLayout() {
  const {t} = useI18n();

  return (
    <>
      <header className="flex items-center justify-between border-b border-line bg-accent-soft px-6 py-3 font-semibold text-heading">
        <div className="flex items-center gap-4">
          <Brand />
          {t.patientPortal}
        </div>
        <ThemeToggle />
      </header>
      <main className="flex-1 p-6">
        <Outlet />
      </main>
    </>
  );
}

export default PatientLayout;
