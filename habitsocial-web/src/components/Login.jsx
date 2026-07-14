import React, { useState } from 'react';
import agent from '../api/agent';
import './Login.css';

const Login = ({ onLoginSuccess }) => {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(false);

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError(null);
        setLoading(true);
        try {
            const response = await agent.post('/Auth/login', { email, password });
            const token = typeof response.data === 'string' ? response.data : response.data.token;
            if (token) {
                localStorage.setItem('token', token);
                onLoginSuccess(token);
            } else {
                setError("Đăng nhập thất bại. Không nhận được token.");
            }
        } catch (err) {
            console.error("Login Error:", err);
            setError(err.response?.data?.message || err.message || "Đã có lỗi xảy ra!");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="login-page">
            <aside className="login-hero">
                <div className="login-hero-inner">
                    <a className="brand brand--light" href="/">
                        <span className="brand-mark" aria-hidden="true">
                            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.4" strokeLinecap="round" strokeLinejoin="round">
                                <path d="M20 6 9 17l-5-5" />
                            </svg>
                        </span>
                        <span className="brand-name">HabitSocial</span>
                    </a>
                    <h1 className="login-hero-title text-balance">
                        Xây dựng thói quen tốt, cùng nhau.
                    </h1>
                    <p className="login-hero-sub text-pretty">
                        Theo dõi thói quen mỗi ngày, giữ chuỗi streak và cổ vũ bạn bè trên hành trình phát triển bản thân.
                    </p>
                    <ul className="login-hero-list">
                        <li>
                            <span className="hero-icon" aria-hidden="true">🔥</span>
                            Duy trì chuỗi streak mỗi ngày
                        </li>
                        <li>
                            <span className="hero-icon" aria-hidden="true">👥</span>
                            Bảng tin bạn bè truyền cảm hứng
                        </li>
                        <li>
                            <span className="hero-icon" aria-hidden="true">✅</span>
                            Điểm danh chỉ với một chạm
                        </li>
                    </ul>
                </div>
            </aside>

            <div className="login-form-side">
                <div className="login-card">
                    <div className="login-card-head">
                        <h2>Chào mừng trở lại</h2>
                        <p>Đăng nhập để tiếp tục hành trình của bạn.</p>
                    </div>

                    {error && <div className="error-message" role="alert">{error}</div>}

                    <form onSubmit={handleSubmit}>
                        <div className="form-group">
                            <label htmlFor="email">Email</label>
                            <input
                                id="email"
                                type="email"
                                placeholder="ban@email.com"
                                value={email}
                                onChange={e => setEmail(e.target.value)}
                                required
                            />
                        </div>
                        <div className="form-group">
                            <label htmlFor="password">Mật khẩu</label>
                            <input
                                id="password"
                                type="password"
                                placeholder="••••••••"
                                value={password}
                                onChange={e => setPassword(e.target.value)}
                                required
                            />
                        </div>
                        <button type="submit" className="login-btn" disabled={loading}>
                            {loading ? 'Đang đăng nhập...' : 'Đăng nhập'}
                        </button>
                    </form>
                </div>
            </div>
        </div>
    );
};

export default Login;
