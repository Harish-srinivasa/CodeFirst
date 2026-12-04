import { useState } from "react";
import api from "../api";

export default function Register({ onBack }) {
    const [form, setForm] = useState({
        name: "",
        dateOfBirth: "",
        designation: "Student",
        email: "",
        password: ""
    });

    const [message, setMessage] = useState("");

    function handleChange(e) {
        setForm({
            ...form,
            [e.target.name]: e.target.value
        });
    }

    async function handleRegister(e) {
        e.preventDefault();

        try {
            const response = await api.post(
                "/auth/register", form
            );

            setMessage(response.data.message);
        } catch (error) {
            setMessage(
                error.response?.data?.message ||
                "Registration failed"
            );
        }
    }

    return (
        <div className="auth-card">
            <h2>Registration</h2>

            <form onSubmit={handleRegister}>
                <label htmlFor="reg-name">Name</label>
                <input
                    id="reg-name"
                    name="name"
                    value={form.name}
                    onChange={handleChange}
                    required
                />

                <label htmlFor="reg-dob">Date of Birth</label>
                <input
                    id="reg-dob"
                    type="date"
                    name="dateOfBirth"
                    value={form.dateOfBirth}
                    onChange={handleChange}
                    required
                />

                <label htmlFor="reg-role">Designation</label>
                <select
                    id="reg-role"
                    name="designation"
                    value={form.designation}
                    onChange={handleChange}
                >
                    <option value="Student">Student</option>
                    <option value="Teacher">Teacher</option>
                </select>

                <label htmlFor="reg-email">Email</label>
                <input
                    id="reg-email"
                    type="email"
                    name="email"
                    value={form.email}
                    onChange={handleChange}
                    required
                />

                <label htmlFor="reg-password">Password</label>
                <input
                    id="reg-password"
                    type="password"
                    name="password"
                    value={form.password}
                    onChange={handleChange}
                    minLength={8}
                    required
                />

                <button type="submit">Register</button>
            </form>

            <p>{message}</p>

            <button onClick={onBack}>
                Back to Login
            </button>
        </div>
    );
}