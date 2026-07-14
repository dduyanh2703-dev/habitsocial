import React, { useState, useEffect } from 'react';
import agent from '../api/agent';
import './Habits.css';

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
        <div className="habits-container">
            {message && (
                <div className="toast-message">
                    {message}
                    <button onClick={() => setMessage('')} style={{marginLeft: '10px', background:'none', border:'none', color:'white', cursor:'pointer'}}>x</button>
                </div>
            )}
            
            <div className="left-column">
                <div className="card">
                    <h3>Tạo Thói Quen Mới</h3>
                    <form onSubmit={handleCreateHabit}>
                        <input 
                            placeholder="Tên thói quen" 
                            value={name} 
                            onChange={e => setName(e.target.value)} 
                            required 
                        />
                        <input 
                            placeholder="Icon (vd: 📚)" 
                            value={icon} 
                            onChange={e => setIcon(e.target.value)} 
                        />
                        <select value={frequency} onChange={e => setFrequency(e.target.value)}>
                            <option value="daily">Hàng ngày</option>
                            <option value="weekly">Hàng tuần</option>
                        </select>
                        <button type="submit" className="btn-primary">Tạo mới</button>
                    </form>
                </div>

                <div className="card mt-4">
                    <h3>Thói Quen Của Tôi</h3>
                    <ul className="habits-list">
                        {myHabits.map(habit => (
                            <HabitItem key={habit.id} habit={habit} onCheckIn={handleCheckIn} />
                        ))}
                        {myHabits.length === 0 && <p className="empty-text">Chưa có thói quen nào. Hãy tạo mới ở trên!</p>}
                    </ul>
                </div>
            </div>

            <div className="right-column">
                <div className="card">
                    <h3>Bảng Tin Bạn Bè</h3>
                    <ul className="feed-list">
                        {feed.map(item => (
                            <li key={item.checkInId} className="feed-item">
                                <div className="feed-header">
                                    <strong>{item.displayName}</strong> đã điểm danh {item.icon} {item.habitName}
                                </div>
                                {item.note && <p className="feed-note">"{item.note}"</p>}
                                <div className="feed-footer">
                                    <small>Streak: 🔥 {item.currentStreak} ngày</small>
                                    <small>{new Date(item.checkInDate).toLocaleDateString()}</small>
                                </div>
                            </li>
                        ))}
                        {feed.length === 0 && <p className="empty-text">Chưa có bảng tin. Hãy follow thêm bạn bè!</p>}
                    </ul>
                </div>
            </div>
        </div>
    );
};

const HabitItem = ({ habit, onCheckIn }) => {
    const [note, setNote] = useState('');

    return (
        <li className="habit-item">
            <div className="habit-header">
                <strong>{habit.icon} {habit.name}</strong> 
                <span className="badge">{habit.frequency}</span>
            </div>
            <div className="checkin-box">
                <input 
                    placeholder="Ghi chú..." 
                    value={note} 
                    onChange={e => setNote(e.target.value)} 
                />
                <button className="btn-checkin" onClick={() => onCheckIn(habit.id, note)}>Check-in</button>
            </div>
        </li>
    );
};

export default Habits;
