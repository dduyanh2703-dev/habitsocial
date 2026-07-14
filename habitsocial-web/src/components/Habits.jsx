import React, { useState, useEffect } from 'react';
import agent from '../api/agent';
import './Habits.css';

const getInitials = (name = '') => {
    const parts = name.trim().split(/\s+/).filter(Boolean);
    if (parts.length === 0) return '?';
    if (parts.length === 1) return parts[0].charAt(0).toUpperCase();
    return (parts[0].charAt(0) + parts[parts.length - 1].charAt(0)).toUpperCase();
};

const timeAgo = (date) => {
    const d = new Date(date);
    if (isNaN(d)) return '';
    return d.toLocaleDateString('vi-VN', { day: '2-digit', month: 'short' });
};

const Habits = () => {
    // Habits State
    const [myHabits, setMyHabits] = useState([]);
    const [name, setName] = useState('');
    const [icon, setIcon] = useState('');
    const [frequency, setFrequency] = useState('daily');
    const [message, setMessage] = useState('');

    // Feed State
    const [feed, setFeed] = useState([]);

    useEffect(() => {
        loadFeed();
        fetchMyHabits();
    }, []);

    useEffect(() => {
        if (!message) return;
        const t = setTimeout(() => setMessage(''), 3200);
        return () => clearTimeout(t);
    }, [message]);

    const fetchMyHabits = async () => {
        try {
            const response = await agent.get('/Habits');
            setMyHabits(response.data || []);
        } catch (error) {
            console.error("Failed to load my habits", error);
        }
    };

    const loadFeed = async () => {
        try {
            const response = await agent.get('/Social/feed');
            setFeed(response.data || []);
        } catch (error) {
            console.error("Failed to load feed", error);
        }
    };

    const handleCreateHabit = async (e) => {
        e.preventDefault();
        try {
            await agent.post('/Habits/create', { name, icon, frequency });
            setMessage("Tạo thói quen thành công!");
            setName('');
            setIcon('');
            fetchMyHabits();
        } catch (error) {
            setMessage(error.response?.data?.message || "Lỗi tạo thói quen");
        }
    };

    const handleCheckIn = async (habitId, note) => {
        try {
            await agent.post(`/Habits/${habitId}/checkin?note=${encodeURIComponent(note)}`);
            setMessage("Điểm danh thành công!");
            fetchMyHabits();
            loadFeed();
        } catch (error) {
            setMessage(error.response?.data?.message || "Lỗi điểm danh");
        }
    };

    return (
        <div className="habits-page">
            {message && (
                <div className="toast-message" role="status">
                    <span className="toast-dot" aria-hidden="true" />
                    {message}
                    <button
                        onClick={() => setMessage('')}
                        className="toast-close"
                        aria-label="Đóng thông báo"
                    >
                        ×
                    </button>
                </div>
            )}

            <div className="page-heading">
                <h1>Bảng điều khiển</h1>
                <p>Theo dõi tiến độ và cùng bạn bè giữ vững phong độ mỗi ngày.</p>
            </div>

            <div className="habits-container">
                <div className="left-column">
                    <section className="card create-card">
                        <div className="card-head">
                            <h3>Tạo thói quen mới</h3>
                            <span className="card-head-icon" aria-hidden="true">+</span>
                        </div>
                        <form onSubmit={handleCreateHabit} className="create-form">
                            <div className="field">
                                <label htmlFor="habit-name">Tên thói quen</label>
                                <input
                                    id="habit-name"
                                    placeholder="VD: Đọc sách 30 phút"
                                    value={name}
                                    onChange={e => setName(e.target.value)}
                                    required
                                />
                            </div>
                            <div className="field-row">
                                <div className="field">
                                    <label htmlFor="habit-icon">Icon</label>
                                    <input
                                        id="habit-icon"
                                        placeholder="📚"
                                        value={icon}
                                        onChange={e => setIcon(e.target.value)}
                                    />
                                </div>
                                <div className="field">
                                    <label htmlFor="habit-freq">Tần suất</label>
                                    <select id="habit-freq" value={frequency} onChange={e => setFrequency(e.target.value)}>
                                        <option value="daily">Hàng ngày</option>
                                        <option value="weekly">Hàng tuần</option>
                                    </select>
                                </div>
                            </div>
                            <button type="submit" className="btn-primary">Tạo thói quen</button>
                        </form>
                    </section>

                    <section className="card">
                        <div className="card-head">
                            <h3>Thói quen của tôi</h3>
                            <span className="count-pill">{myHabits.length}</span>
                        </div>
                        <ul className="habits-list">
                            {myHabits.map(habit => (
                                <HabitItem key={habit.id} habit={habit} onCheckIn={handleCheckIn} />
                            ))}
                        </ul>
                        {myHabits.length === 0 && (
                            <div className="empty-state">
                                <span className="empty-emoji" aria-hidden="true">🌱</span>
                                <p>Chưa có thói quen nào.</p>
                                <span>Hãy tạo thói quen đầu tiên ở phía trên!</span>
                            </div>
                        )}
                    </section>
                </div>

                <div className="right-column">
                    <section className="card feed-card">
                        <div className="card-head">
                            <h3>Bảng tin bạn bè</h3>
                            <span className="live-pill" aria-hidden="true">Live</span>
                        </div>
                        <ul className="feed-list">
                            {feed.map(item => (
                                <li key={item.checkInId} className="feed-item">
                                    <div className="feed-avatar" aria-hidden="true">
                                        {getInitials(item.displayName)}
                                    </div>
                                    <div className="feed-body">
                                        <div className="feed-header">
                                            <strong>{item.displayName}</strong> đã điểm danh
                                            <span className="feed-habit">{item.icon} {item.habitName}</span>
                                        </div>
                                        {item.note && <p className="feed-note">"{item.note}"</p>}
                                        <div className="feed-footer">
                                            <span className="streak-chip">🔥 {item.currentStreak} ngày</span>
                                            <span className="feed-date">{timeAgo(item.checkInDate)}</span>
                                        </div>
                                    </div>
                                </li>
                            ))}
                        </ul>
                        {feed.length === 0 && (
                            <div className="empty-state">
                                <span className="empty-emoji" aria-hidden="true">👋</span>
                                <p>Chưa có hoạt động nào.</p>
                                <span>Hãy follow thêm bạn bè để xem bảng tin!</span>
                            </div>
                        )}
                    </section>
                </div>
            </div>
        </div>
    );
};

const HabitItem = ({ habit, onCheckIn }) => {
    const [note, setNote] = useState('');

    const submit = () => {
        onCheckIn(habit.id, note);
        setNote('');
    };

    return (
        <li className="habit-item">
            <div className="habit-header">
                <span className="habit-icon" aria-hidden="true">{habit.icon || '✨'}</span>
                <span className="habit-name">{habit.name}</span>
                <span className="badge">{habit.frequency === 'weekly' ? 'Hàng tuần' : 'Hàng ngày'}</span>
            </div>
            <div className="checkin-box">
                <input
                    placeholder="Thêm ghi chú..."
                    value={note}
                    onChange={e => setNote(e.target.value)}
                    onKeyDown={e => {
                        if (e.key === 'Enter' && !e.nativeEvent.isComposing && e.keyCode !== 229) {
                            e.preventDefault();
                            submit();
                        }
                    }}
                />
                <button className="btn-checkin" onClick={submit}>Check-in</button>
            </div>
        </li>
    );
};

export default Habits;
