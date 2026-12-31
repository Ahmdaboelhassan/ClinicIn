import {useI18n} from "../../../../i18n";

function Unauthorized() {
  const {t} = useI18n();
  return <h1>{t.unauthorized}</h1>;
}

export default Unauthorized;
