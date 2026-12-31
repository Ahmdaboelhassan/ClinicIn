// Mirrors ESystemPages in the backend (ClinicIn.Domain.Shared/Pages/ESystemPages.cs).
export const Page = {
  Patients: 1,
  Doctors: 2,
  Users: 3,
} as const;

export type PageId = (typeof Page)[keyof typeof Page];
