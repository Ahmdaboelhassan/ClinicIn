import {parse, sessionStore} from "../services/session";

export const useSession = () => parse(sessionStore.use());
