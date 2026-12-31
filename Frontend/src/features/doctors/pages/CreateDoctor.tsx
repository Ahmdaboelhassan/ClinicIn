import {useI18n} from "../../../i18n";

function CreateDoctor() {
  const {t} = useI18n();
  return <h1>{t.createDoctor}</h1>;
}

export default CreateDoctor;
