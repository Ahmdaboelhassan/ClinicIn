import {createBrowserRouter} from "react-router";
import App from "./App";
import NotFound from "./NotFound";
import RequirePage from "./guards/RequirePage";
import Unauthorized from "../features/auth/pages/Unauthorized/Unauthorized";
import Users from "../features/users/pages/Users/Users";
import {Page} from "../shared/pages";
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
        element: <RequirePage />,
        children: [
          {
            element: <MainLayout />,
            children: [
              {index: true, element: <HomeDashboard />},
              {path: "unauthorized", element: <Unauthorized />},
              {element: <RequirePage page={Page.Patients} />, children: [{path: "patients/new", element: <CreatePatient />}]},
              {element: <RequirePage page={Page.Doctors} />, children: [{path: "doctors/new", element: <CreateDoctor />}]},
              {element: <RequirePage page={Page.Users} />, children: [{path: "users", element: <Users />}]},
            ],
          },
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
