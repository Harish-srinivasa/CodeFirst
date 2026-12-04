import { useEffect, useState } from "react";
import api from "../api";

const emptyForm = {
    name: "",
    dateOfBirth: "",
    email: "",
    department: "",
    yearOfStudy: 1
};

export default function Dashboard({ onLogout }) {
    const [students, setStudents] = useState([]);
    const [form, setForm] = useState(emptyForm);
    const [editId, setEditId] = useState(null);
    const [message, setMessage] = useState("");

    const role = sessionStorage.getItem("role");
    const name = sessionStorage.getItem("name");
    const isTeacher = role === "Teacher";

    async function loadStudents() {
        try {
            const response = await api.get("/students");
            setStudents(response.data);
        } catch {
            setMessage("Unable to load students");
        }
    }

    useEffect(() => {
        loadStudents();
    }, []);

    function handleChange(e) {
        setForm({
            ...form,
            [e.target.name]: e.target.value
        });
    }

    async function handleSubmit(e) {
        e.preventDefault();

        try {
            const data = {
                ...form,
                yearOfStudy: Number(form.yearOfStudy)
            };

            if (editId !== null) {
                await api.put(`/students/${editId}`, data);
                setMessage("Student updated successfully");
            } else {
                await api.post("/students", data);
                setMessage("Student created successfully");
            }

            setForm(emptyForm);
            setEditId(null);
            loadStudents();
        } catch (error) {
            setMessage(
                error.response?.data?.message ||
                "Operation failed"
            );
        }
    }

    function editStudent(student) {
        setEditId(student.studentId);

        setForm({
            name: student.name,
            dateOfBirth: student.dateOfBirth.split("T")[0],
            email: student.email,
            department: student.department,
            yearOfStudy: student.yearOfStudy
        });
    }

    async function deleteStudent(id) {
        if (!window.confirm("Delete this student?")) {
            return;
        }

        try {
            await api.delete(`/students/${id}`);
            setMessage("Student deleted successfully");
            loadStudents();
        } catch {
            setMessage("Unable to delete student");
        }
    }

    function cancelEdit() {
        setEditId(null);
        setForm(emptyForm);
    }

    return (
        <div className="dashboard">
            <header>
                <div>
                    <h2>Student Management System</h2>
                    <p>Welcome, {name} | Role: {role}</p>
                </div>

                <button onClick={onLogout}>Logout</button>
            </header>

            {isTeacher && (
                <section className="panel">
                    <h3>
                        {editId !== null
                            ? "Update Student"
                            : "Add Student"}
                    </h3>

                    <form onSubmit={handleSubmit}>
                        <label htmlFor="student-name">Name</label>
                        <input
                            id="student-name"
                            name="name"
                            value={form.name}
                            onChange={handleChange}
                            required
                        />

                        <label htmlFor="student-dob">
                            Date of Birth
                        </label>
                        <input
                            id="student-dob"
                            type="date"
                            name="dateOfBirth"
                            value={form.dateOfBirth}
                            onChange={handleChange}
                            required
                        />

                        <label htmlFor="student-email">Email</label>
                        <input
                            id="student-email"
                            type="email"
                            name="email"
                            value={form.email}
                            onChange={handleChange}
                            required
                        />

                        <label htmlFor="student-department">
                            Department
                        </label>
                        <input
                            id="student-department"
                            name="department"
                            value={form.department}
                            onChange={handleChange}
                            required
                        />

                        <label htmlFor="student-year">
                            Year of Study
                        </label>
                        <select
                            id="student-year"
                            name="yearOfStudy"
                            value={form.yearOfStudy}
                            onChange={handleChange}
                        >
                            <option value="1">1</option>
                            <option value="2">2</option>
                            <option value="3">3</option>
                            <option value="4">4</option>
                        </select>

                        <button type="submit">
                            {editId !== null
                                ? "Update Student"
                                : "Add Student"}
                        </button>

                        {editId !== null && (
                            <button
                                type="button"
                                onClick={cancelEdit}
                            >
                                Cancel
                            </button>
                        )}
                    </form>
                </section>
            )}

            <p>{message}</p>

            <section className="panel">
                <h3>Student Records</h3>

                <table>
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Name</th>
                            <th>Date of Birth</th>
                            <th>Email</th>
                            <th>Department</th>
                            <th>Year</th>
                            {isTeacher && <th>Actions</th>}
                        </tr>
                    </thead>

                    <tbody>
                        {students.map(student => (
                            <tr key={student.studentId}>
                                <td>{student.studentId}</td>
                                <td>{student.name}</td>
                                <td>
                                    {student.dateOfBirth.split("T")[0]}
                                </td>
                                <td>{student.email}</td>
                                <td>{student.department}</td>
                                <td>{student.yearOfStudy}</td>

                                {isTeacher && (
                                    <td>
                                        <button
                                            onClick={() =>
                                                editStudent(student)
                                            }
                                        >
                                            Edit
                                        </button>

                                        <button
                                            className="danger"
                                            onClick={() =>
                                                deleteStudent(
                                                    student.studentId
                                                )
                                            }
                                        >
                                            Delete
                                        </button>
                                    </td>
                                )}
                            </tr>
                        ))}
                    </tbody>
                </table>

                {students.length === 0 && (
                    <p>No student records available.</p>
                )}
            </section>
        </div>
    );
}