import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Link } from "react-router-dom";
import api from "../services/api";

function Login() {

    const [usernameOrEmail, setUsernameOrEmail] = useState("");
    const [password, setPassword] = useState("");

    const navigate = useNavigate();

    async function handleLogin(e) {

        e.preventDefault();

        try {

            const response = await api.post("/Auth/login", {
                usernameOrEmail,
                password
            });

            localStorage.setItem("token", response.data.token);

            alert("Login Successful");

            navigate("/home");

        }
        catch (error) {

            alert("Invalid Username or Password");

            console.log(error);

        }

    }

    return (

        <div>

            <h2>Login</h2>

            <form onSubmit={handleLogin}>

                <input
                    type="text"
                    placeholder="Username or Email"
                    value={usernameOrEmail}
                    onChange={(e)=>setUsernameOrEmail(e.target.value)}
                />

                <br /><br />

                <input
                    type="password"
                    placeholder="Password"
                    value={password}
                    onChange={(e)=>setPassword(e.target.value)}
                />

                <br /><br />

                <button type="submit">

                    Login

                </button>
                <br /><br />

                <p>
                    New User? <Link to="/register">Register Here</Link>
                </p>
                                                                
            </form>

        </div>

    );

}

export default Login;