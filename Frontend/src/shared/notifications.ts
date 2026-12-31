import Swal from "sweetalert2";
import {getT} from "../i18n";

// Mirrors MessageDto and EMessageType in the backend.
export type Message = {type: "success" | "warn" | "error" | "info"; title?: string; body: string};

const pending = new Set<string>();
let queue: Promise<unknown> = Promise.resolve();

// Success and info are toasts that close by themselves. Warnings and errors wait for the user.
function show({type, title, body}: Message) {
  const t = getT();
  const toast = type === "success" || type === "info";
  return Swal.fire({
    icon: type === "warn" ? "warning" : type,
    // titleText and text are shown as plain text, never as HTML.
    titleText: title || t[type],
    text: body,
    toast,
    position: toast ? "top-end" : "center",
    showConfirmButton: !toast,
    confirmButtonText: t.ok,
    confirmButtonColor: "var(--accent)",
    timer: toast ? 3000 : undefined,
    timerProgressBar: toast,
    background: "var(--surface)",
    color: "var(--text-h)",
  });
}

// Shows messages one after another. One that is already waiting is not added twice.
export function notify(message: Message) {
  const key = JSON.stringify(message);
  if (pending.has(key)) return;
  pending.add(key);
  queue = queue.then(() => show(message)).finally(() => pending.delete(key));
}
