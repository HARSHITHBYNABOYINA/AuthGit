import { useState } from "react";
import api from "../services/api";
import { Link } from "react-router-dom";

function Register() {
  const [username, setUsername] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  async function handleRegister(e) {
    e.preventDefault();

    try {
      await api.post("/Auth/register", {
        username,
        email,
        password,
      });

      alert("Registration Successful");

      setUsername("");
      setEmail("");
      setPassword("");
    } 
    catch (error) 
    {
      console.log(error.response);

      console.log(error.response.data);

      alert("Registration Failed");
    }
  }

  return (
    <div>
      <h2>Register</h2>

      <form onSubmit={handleRegister}>
        <input
          placeholder="Username"
          value={username}
          onChange={(e) => setUsername(e.target.value)}
        />

        <br />
        <br />

        <input
          placeholder="Email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
        />

        <br />
        <br />

        <input
          type="password"
          placeholder="Password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />

        <br />
        <br />

        <button type="submit">Register</button>
        <br/>
        <br/>
        <p>
            Already have an account? <Link to="/login">Login Here</Link>
        </p>
      </form>
    </div>
  );
}

export default Register;
