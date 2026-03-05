import React from 'react';
import { FaRoute, FaMapMarkedAlt, FaUserEdit } from 'react-icons/fa';
import Header from './Header';
import "./styles.css";
const AboutUs = () => {
    return (
        <div className="background">
            <Header />
            <main className="travel-about-container">
                {/* Hero-секция */}
                <section className="travel-hero compact-hero">
                    <div className="hero-content">
                        <h1 style={{ fontSize: '1.6rem'} }>Авторские маршруты для самостоятельных путешествий</h1>
                        <p>Откройте мир по-новому с нашими уникальными маршрутами</p>
                    </div>
                </section>

                {/* О сервисе */}
                <section className="travel-about-section compact">
                    <h2 className="compact-title">Почему выбирают наши маршруты?</h2>
                    <div className="compact-features-grid">
                        <div className="compact-feature-card">
                            <FaRoute className="compact-feature-icon" />
                            <h3 className="compact-feature-title">Уникальные маршруты</h3>
                            <p className="compact-feature-text">Только проверенные и небанальные пути, составленные опытными путешественниками</p>
                        </div>
                        <div className="compact-feature-card">
                            <FaMapMarkedAlt className="compact-feature-icon" />
                            <h3 className="compact-feature-title">Детализированные карты</h3>
                            <p className="compact-feature-text">Точные GPS-треки и оффлайн-доступ ко всем точкам маршрута</p>
                        </div>
                        <div className="compact-feature-card">
                            <FaUserEdit className="compact-feature-icon" />
                            <h3 className="compact-feature-title">Персонализация</h3>
                            <p className="compact-feature-text">Возможность адаптировать любой маршрут под свои предпочтения</p>
                        </div>
                    </div>
                </section>

                {/* Как это работает */}
                <section className="how-it-works compact-steps">
                    <h2>Как пользоваться сервисом?</h2>
                    <ol className="steps-list">
                        <li>Выберите направление и сложность маршрута</li>
                        <li>Отправляйтесь в путешествие с нашим маршрутом</li>
                        <li>Делитесь впечатлениями и фотографиями</li>
                    </ol>
                </section>
            </main>
        </div>
    );
};

export default AboutUs;
