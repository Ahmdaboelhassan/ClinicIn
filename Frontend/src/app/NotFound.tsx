import {useI18n} from "../i18n";

function NotFound() {
  const {t} = useI18n();
  return <h1>{t.notFound}</h1>;
}

export default NotFound;
