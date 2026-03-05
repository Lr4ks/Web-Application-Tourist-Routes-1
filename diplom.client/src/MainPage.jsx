import React from 'react';
import { Typography, Button } from 'antd';
import './styles.css';
import { useNavigate } from 'react-router-dom';
import Header from './Header'; 

const { Title, Text } = Typography;

const MainPage = () => {
    const navigate = useNavigate();

    return (
        <div className="background">
            <Header />

            <div className="framed-center-block">
                <Title level={1} className="main-title">
                    Создай свой маршрут путешествия
                </Title>
                <Text className="subtitle">
                    Сервис для создания и хранения интересных маршрутов
                </Text>
            </div>
            <Button
                type="primary"
                size="large"
                className="action-button"
                onClick={() => navigate('/map')}
            >
                Конструктор маршрутов
            </Button>
        </div>
    );
};

export default MainPage;
