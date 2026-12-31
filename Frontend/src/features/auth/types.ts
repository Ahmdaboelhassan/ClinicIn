import type {PageId} from "../../shared/pages";

// Mirrors ERole in the backend (ClinicIn.Domain/Enums/ERole.cs).
export const Role = {SuperAdmin: 0, Admin: 1, Doctor: 2, Receptionist: 3} as const;

export type RoleId = (typeof Role)[keyof typeof Role];

export type Access = {
  userName: string;
  role: RoleId;
  companyId: number; // the clinic being worked in; a super admin can change it
  companyName: string;
  userPagesIds: PageId[];
};

// What Auth/Login and Auth/SelectCompany return.
export type Session = Access & {token: string; expireOn: string};
