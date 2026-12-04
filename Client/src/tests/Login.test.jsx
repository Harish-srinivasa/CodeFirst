import {
    render,
    screen,
    fireEvent,
    waitFor
} from "@testing-library/react";

import Login from "../components/Login";
import api from "../api";

jest.mock("../api");

beforeEach(() => {
    sessionStorage.clear();
});

test("Displays login form", () => {
    render(
        <Login
            onLogin={jest.fn()}
            onRegister={jest.fn()}
        />
    );

    expect(
        screen.getByLabelText("Email")
    ).toBeInTheDocument();

    expect(
        screen.getByLabelText("Password")
    ).toBeInTheDocument();

    expect(
        screen.getByRole("button", { name: "Login" })
    ).toBeInTheDocument();
});

test("Successful login stores token and role", async () => {
    const onLogin = jest.fn();

    api.post.mockResolvedValue({
        data: {
            token: "sample-token",
            role: "Teacher",
            name: "Test Teacher"
        }
    });

    render(
        <Login
            onLogin={onLogin}
            onRegister={jest.fn()}
        />
    );

    fireEvent.change(
        screen.getByLabelText("Email"),
        {
            target: {
                value: "teacher@example.com"
            }
        }
    );

    fireEvent.change(
        screen.getByLabelText("Password"),
        {
            target: {
                value: "Teacher@123"
            }
        }
    );

    fireEvent.click(
        screen.getByRole("button", { name: "Login" })
    );

    await waitFor(() => {
        expect(onLogin).toHaveBeenCalledTimes(1);
    });

    expect(sessionStorage.getItem("token"))
        .toBe("sample-token");

    expect(sessionStorage.getItem("role"))
        .toBe("Teacher");
});

test("Failed login displays error message", async () => {
    api.post.mockRejectedValue({
        response: {
            data: {
                message: "Invalid email or password"
            }
        }
    });

    render(
        <Login
            onLogin={jest.fn()}
            onRegister={jest.fn()}
        />
    );

    fireEvent.change(
        screen.getByLabelText("Email"),
        {
            target: {
                value: "wrong@example.com"
            }
        }
    );

    fireEvent.change(
        screen.getByLabelText("Password"),
        {
            target: {
                value: "WrongPassword"
            }
        }
    );

    fireEvent.click(
        screen.getByRole("button", { name: "Login" })
    );

    expect(
        await screen.findByText("Invalid email or password")
    ).toBeInTheDocument();
});