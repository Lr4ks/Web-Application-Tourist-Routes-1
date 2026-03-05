import React from 'react';
import './styles.css' 
import { Button } from 'antd';
import { GiPathDistance } from 'react-icons/gi'; 
import AuthButton from './AuthButton';
import { useNavigate } from 'react-router-dom';

const Header = () => {
    const navigate = useNavigate();
    return (
        <header className="header-container">
            <Button
                type="text"
                className="about-btn"
                onClick={() => navigate('/')}
            >
                <div className="logo-container">
                    <GiPathDistance size={30} color="white" />
                    <span className="app-name">Travelnest</span>
                </div>
            </Button>

            <div className="auth-buttons">
                <Button type="text" className="about-btn">Карта</Button>
                <Button
                    type="text"
                    className="about-btn"
                    onClick={() => navigate('/about')}
                >
                    О нас
                </Button>
                <AuthButton />
            </div>
        </header>
    );
};

export default Header;