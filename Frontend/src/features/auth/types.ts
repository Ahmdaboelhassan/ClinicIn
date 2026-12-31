import type {PageId} from "../../shared/pages";

// Tokens come from the backend's OpenIddict server, the allowed pages from AuthAppService.
export const Role = {SuperAdmin: "superadmin", Admin: "admin", Doctor: "Doctor", Receptionist: "Receptionist"} as const;

export type Session = {
  clinic: string; // tenant name used to sign in, empty for the host
  openClinic?: string; // the clinic a super admin is looking at
  accessToken: string;
  refreshToken: string;
  expiresAt: number;
  userName: string;
  role: string;
  pages: PageId[];
};

export type Tokens = Pick<Session, "clinic" | "accessToken" | "refreshToken" | "expiresAt">;
