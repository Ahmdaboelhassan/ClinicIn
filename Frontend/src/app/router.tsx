import {createBrowserRouter} from "react-router";
import App from "./App";
import NotFound from "./NotFound";
import AuthLayout from "./layouts/AuthLayout/AuthLayout";
import MainLayout from "./layouts/MainLayout/MainLayout";
import PatientLayout from "./layouts/PatientLayout/PatientLayout";
import Login from "../features/auth/pages/Login/Login";
import HomeDashboard from "../features/dashboards/pages/HomeDashboard/HomeDashboard";
import CreateDoctor from "../features/doctors/pages/CreateDoctor";
import CreatePatient from "../features/patients/pages/CreatePatient";
import PatientHome from "../features/portal/pages/PatientHome";

export const router = createBrowserRouter([
  {
    path: "/",
    element: <App />,
    children: [
      {
        element: <AuthLayout />,
        children: [{path: "login", element: <Login />}],
      },
      {
        element: <MainLayout />,
        children: [
          {index: true, element: <HomeDashboard />},
          {path: "patients/new", element: <CreatePatient />},
          {path: "doctors/new", element: <CreateDoctor />},
        ],
      },
      {
        path: "portal",
        element: <PatientLayout />,
        children: [{index: true, element: <PatientHome />}],
      },
      {path: "*", element: <NotFound />},
    ],
  },
]);
