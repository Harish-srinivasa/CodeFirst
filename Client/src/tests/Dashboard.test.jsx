import {
    render,
    screen
} from "@testing-library/react";

import Dashboard from "../components/Dashboard";
import api from "../api";

jest.mock("../api");

const students = [
    {
        studentId: 1,
        name: "Test Student",
        dateOfBirth: "2005-06-15T00:00:00",
        email: "student@example.com",
        department: "Computer Science",
        yearOfStudy: 3
    }
];

beforeEach(() => {
    sessionStorage.clear();

    api.get.mockResolvedValue({
        data: students
    });
});

test("Teacher can view CRUD controls", async () => {
    sessionStorage.setItem("role", "Teacher");
    sessionStorage.setItem("name", "Test Teacher");

    render(
        <Dashboard onLogout={jest.fn()} />
    );

    expect(
        await screen.findByText("Test Student")
    ).toBeInTheDocument();

    expect(
        screen.getByRole("button", {
            name: "Add Student"
        })
    ).toBeInTheDocument();

    expect(
        screen.getByRole("button", {
            name: "Edit"
        })
    ).toBeInTheDocument();

    expect(
        screen.getByRole("button", {
            name: "Delete"
        })
    ).toBeInTheDocument();
});

test("Student has read-only access", async () => {
    sessionStorage.setItem("role", "Student");
    sessionStorage.setItem("name", "Student User");

    render(
        <Dashboard onLogout={jest.fn()} />
    );

    expect(
        await screen.findByText("Test Student")
    ).toBeInTheDocument();

    expect(
        screen.queryByRole("button", {
            name: "Add Student"
        })
    ).not.toBeInTheDocument();

    expect(
        screen.queryByRole("button", {
            name: "Edit"
        })
    ).not.toBeInTheDocument();

    expect(
        screen.queryByRole("button", {
            name: "Delete"
        })
    ).not.toBeInTheDocument();
});

test("Failed API request displays error message", async () => {
    sessionStorage.setItem("role", "Student");

    api.get.mockRejectedValue(
        new Error("API error")
    );

    render(
        <Dashboard onLogout={jest.fn()} />
    );

    expect(
        await screen.findByText("Unable to load students")
    ).toBeInTheDocument();
});