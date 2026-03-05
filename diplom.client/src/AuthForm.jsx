import React, { useState } from 'react';
import { message } from 'antd';
import { useNavigate } from 'react-router-dom';
import { useAuth } from './auth-context';
import "./styles_auth.css"
const AuthForm = () => {
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);
    const [userData, setUserData] = useState({ UserEmail: '', UserPassword: '' });
    const navigate = useNavigate();
    const { login } = useAuth();

    const handleChange = (e) => {
        const { name, value } = e.target;
        setUserData((prevData) => ({ ...prevData, [name]: value }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            setLoading(true);
            setError(null);

            const response = await fetch('/api/auth/login', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    UserEmail: userData.UserEmail,
                    UserPassword: userData.UserPassword,
                }),
            });

            if (!response.ok) {
                const errorData = await response.text();
                throw new Error(errorData || 'Ошибка входа');
            }

            const data = await response.json();

            login({
                id: data.userId,
                email: data.userEmail,
                name: data.userName,
            });

            navigate('/');
        } catch (err) {
            setError(err.message);
            message.error(err.message);
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="background">
            <div className="auth-container">
                <div className="auth-card">
                    <div className="auth-header">
                        <h2>ВХОД</h2>
                        <p>Пожалуйста, введите свои данные для входа</p>
                    </div>

                    {error && <div className="error-message">{error}</div>}

                    <form onSubmit={handleSubmit} className="auth-form">
                        <div className="input-group">
                            <label htmlFor="UserEmail">Email</label>
                            <input
                                type="email"
                                name="UserEmail"
                                value={userData.UserEmail}
                                onChange={handleChange}
                                placeholder="Введите ваш email"
                                required
                                disabled={loading}
                            />
                        </div>

                        <div className="input-group">
                            <label htmlFor="UserPassword">Пароль</label>
                            <input
                                type="password"
                                name="UserPassword"
                                value={userData.UserPassword}
                                onChange={handleChange}
                                placeholder="Введите ваш пароль"
                                required
                                minLength="6"
                                disabled={loading}
                            />
                        </div>

                        <button
                            type="submit"
                            className="primary-btn"
                            disabled={loading}
                        >
                            {loading ? <span className="spinner"></span> : 'Войти'}
                        </button>

                        <div className="auth-footer">
                            Нет аккаунта?
                            <button
                                type="button"
                                className="text-btn"
                                onClick={() => navigate('/register')}
                                disabled={loading}
                            >
                                Зарегистрироваться
                            </button>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    );
};

export default AuthForm; 