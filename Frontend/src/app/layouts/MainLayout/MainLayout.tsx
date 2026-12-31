import {Outlet} from "react-router";
import Nav from "./Nav/Nav";

function MainLayout() {
  return (
    <>
      <Nav />
      <main className="flex-1 p-6">
        <Outlet />
      </main>
    </>
  );
}

export default MainLayout;
