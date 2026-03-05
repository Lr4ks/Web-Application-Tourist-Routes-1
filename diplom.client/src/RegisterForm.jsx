import React, { useState } from 'react';
import axios from 'axios';
import { useNavigate } from 'react-router-dom';
import "./regist_styles.css"
function RegisterForm() {
    const [userData, setUserData] = useState({
        FIO:'',
        UserEmail: '',
        UserPassword: '',
        UserPhone: ''
    });
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState('');
    const [success, setSuccess] = useState('');
    const navigate = useNavigate();

    const handleChange = (e) => {
        const { name, value } = e.target;
        setUserData(prev => ({
            ...prev,
            [name]: value
        }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setLoading(true);
        setError('');
        setSuccess('');

        try {
            const response = await axios.post('/api/auth/register', {
                FIO: userData.FIO,
                UserEmail: userData.UserEmail,
                UserPassword: userData.UserPassword,
                UserPhone: userData.UserPhone
               
            });

            if (response.status === 200 || response.status === 201) {
                navigate('/login', { state: { registrationSuccess: true } });
            } else if (response.status === 400) {
                setError(response.data?.message || 'Invalid registration data');
            } else if (response.status === 409) {
                setError('User with this email already exists');
            } else {
                setError('Registration failed. Please try again.');
            }
        } catch (err) {
            setError(err.response?.data?.message || 'Network error');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="background">
            <div className="register-container">
                <div className="register-card">
                    <div className="register-header">
                        <h2>РЕГИСТРАЦИЯ</h2>
                        <p>Пожалуйста, заполните форму для регистрации</p>
                    </div>

                    {error && <div className="error-message">{error}</div>}
                    {success && <div className="success-message">{success}</div>}

                    <form onSubmit={handleSubmit} className="register-form">
                        <div className="register-input-group">
                            <label htmlFor="FIO">Имя</label>
                            <input
                                type="text"
                                name="FIO"
                                value={userData.FIO}
                                onChange={handleChange}
                                placeholder="Введите ваше имя"
                                required
                                disabled={loading}
                            />
                        </div>
                        <div className="register-input-group">
                            <label htmlFor="UserPhone">Телефон</label>
                            <input
                                type="tel"
                                name="UserPhone"
                                value={userData.UserPhone}
                                onChange={handleChange}
                                placeholder="Введите ваш телефон"
                                required
                                disabled={loading}
                            />
                        </div>
                        <div className="register-input-group">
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

                        <div className="register-input-group">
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
                            className="register-btn"
                            disabled={loading}
                        >
                            {loading ? 'Минуту...' : 'Регистрация'}
                        </button>

                        <div className="register-footer">
                            Есть аккаунт?
                            <button
                                type="button"
                                className="login-link"
                                onClick={() => navigate('/login')}
                                disabled={loading}
                            >
                                Войти
                            </button>
                        </div>
                    </form>
                </div>
            </div>
        </div>
    );
};

export default RegisterForm;