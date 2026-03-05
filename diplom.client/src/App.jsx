import React, { useState, useEffect } from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { Spin } from 'antd';
import './App.css';
import MainPage from './MainPage';
import MapPage from './MapPage';
import AuthForm from './AuthForm';
import RegisterForm from './RegisterForm';
import { AuthProvider, useAuth } from './auth-context';
import Header from './Header';
import ProtectedRoute from './ProtectedRoute';
import AboutUs from "./AboutUs.jsx";
import AuthComponent from './AuthComponent';
import ProfilePage from './ProfilePage';

function App() {
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        const timer = setTimeout(() => {
            setLoading(false);
        }, 1000);
        return () => clearTimeout(timer);
    }, []);

    if (loading) {
        return (
            <div className="app-loading">
                <Spin size="large" tip="Загрузка..." />
            </div>
        );
    }

    return (
        <Router>
            <AuthProvider>
                <AuthComponent /> {}
                <Header />
                <div className="app-content">
                    <Routes>
                        <Route path="/login" element={<AuthForm />} />
                        <Route path="/register" element={<RegisterForm />} />
                        <Route path="/" element={<MainPage />} />
                        <Route
                            path="/map"
                            element={
                                <ProtectedRoute>
                                    <MapPage />
                                </ProtectedRoute>
                            }
                        />
                        <Route path="/about" element={<AboutUs />} />
                        <Route
                            path="/profile"
                            element={
                                <ProtectedRoute>
                                    <ProfilePage />
                                </ProtectedRoute>
                            }
                        />
                        <Route path="*" element={<Navigate to="/" replace />} />
                    </Routes>
                </div>
            </AuthProvider>
        </Router>
    );
}

export default App;