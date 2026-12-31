import {useI18n} from "../../../i18n";

function CreatePatient() {
  const {t} = useI18n();
  return <h1>{t.createPatient}</h1>;
}

export default CreatePatient;
