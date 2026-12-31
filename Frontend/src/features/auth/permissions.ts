import type {PageId} from "../../shared/pages";
import {Role, type Session} from "./types";

export const hasPage = (session: Session, page: PageId) => session.role === Role.SuperAdmin || session.role === Role.Admin || session.pages.includes(page);
