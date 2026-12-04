import { useState } from "react";
import Login from "./components/Login";
import Register from "./components/Register";
import Dashboard from "./components/Dashboard";
import "./App.css";

export default function App() {
    const [page, setPage] = useState(
        sessionStorage.getItem("token")
            ? "dashboard"
            : "login"
    );

    function logout() {
        sessionStorage.removeItem("token");
        sessionStorage.removeItem("role");
        sessionStorage.removeItem("name");

        setPage("login");
    }

    return (
        <>
            {page === "login" && (
                <Login
                    onLogin={() => setPage("dashboard")}
                    onRegister={() => setPage("register")}
                />
            )}

            {page === "register" && (
                <Register
                    onBack={() => setPage("login")}
                />
            )}

            {page === "dashboard" && (
                <Dashboard onLogout={logout} />
            )}
        </>
    );
}