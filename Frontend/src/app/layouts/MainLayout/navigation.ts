import {Stethoscope, UserPlus, Users} from "lucide-react";
import {hasPage} from "../../../features/auth/permissions";
import {type Session} from "../../../features/auth/types";
import {Page} from "../../../shared/pages";

// The staff pages shown in the header menu and as cards on the home page.
export const pages = [
  {to: "/patients/new", label: "newPatient", icon: UserPlus, page: Page.Patients},
  {to: "/doctors/new", label: "newDoctor", icon: Stethoscope, page: Page.Doctors},
  {to: "/users", label: "users", icon: Users, page: Page.Users},
] as const;

export const allowedPages = (session: Session | null) =>
  pages.filter(({page}) => session && hasPage(session, page));
