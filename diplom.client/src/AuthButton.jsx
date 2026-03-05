import React from 'react';
import { Button, Avatar, Dropdown, Menu, message } from 'antd';
import { FaUserCheck, FaSignOutAlt } from 'react-icons/fa';
import { useNavigate } from 'react-router-dom';
import { useAuth } from './auth-context';

const AuthButton = () => {
    const navigate = useNavigate();
    const { isAuthenticated, user, logout } = useAuth();

    const handleLogout = () => {
        logout();
        message.success('Вы успешно вышли из системы');
        navigate('/');
    };

    const items = [
        {
            key: 'profile',
            label: 'Мой профиль',
            onClick: () => navigate('/profile'), 
        },
        {
            key: 'logout',
            label: 'Выйти',
            icon: <FaSignOutAlt />,
            onClick: handleLogout,
        },
    ];
    console.log('user:', user);

    if (isAuthenticated) {
        return (
            <Dropdown overlay={<Menu items={items} />} trigger={['click']} placement="bottomRight">
                <div
                    className="user-avatar"
                    style={{
                        cursor: 'pointer',
                        display: 'inline-flex',
                        alignItems: 'center',
                        transition: 'all 0.3s ease',
                    }}
                >
                    <Avatar
                        src={user?.avatar}
                        icon={<FaUserCheck />}
                        className="avatar-icon"
                        style={{ marginRight: '8px' }}
                    />
                    <span className="user-name">
                        Профиль
                    </span>
                </div>
            </Dropdown>
        );
    }

    return (
        <Button type="text" className="login-btn" onClick={() => navigate('/login')}>
            Войти
        </Button>
    );
};

export default AuthButton;
