import {Link} from "react-router";
import Brand from "../../../../shared/components/Brand/Brand";
import ThemeToggle from "../../../../shared/components/ThemeToggle/ThemeToggle";
import LanguageSelect from "../LanguageSelect/LanguageSelect";
import NavMenu from "../NavMenu/NavMenu";
import ClinicSelect from "../ClinicSelect/ClinicSelect";
import UserMenu from "../UserMenu/UserMenu";

function Nav() {
  return (
    <header className="flex flex-wrap items-center justify-between gap-3 border-b border-line bg-surface px-6 py-3">
      <div className="flex items-center gap-3">
        <NavMenu />
        <Link to="/" className="no-underline">
          <Brand />
        </Link>
      </div>
      <div className="flex flex-wrap items-center gap-3">
        <ClinicSelect />
        <LanguageSelect />
        <ThemeToggle />
        <UserMenu />
      </div>
    </header>
  );
}

export default Nav;
