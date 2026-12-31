import {languages, setLang, useI18n, type Lang} from "../../../../i18n";

function LanguageSelect() {
  const {lang, t} = useI18n();

  return (
    <select className="cursor-pointer rounded-lg border border-line bg-surface px-2 py-1.5 text-[15px] text-heading" value={lang} aria-label={t.language}
            onChange={(event) => setLang(event.target.value as Lang)}>
      {languages.map(({code, name}) => (
        <option key={code} value={code}>{name}</option>
      ))}
    </select>
  );
}

export default LanguageSelect;
