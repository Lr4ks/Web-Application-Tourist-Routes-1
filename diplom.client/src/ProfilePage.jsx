import React, { useState, useEffect } from 'react';
import { Typography, Card, Avatar, List, Button, message, Spin, Space } from 'antd'; 
import { useAuth } from './auth-context';
import { Link } from 'react-router-dom';
import './styles.css';
import Header from './Header';
import { PiUserList } from "react-icons/pi";
import { FaRoute } from "react-icons/fa6";

const { Title, Text } = Typography;

const ProfilePage = () => {
    const { user, isAuthenticated } = useAuth();
    const [savedRoutes, setSavedRoutes] = useState([]);
    const [loadingRoutes, setLoadingRoutes] = useState(true);
    const [errorRoutes, setErrorRoutes] = useState(null);
    const [userInfo, setUserInfo] = useState(null);

    useEffect(() => {
        let isMounted = true;

        const fetchSavedRoutes = async () => {
            if (!user?.id || !isMounted) return;

            setLoadingRoutes(true);
            try {
                const response = await fetch(`/api/trail/get?userId=${user.id}`, {
                    method: 'GET',
                    credentials: 'include',
                    headers: {
                        'Content-Type': 'application/json',
                    }
                });

                if (!response.ok) throw new Error(`Ошибка: ${response.status} ${response.statusText}`);

                const result = await response.json();
                if (isMounted) {
                    setUserInfo(result.userInformationDto);
                    setSavedRoutes(result.savedRoutes || []);
                    console.log("Загруженные маршруты:", result.savedRoutes);

                }
            } catch (error) {
                if (isMounted) {
                    console.error("Ошибка при загрузке маршрутов:", error);
                    setErrorRoutes(error.message || 'Ошибка при загрузке маршрутов');
                    message.error('Не удалось загрузить сохраненные маршруты');
                }
            } finally {
                if (isMounted) setLoadingRoutes(false);
            }
        };

        if (isAuthenticated) {
            fetchSavedRoutes();
        }

        return () => {
            isMounted = false;
        };
    }, [user?.id, isAuthenticated]);
    return (
        <div className="background">
            <Header />
            <main className="travel-about-container">
                <div style={{ padding: '20px', maxWidth: '600px', margin: '0 auto' }}>
                    <Title level={2} style={{ color: '#fff', textAlign: 'center' }}>Личный кабинет</Title>

                    <Card style={{ marginBottom: '20px', borderRadius: '10px', boxShadow: '0 4px 8px rgba(0, 0, 0, 0.2)', textAlign: 'center' }}>
                        <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                            <PiUserList size={64} style={{ color: 'black', borderRadius: '50%', border: '2px solid #fff', backgroundColor: '#fff', padding: '10px' }} />
                            <div style={{ marginLeft: '16px', color: '#fff', textAlign: 'left' }}>
                                <Title level={4} style={{ margin: 0 }}>{userInfo?.name || 'Не указано'}</Title>
                                <Text strong>Email: </Text>
                                <Text>{userInfo?.email || 'Не указано'}</Text>
                                <br />
                                <Text strong>Телефон: </Text>
                                <Text>{userInfo?.phone || 'Не указано'}</Text>
                            </div>
                        </div>
                    </Card>

                    <Card title="Сохраненные маршруты" style={{ borderRadius: '10px', boxShadow: '0 4px 8px rgba(0, 0, 0, 0.2)' }}>
                        {loadingRoutes ? (
                            <Spin tip="Загрузка маршрутов..." />
                        ) : errorRoutes ? (
                            <Text type="danger">{errorRoutes}</Text>
                        ) : savedRoutes.length > 0 ? ( // Corrected condition
                                    <List
                                        itemLayout="horizontal"
                                        dataSource={savedRoutes}
                                        renderItem={(route, index) => {
                                            return (
                                                <List.Item
                                                    key={index}
                                                    actions={[
                                                        <Link to={`/routes/${index}`} key="view">
                                                            <Button
                                                                type="primary"
                                                                style={{ borderRadius: '5px', backgroundColor: '#70997b', border: 'none', transition: 'background-color 0.3s' }}
                                                                onMouseEnter={(e) => e.currentTarget.style.backgroundColor = '#3b9c55'}
                                                                onMouseLeave={(e) => e.currentTarget.style.backgroundColor = '#70997b'}>
                                                                Просмотреть
                                                            </Button>
                                                        </Link>
                                                    ]}
                                                >
                                                    <div style={{ display: 'flex', alignItems: 'center' }}>
                                                        <FaRoute style={{ fontSize: '24px', color: 'black', marginRight: '16px' }} /> {/* Icon on the left */}
                                                        <div>
                                                            <List.Item.Meta
                                                                title={
                                                                    <span style={{ display: 'inline-block', lineHeight: 'normal', whiteSpace: 'nowrap', marginLeft: '10px' }}>
                                                                        {route.name || 'Без названия'}
                                                                    </span>
                                                                }
                                                                description={
                                                                    <span style={{ display: 'inline-block', color: 'black', lineHeight: 'normal', whiteSpace: 'nowrap', marginLeft: '10px' }}>
                                                                        Количество пунктов: {Array.isArray(route.pointTrail) ? route.pointTrail.length : 0}
                                                                    </span>
                                                                }
                                                            />
                                                        </div>
                                                    </div>
                                                </List.Item>
                                            );
                                        }}
                                    />
                        ) : (
                            <Text type="secondary" style={{ color: '#fff' }}>У вас пока нет сохраненных маршрутов</Text>
                        )}
                    </Card>
                </div>
            </main>
        </div>
    );
};

export default ProfilePage;