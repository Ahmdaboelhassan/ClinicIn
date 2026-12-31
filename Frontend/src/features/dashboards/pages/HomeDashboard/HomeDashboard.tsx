import {Link} from "react-router";
import {useI18n} from "../../../../i18n";
import {allowedPages} from "../../../../app/layouts/MainLayout/navigation";
import {useSession} from "../../../auth/hooks/useSession";

function HomeDashboard() {
  const {t} = useI18n();
  const pages = allowedPages(useSession());

  return (
    <>
    <div className="container mx-auto px-4">
        <div className="grid grid-cols-[repeat(auto-fill,minmax(250px,1fr))] gap-4">
          {pages.map(({to, label, icon: Icon}) => (
            <Link key={to} to={to} className="flex flex-col items-center gap-3 rounded-xl border border-line bg-surface px-4 py-8 text-heading no-underline hover:border-accent hover:bg-accent-soft hover:shadow-card focus-visible:border-accent focus-visible:bg-accent-soft focus-visible:shadow-card">
              <Icon className="text-accent" size={40} aria-hidden="true" />
              {t[label]}
            </Link>
          ))}
        </div>
      </div>
    </>
  );
}

export default HomeDashboard;
