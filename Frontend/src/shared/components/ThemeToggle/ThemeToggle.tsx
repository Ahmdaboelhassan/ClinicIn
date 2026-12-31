import {useState} from "react";
import {Moon, Sun} from "lucide-react";
import {useI18n} from "../../../i18n";

function ThemeToggle() {
  const [theme, setTheme] = useState(document.documentElement.dataset.theme);
  const next = theme === "dark" ? "light" : "dark";
  const {t} = useI18n();
  const label = next === "dark" ? t.darkMode : t.lightMode;
  const Icon = next === "dark" ? Moon : Sun;

  function toggle() {
    document.documentElement.dataset.theme = next;
    localStorage.setItem("theme", next);
    setTheme(next);
  }

  return (
    <button type="button" className="inline-flex cursor-pointer rounded-lg border border-line bg-surface p-2 text-accent hover:border-accent focus-visible:border-accent" onClick={toggle}
            aria-label={label} title={label}>
      <Icon size={20} aria-hidden="true" />
    </button>
  );
}

export default ThemeToggle;
