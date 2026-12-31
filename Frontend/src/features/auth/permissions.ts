import type {PageId} from "../../shared/pages";
import {Role, type Session} from "./types";

// The backend already sends every page of the clinic for an admin.
export const hasPage = (session: Session, page: PageId) =>
  session.role === Role.SuperAdmin || session.userPagesIds.includes(page);
