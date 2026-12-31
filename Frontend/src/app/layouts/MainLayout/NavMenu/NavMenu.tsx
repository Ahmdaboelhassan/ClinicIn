import {useEffect, useRef, useState} from "react";
import {NavLink} from "react-router";
import {House, Menu, X} from "lucide-react";
import {useI18n} from "../../../../i18n";
import {allowedPages} from "../navigation";
import {useSession} from "../../../../features/auth/hooks/useSession";

function NavMenu() {
  const [open, setOpen] = useState(false);
  const container = useRef<HTMLDivElement>(null);
  const {t} = useI18n();
  const links = [{to: "/", label: "home", icon: House} as const, ...allowedPages(useSession())];
  const Icon = open ? X : Menu;

  // While open, close on Escape or a click outside the menu.
  useEffect(() => {
    if (!open) return;

    function onPointerDown(event: PointerEvent) {
      if (!container.current?.contains(event.target as Node)) setOpen(false);
    }
    function onKeyDown(event: KeyboardEvent) {
      if (event.key === "Escape") setOpen(false);
    }

    document.addEventListener("pointerdown", onPointerDown);
    document.addEventListener("keydown", onKeyDown);
    return () => {
      document.removeEventListener("pointerdown", onPointerDown);
      document.removeEventListener("keydown", onKeyDown);
    };
  }, [open]);

  return (
    <div ref={container} className="relative">
      <button type="button" aria-label={t.menu} aria-expanded={open} onClick={() => setOpen(!open)}
              className="inline-flex cursor-pointer rounded-lg border border-line bg-surface p-2 text-accent hover:border-accent focus-visible:border-accent">
        <Icon size={20} aria-hidden="true" />
      </button>
      {open && (
        <nav className="absolute start-0 top-full z-10 mt-2 flex w-56 flex-col gap-1 rounded-xl border border-line bg-surface p-2 text-start shadow-card">
          {links.map(({to, label, icon: LinkIcon}) => (
            <NavLink key={to} to={to} end onClick={() => setOpen(false)}
                     className="flex items-center gap-3 rounded-lg px-3 py-2 text-heading no-underline hover:bg-accent-soft aria-[current=page]:bg-accent-soft aria-[current=page]:text-accent">
              <LinkIcon size={18} aria-hidden="true" />
              {t[label]}
            </NavLink>
          ))}
        </nav>
      )}
    </div>
  );
}

export default NavMenu;
