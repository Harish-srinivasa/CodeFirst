import { useState } from "react";
import api from "../api";

export default function Login({ onLogin, onRegister }) {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [message, setMessage] = useState("");

    async function handleLogin(e) {
        e.preventDefault();

        try {
            const response = await api.post("/auth/login", {
                email,
                password
            });

            sessionStorage.setItem("token", response.data.token);
            sessionStorage.setItem("role", response.data.role);
            sessionStorage.setItem("name", response.data.name);

            onLogin();
        } catch (error) {
            setMessage(
                error.response?.data?.message || "Login failed"
            );
        }
    }

    return (
        <div className="auth-card">
            <h2>Login</h2>

            <form onSubmit={handleLogin}>
                <label htmlFor="login-email">Email</label>
                <input
                    id="login-email"
                    type="email"
                    value={email}
                    onChange={e => setEmail(e.target.value)}
                    required
                />

                <label htmlFor="login-password">Password</label>
                <input
                    id="login-password"
                    type="password"
                    value={password}
                    onChange={e => setPassword(e.target.value)}
                    required
                />

                <button type="submit">Login</button>
            </form>

            <p>{message}</p>

            <button onClick={onRegister}>
                Create Account
            </button>
        </div>
    );
}