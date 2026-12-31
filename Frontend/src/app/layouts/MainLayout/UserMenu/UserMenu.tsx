import {Link} from "react-router";
import {CircleUser, LogIn, LogOut} from "lucide-react";
import {logout, useUser} from "../../../../auth";
import {useI18n} from "../../../../i18n";

const item = "inline-flex items-center gap-1.5 text-[15px] text-heading";
const action = `${item} cursor-pointer rounded-lg border border-line bg-surface px-2.5 py-1.5 hover:border-accent focus-visible:border-accent`;

function UserMenu() {
  const user = useUser();
  const {t} = useI18n();

  if (!user) {
    return (
      <Link to="/login" className={action}>
        <LogIn size={18} aria-hidden="true" />
        {t.logIn}
      </Link>
    );
  }

  return (
    <>
      <span className={item}>
        <CircleUser size={22} aria-hidden="true" />
        {user}
      </span>
      <button type="button" className={action} onClick={logout}>
        <LogOut size={18} aria-hidden="true" />
        {t.logOut}
      </button>
    </>
  );
}

export default UserMenu;
