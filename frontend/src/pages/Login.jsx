import axios from "axios";
import { useState } from "react";
import { useNavigate } from "react-router-dom";

const Login = ({onLoginSuccess}) => {
  const API_URL = "https://localhost:7160";
  const [login, setLogin] = useState({ email: "", password: "" });
  const [rememberMe, setRememberMe] = useState(false);
  const [message ,setMessage]=useState("");
  const navigate = useNavigate();


  const handelEmail = (e) => {
    setLogin((login) => ({ ...login, email: e.target.value }));
  };
  const handelPassword = (e) => {
    setLogin((login) => ({ ...login, password: e.target.value }));
  };

  const handelRememberMe = () => {
    setRememberMe((r) => !r);
  };

 const handelSubmit = async (e) => {
        e.preventDefault();

        if (!login.email.length || !login.password.length) {
            alert("all fields are required");
            return;
        }

        try {
            const res = await axios.post(
                API_URL + "/api/Auth/Login",
                login
            );

            const data = res.data;

            localStorage.setItem("accessToken", data.token);
            if (data.refreshToken) {
                localStorage.setItem("refreshToken", data.refreshToken);
            } else {
                localStorage.removeItem("refreshToken");
            }

            setLogin({
                email: "",
                password: ""
            });

            onLoginSuccess()
            navigate("/");

        } catch {
            setMessage("Invalid Email or Password");
        }
    };





  return (
    <div className="LoginPage d-flex justify-content-center align-items-center">
      <div className="LoginForm  p-4">
        <h1 className="login-title">Login</h1>
        <form onSubmit={handelSubmit}>
          <div className="mb-3">
            
            <input

              value={login.email}
              onChange={handelEmail}
              type="email"
              className="form-control"
              id="exampleInputEmail1"
              aria-describedby="emailHelp"
              placeholder="Email..."
            />
          </div>
          <div className="mb-3">
           
            <input
              value={login.password}
              onChange={handelPassword}
              type="password"
              className="form-control"
              id="exampleInputPassword1"
              placeholder="Passwrd"
            />
          </div>
          <p className="text-danger">{message}</p>
          <div className="mb-3 form-check">
            <input
              checked={rememberMe}
              onChange={handelRememberMe}
              type="checkbox"
              className="form-check-input"
              id="exampleCheck1"
            />
            <label className="form-check-label" htmlFor="exampleCheck1">
              Remember Me
            </label>
          </div>
          <button type="submit" className="login-btn">
            Login
          </button>
          <div className="mt-1">
                <span>Dont have account? </span>
                <a href="#">SignUp</a>
          </div>
          
        </form>
      </div>
    </div>
  );
};

export default Login;
