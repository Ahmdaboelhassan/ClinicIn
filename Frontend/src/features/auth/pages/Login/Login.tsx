import {useNavigate} from "react-router";
import {login} from "../../../../auth";
import {useI18n} from "../../../../i18n";

function Login() {
  const navigate = useNavigate();
  const {t} = useI18n();

  function continueAsDemo() {
    login();
    navigate("/");
  }

  return (
    <>
      <h1>{t.logIn}</h1>
      <button type="button" className="w-full cursor-pointer rounded-lg bg-accent p-2.5 text-page" onClick={continueAsDemo}>
        {t.demoLogIn}
      </button>
    </>
  );
}

export default Login;
