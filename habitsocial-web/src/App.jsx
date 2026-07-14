import React, { useState, useEffect } from 'react';
import Login from './components/Login';
import Habits from './components/Habits';
import './App.css';

function App() {
    const [token, setToken] = useState(null);

    useEffect(() => {
        const storedToken = localStorage.getItem('token');
        if (storedToken) {
            setToken(storedToken);
        }
    }, []);

    const handleLogout = () => {
        localStorage.removeItem('token');
        setToken(null);
    };

    return (
        <div className="app-root">
            {token ? (
                <>
                    <header className="app-header">
                        <h1>HabitSocial</h1>
                        <button onClick={handleLogout} className="logout-btn">Đăng xuất</button>
                    </header>
                    <Habits />
                </>
            ) : (
                <Login onLoginSuccess={setToken} />
            )}
        </div>
    );
}

export default App;
