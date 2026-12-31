import {QueryClient} from "@tanstack/react-query";

export const queryClient = new QueryClient({
  // The API client already renews the token and retries, so queries don't retry.
  defaultOptions: {queries: {retry: false, staleTime: 30_000}},
});
