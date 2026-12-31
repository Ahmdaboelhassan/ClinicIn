import {useQuery} from "@tanstack/react-query";
import {Navigate, Outlet} from "react-router";
import {hasPage} from "../../features/auth/permissions";
import {reloadAccess} from "../../features/auth/services/api";
import {useSession} from "../../features/auth/hooks/useSession";
import type {PageId} from "../../shared/pages";

// Lets signed in users through, and only those with the page when one is given.
// This only hides screens: the backend checks the permission on every request.
function RequirePage({page}: {page?: PageId}) {
  const session = useSession();
  // Refreshes the saved pages. If it fails they stay; an expired session is signed out.
  useQuery({queryKey: ["access"], queryFn: reloadAccess, enabled: !!session});

  if (!session) return <Navigate to="/login" replace />;
  if (page && !hasPage(session, page)) return <Navigate to="/unauthorized" replace />;
  return <Outlet />;
}

export default RequirePage;
