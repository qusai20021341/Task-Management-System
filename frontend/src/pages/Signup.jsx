import axios from "axios";
import { useState } from "react";
import { Link } from "react-router-dom";

const Signup = ({setIsLoggedIn}) => {
  const API_URL = "https://localhost:7160";
  const [signUp, setSignUp] = useState({ firstName:"",lastName:"",email: "", password: "" });
  const [rememberMe, setRememberMe] = useState(false);
  const [message ,setMessage]=useState("");

  const handelFirstName=(e)=>{
        setSignUp((signup) => ({ ...signup, firstName: e.target.value }));

  };
  const handelLastName=(e)=>{
        setSignUp((signup) => ({ ...signup, lastName: e.target.value }));

  };
  const handelEmail = (e) => {
    setSignUp((signup) => ({ ...signup, email: e.target.value }));
  };
  const handelPassword = (e) => {
    setSignUp((signup) => ({ ...signup, password: e.target.value }));
  };

  const handelRememberMe = () => {
    setRememberMe((r) => !r);
  };

  const handelSubmit = async (e) => {
    e.preventDefault();
    if (!signUp.email.length || !signUp.password.length) {
      alert("all feilds are required");
      return;
    }

    try{
        const res = await axios.post(API_URL + "/api/Auth/Register", signUp);
        const data=res.data;
        setSignUp({firstName:"",lastName:"", email: "", password: "" });
        if(rememberMe)
        {
            localStorage.setItem("accessToken", data.token);
        }
        setIsLoggedIn(true)
        
    }catch (error) {
    console.log("STATUS:", error.response?.status);
    console.log("DATA:", error.response?.data);
    console.log("ERROR:", error.message);

    if (error.response?.status === 409) {
        setMessage("User already has an account");
    } else {
        setMessage("Registration failed");
    }
}
        
    
  };





  return (
    <div className="LoginPage d-flex justify-content-center align-items-center">
      <div className="LoginForm  p-4">
        <h1 className="text-danger mb-4 text-center">Signup</h1>
        <form onSubmit={handelSubmit}>

            <div className="mb-3">
            <input

              value={signUp.firstName}
              onChange={handelFirstName}
              type="text"
              className="form-control"
              aria-describedby="emailHelp"
              placeholder="First Name..."
            />
          </div>
        
        <div className="mb-3">
            <input

              value={signUp.lastName}
              onChange={handelLastName}
              type="text"
              className="form-control"
              aria-describedby="emailHelp"
              placeholder="Last Name..."
            />
          </div>

          <div className="mb-3">
            <input

              value={signUp.email}
              onChange={handelEmail}
              type="email"
              className="form-control"
              aria-describedby="emailHelp"
              placeholder="Email..."
            />
          </div>
          <div className="mb-3">
           
            <input
              value={signUp.password}
              onChange={handelPassword}
              type="password"
              className="form-control"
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
            />
            <label className="form-check-label" htmlFor="exampleCheck1">
              Remember Me
            </label>
          </div>
          <button type="submit" className="login-btn">
            Submit
          </button>
          <div className="mt-1">
                <span> Have account? </span>
                <Link to="login">Signin</Link>
          </div>
          
        </form>
      </div>
    </div>
  );
};

export default Signup;
