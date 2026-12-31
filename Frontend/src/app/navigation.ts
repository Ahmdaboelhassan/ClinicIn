import {Stethoscope, UserPlus} from "lucide-react";

// The staff pages shown in the header menu and as cards on the home page.
export const pages = [
  {to: "/patients/new", label: "newPatient", icon: UserPlus},
  {to: "/doctors/new", label: "newDoctor", icon: Stethoscope},
] as const;
