import React, { useState } from 'react';
import agent from '../api/agent';
import './Login.css';

const Login = ({ onLoginSuccess }) => {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState(null);

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError(null);
        try {
            const response = await agent.post('/Auth/login', { email, password });
            const token = typeof response.data === 'string' ? response.data : response.data.token;
            if (token) {
                localStorage.setItem('token', token);
                onLoginSuccess(token);
            } else {
                setError("Login failed. No token received.");
            }
        } catch (err) {
            console.error("Login Error:", err);
            setError(err.response?.data?.message || err.message || "Something went wrong!");
        }
    };

    return (
        <div className="login-container">
            <div className="login-card">
                <h2>Welcome to HabitSocial</h2>
                {error && <div className="error-message">{error}</div>}
                <form onSubmit={handleSubmit}>
                    <div className="form-group">
                        <label>Email</label>
                        <input 
                            type="email" 
                            value={email} 
                            onChange={e => setEmail(e.target.value)} 
                            required 
                        />
                    </div>
                    <div className="form-group">
                        <label>Password</label>
                        <input 
                            type="password" 
                            value={password} 
                            onChange={e => setPassword(e.target.value)} 
                            required 
                        />
                    </div>
                    <button type="submit" className="login-btn">Login</button>
                </form>
            </div>
        </div>
    );
};

export default Login;
