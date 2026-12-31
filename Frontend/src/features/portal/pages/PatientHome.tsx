import {useI18n} from "../../../i18n";

function PatientHome() {
  const {t} = useI18n();
  return <h1>{t.welcome}</h1>;
}

export default PatientHome;
