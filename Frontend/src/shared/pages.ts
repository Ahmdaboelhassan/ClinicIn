// Mirrors ESystemPages in the backend (ClinicIn.Domain/Enums/ESystemPages.cs).
export const Page = {
  Patients: 1,
  Doctors: 2,
  Users: 3,
  Branches: 4,
} as const;

export type PageId = (typeof Page)[keyof typeof Page];
