import {createBrowserRouter, Navigate} from "react-router";
import App from "./App";
import CreateDoctor from "../features/doctors/pages/CreateDoctor";
import CreatePatient from "../features/patients/pages/CreatePatient";

export const router = createBrowserRouter([
  {
    path: "/",
    element: <App />,
    children: [
      {index: true, element: <Navigate to="/patients/new" replace />},
      {path: "patients/new", element: <CreatePatient />},
      {path: "doctors/new", element: <CreateDoctor />},
      {path: "*", element: <h1>Page not found</h1>},
    ],
  },
]);
