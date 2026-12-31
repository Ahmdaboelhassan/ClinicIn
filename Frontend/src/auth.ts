import {createStore} from "./store";

// Demo sign-in only: nothing is checked. Replace with the backend's sign-in.
const store = createStore("demoUser");

export const useUser = store.use;
export const login = () => store.set("Demo user");
export const logout = () => store.set(null);
