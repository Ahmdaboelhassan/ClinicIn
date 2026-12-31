import {createStore} from "../store";
import ar from "./locales/ar";
import en from "./locales/en";
import fr from "./locales/fr";

const translations = {en, ar, fr};
export type Lang = keyof typeof translations;

export const languages: {code: Lang; name: string}[] = [
  {code: "en", name: "English"},
  {code: "ar", name: "العربية"},
  {code: "fr", name: "Français"},
];

const store = createStore("lang");
const toLang = (value: string | null): Lang => (value === "ar" || value === "fr" ? value : "en");

function applyToDocument(lang: Lang) {
  document.documentElement.lang = lang;
  document.documentElement.dir = lang === "ar" ? "rtl" : "ltr";
}

applyToDocument(toLang(store.get()));

export const getLang = () => toLang(store.get());

// For code outside components; inside them use useI18n.
export const getT = () => translations[getLang()];

export function setLang(lang: Lang) {
  applyToDocument(lang);
  store.set(lang);
}

export function useI18n() {
  const lang = toLang(store.use());
  return {lang, t: translations[lang]};
}
