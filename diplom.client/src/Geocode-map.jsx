import React, { useState, useRef } from 'react';
import styled from 'styled-components';
import { Flex, Typography } from 'antd';
import { YMaps, Map, Placemark } from '@pbe/react-yandex-maps';
import { FaCar } from "react-icons/fa";


const Container = styled(Flex)`
    width: 98%;
    height: 85vh; 
    margin: 0 auto;
    padding-top: 0;   
    font-family: Lucida Console, Courier New, monospace;
`;

const LocationInfoCard = styled(Flex)`
    width: 25%;
    padding: 20px; /* Увеличенные отступы для большего пространства */
    border: 2px solid #d9d9d9; /* Граница */
    border-radius: 12px; /* Закругленные углы */
    background-color: #ffffff; /* Белый фон */
    margin-right: 30px;    
    flex-direction: column;
    font-family: 'Lucida Console', 'Courier New', monospace;
    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1); /* Тень для глубины */
    transition: box-shadow 0.3s ease; /* Плавный переход для тени */

`;

const MapContainer = styled.div`
    width: 75%;
    height: 100%;
    border: 2px solid #d9d9d9;
    border-radius: 8px;
    overflow: hidden;
`;

const EmptyAddress = styled(Flex)`
    width: 100%;
    height: 100%;
    align-items: center; 
    border: 2px solid white;
    border-radius: 8px;
    background-color: #fff;
    flex-direction: column;
    font-family: Lucida Console, Courier New, monospace;
`;

const EmptyAddressMessage = styled(Typography.Title)`
    width: 100%;
    text-align: center;
    margin-top: 8px;
    font-family: Lucida Console, Courier New, monospace;
`;

const ErrorContainer = styled.div`
    padding: 20px;
    color: red;
    margin: 30px;
    border: 1px solid red;
    background-color: #fff;
`;

const InputField = styled.input`
    width: 100%;
    border: 1px solid black;
    outline: none;
    padding: 8px;
    margin-top: 16px;
    border-radius: 4px;
`;

const RouteInfoContainer = styled.div`
    margin-top: 16px;
    width: 100%;
    padding: 12px;
    border: 1px solid #d9d9d9;
    border-radius: 4px;
    background-color: #f5f5f5;
`;

export default function GeocodeMap() {
    const center = [51.703288, 39.182013];
    const zoom = 11;
    const mapRef = useRef(null);
    const routeRef = useRef(null);
    const [points, setPoints] = useState([]);
    const [transportType, setTransportType] = useState(null);
    const [routeName, setRouteName] = useState("");
    const [isCalculating, setIsCalculating] = useState(false);
    const [mapReady, setMapReady] = useState(false);
    const [loadError, setLoadError] = useState(null);
    const [draggedItem, setDraggedItem] = useState(null);
    const [blocks, setBlocks] = useState([
        { id: 1, content: 'Время' },
        { id: 2, content: 'Расстояние' }
    ]);
    const [priorityCriteria, setPriorityCriteria] = useState([{ id: 1 }, { id: 2 }]); 
    const [routeInfo, setRouteInfo] = useState(null);
    const [paths, setPaths] = useState([]); 
    const markerRef = useRef([]);
    const [addresses, setAddresses] = React.useState({});
    const [startPointIndex, setStartPointIndex] = useState(0);
    const multiRouteRef = useRef(null);

    const handleMapClick = (e) => {
        if (!mapReady) return;

        const coords = e.get('coords');
        setPoints(prev => [...prev, coords]);
        window.ymaps.geocode(coords)
            .then((result) => {
                const firstGeoObject = result.geoObjects.get(0);
                if (firstGeoObject) {
                    console.log("Адрес:", firstGeoObject.getAddressLine());
                }
            })
            .catch((error) => {
                console.error("Ошибка геокодирования:", error);
                setLoadError(error);
            });
    };

    const handleDragStart = (e, index) => {
        setDraggedItem(blocks[index]);
        e.dataTransfer.effectAllowed = 'move';
        e.dataTransfer.setData('text/html', e.target);
    };

    const handleDragOver = (index) => {
        if (draggedItem === null) return;

        const draggedIndex = blocks.findIndex(item => item.id === draggedItem.id);
        if (draggedIndex !== index) {
            const newBlocks = [...blocks];
            newBlocks.splice(draggedIndex, 1);
            newBlocks.splice(index, 0, draggedItem);
            setBlocks(newBlocks);
        }
    };

    const handleDragEnd = () => {
        setDraggedItem(null);
    };

    const clearRoute = () => {
        if (routeRef.current && mapRef.current) {
            mapRef.current.geoObjects.remove(routeRef.current);
            routeRef.current = null;
            markerRef.current.forEach(marker => {
                mapRef.current.geoObjects.remove(marker);
            });
            markerRef.current = [];
        }
        setPoints([]);
        setPaths([]); 
        setRouteInfo(null);
    };

    React.useEffect(() => {
        if (points.length > 0 && window.ymaps) {
            loadAddresses(points);
        }
    }, [points]);

    const loadAddresses = async (points) => {
        if (!window.ymaps) return;

        const newAddresses = {};
        for (const point of points) {
            const coordsStr = point.join(',');
            try {
                const res = await window.ymaps.geocode(point);
                newAddresses[coordsStr] = res.geoObjects.get(0)?.getAddressLine() || 'Адрес не найден';
            } catch {
                newAddresses[coordsStr] = 'Ошибка загрузки адреса';
            }
        }
        setAddresses(newAddresses);
    }; 
    const buildDistanceMatrix = async (points) => {
        if (!window.ymaps) {
            console.error('Ymaps не загружен');
            return [];
        }

        const n = points.length;
        const distanceMatrix = Array.from({ length: n }, () => Array(n).fill(0));
        setIsCalculating(true);

        try {
            const routePromises = []; 

            for (let i = 0; i < n; i++) {
                for (let j = 0; j < n; j++) {
                    if (i === j) {
                        continue;
                    }

                    routePromises.push(
                        window.ymaps.route([points[i], points[j]])
                            .then((route) => {
                                distanceMatrix[i][j] = route.getLength();
                                console.log(`От ${i} до ${j}:`, route.getLength(), 'метров');
                            })
                            .catch((error) => {
                                console.error(`Ошибка маршрута ${i}-${j}:`, error);
                                distanceMatrix[i][j] = Infinity; 
                            })
                    );
                }
            }

            await Promise.all(routePromises);
            return distanceMatrix.map(row => row.map(val => Number(val)));;

        } catch (error) {
            console.error('Ошибка построения матрицы:', error);
            return distanceMatrix.map(row => row.map(val => Number(val)));
        } finally {
            setIsCalculating(false);
        }
    };

    const buildTimeMatrix = async (points, transportType) => {
        if (!window.ymaps) {
            console.error('Ymaps не загружен');
            return [];
        }

        const n = points.length;
        const timeMatrix = Array.from({ length: n }, () => Array(n).fill(0));
        const routingMode = transportType === 'pedestrian' ? 'pedestrian' :
            transportType === 'bus' ? 'masstransit' : 'auto';

        setIsCalculating(true);

        try {
            const timePromises = []; 

            for (let i = 0; i < n; i++) {
                for (let j = 0; j < n; j++) {
                    if (i === j) {
                        continue;
                    }

                    timePromises.push(
                        window.ymaps.route([points[i], points[j]], {
                            routingMode: routingMode,
                            avoidTrafficJams: true,
                            traffic: 'actual'
                        }).then(route => {
                            const minutes = route.getJamsTime() / 60;
                            timeMatrix[i][j] = minutes;
                            console.log(`Время ${i}-${j}: ${minutes} мин`);
                        }).catch(error => {
                            console.error(`Ошибка маршрута ${i}-${j}:`, error);
                            timeMatrix[i][j] = Infinity;
                        })
                    );
                }
            }

            await Promise.all(timePromises);
        } catch (error) {
            console.error('Ошибка при расчете матрицы времени:', error);
        } finally {
            setIsCalculating(false);
        }

        return timeMatrix.map(row => row.map(val => Number(val)));
    };

    const buildRoute = async () => {
        if (isCalculating || points.length < 2) return;
        setIsCalculating(true);

        try {
            const distanceMatrix = await buildDistanceMatrix(points);
            const timeMatrix = await buildTimeMatrix(points, transportType);
            const firstBlock = blocks[0];
            const edges = [];
            for (let i = 0; i < points.length; i++) {
                for (let j = 0; j < points.length; j++) {
                    if (i !== j) {
                        edges.push({
                            FromPointId: i + 1,
                            ToPointId: j + 1,
                            DistanceCriteria: firstBlock.content === 'Время' ? 0.35 : 0.65,
                            TimeCriteria: firstBlock.content === 'Время' ? 0.65 : 0.35,
                        });
                    }
                }
            }

            const trailData = {
                Name: routeName.trim(),
                UserId: 1,
                DistanceMatrix: distanceMatrix,
                TimeMatrix: timeMatrix,
                Points: points.map((p, index) => ({
                    Id: index + 1,
                    Latitude: p[0],
                    Longitude: p[1],
                    OrderId: index + 1
                })),
                Edges: edges

            };

            const response = await fetch('/api/trail/save', {
                method: 'POST',
                credentials: 'include',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(trailData)
            });

            if (!response.ok) {
                throw new Error('Ошибка при получении упорядоченных точек');
            }

            const result = await response.json();
            console.log('Result from server:', result);

            if (!result?.orderedPoints?.length) {
                throw new Error('Сервер не вернул упорядоченные точки маршрута');
            }

            const validatedPoints = result.orderedPoints.map((point, index) => ({
                Latitude: point.latitude, 
                Longitude: point.longitude,
                OrderId: point.orderId !== undefined ? point.orderId : index + 1
            }));

            validatedPoints.sort((a, b) => {
                const idA = Number(a.OrderId);
                const idB = Number(b.OrderId);
                return idA - idB;
            });

            const ymaps = window.ymaps;
            if (!ymaps) throw new Error('Yandex Maps API не загружен');

            if (multiRouteRef.current) {
                mapRef.current.geoObjects.remove(multiRouteRef.current);
            }

            multiRouteRef.current = new ymaps.multiRouter.MultiRoute({
                referencePoints: validatedPoints.map(p => [p.Latitude, p.Longitude]),
                params: {
                    routingMode: transportType === 'pedestrian' ? 'pedestrian' : 'auto',
                    results: 1,
                    avoidTrafficJams: true, 
                    optimize: true 
                }
            }, {
                boundsAutoApply: true,
                routeActiveStrokeWidth: 6,
                routeActiveStrokeColor: '#64cc67',
                pinIconFillColor: '#64cc67'
            });

            multiRouteRef.current.model.events.add('requestsuccess', () => {
                console.log('Маршрут успешно построен');
            });

            multiRouteRef.current.model.events.add('requesterror', (err) => {
                console.error('Ошибка построения маршрута:', err);
            });

            mapRef.current.geoObjects.add(multiRouteRef.current);
            updateRouteInfo(multiRouteRef.current, validatedPoints.map(p => p.OrderId));

            return { success: true, orderedPoints: validatedPoints };

        } catch (error) {
            console.error('Ошибка:', error);
            alert(`Ошибка построения маршрута: ${error.message}`);
            return { success: false, error: error.message };
        } finally {
            setIsCalculating(false);
        }
    };
    const updateRouteInfo = (multiRoute, optimalOrder) => {
        const activeRoute = multiRoute.getActiveRoute();
        if (!activeRoute) return;

        const distance = activeRoute.properties.get('distance').value;
        const duration = activeRoute.properties.get('durationInTraffic').value;

        setRouteInfo({
            routeName: routeName || 'Без названия',
            transportType: transportType || 'car',
            distance: `${(distance / 1000).toFixed(1)} км`,
            duration: `${Math.round(duration / 60)} мин`,
            points: points.length,
            optimizedOrder: optimalOrder,
            totalDistance: distance,
            totalDuration: duration
        });
    };
    

    if (loadError) {
        return (
            <ErrorContainer>
                Ошибка загрузки карт: {loadError.message}
                <br />
                Пожалуйста, попробуйте перезагрузить страницу
            </ErrorContainer>
        );
    }

    return (
        <Container>
            <LocationInfoCard>
                <EmptyAddress>
                    <EmptyAddressMessage level={4} style={{ fontSize: '14px' }}>
                        {mapReady ? '' : 'Загрузка карты...'}
                    </EmptyAddressMessage>
                    {mapReady && (
                        <div style={{ display: 'flex', alignItems: 'center', gap: '10px', marginTop: '0' }}>
                            <FaCar style={{ fontSize: '24px', cursor: 'pointer' }} onClick={() => setTransportType('car')} />
                        </div>
                    )}

                    <EmptyAddressMessage level={4} style={{ fontSize: '14px' }}>
                        <label htmlFor="routeName">1. Введите имя маршрута</label>
                    </EmptyAddressMessage>
                    <InputField
                        id="routeName"
                        type="text"
                        placeholder="Имя маршрута"
                        style={{ width: '200px', padding: '10px', border: '1px solid black', borderRadius: '4px' }}
                        value={routeName}
                        onChange={(e) => setRouteName(e.target.value)}
                    />
                    <h3 style={{ fontSize: '16px' }}>2. Выберите точки на карте</h3>
                    <div style={{ width: '100%', marginTop: '16px' }}>
                        <h3 style={{ fontSize: '16px' }}>3. Выберите точку отправления</h3>
                        <select
                            value={startPointIndex}
                            onChange={(e) => setStartPointIndex(Number(e.target.value))}
                            style={{
                                padding: '8px',
                                width: '100%',
                                border: '1px solid #d9d9d9',
                                borderRadius: '4px',
                                marginTop: '8px'
                            }}
                        >
                            {points.map((point, index) => (
                                <option key={index} value={index}>
                                    Точка {index + 1} - {addresses[point.join(',')] || 'Адрес не загружен'}
                                </option>
                            ))}
                        </select>
                    </div>

                    <div style={{ width: '100%', marginTop: '16px' }}>
                        <h3 style={{ fontSize: '16px' }}>4. Расставьте приоритет критериев 🠑</h3>
                        <div style={{
                            display: 'flex',
                            flexDirection: 'column',
                            gap: '8px',
                            marginTop: '8px'
                        }}>
                            {blocks.map((block, index) => (
                                <div
                                    key={block.id}
                                    draggable
                                    onDragStart={(e) => handleDragStart(e, index)}
                                    onDragOver={() => handleDragOver(index)}
                                    onDragEnd={handleDragEnd}
                                    style={{
                                        padding: '8px',
                                        border: '1px solid #d9d9d9',
                                        borderRadius: '4px',
                                        backgroundColor: draggedItem?.id === block.id ? '#f0f0f0' : 'white',
                                        cursor: 'move'
                                    }}
                                >
                                    {block.content}
                                </div>
                            ))}
                        </div>
                    </div>

                    <div style={{ width: '100%', marginTop: '16px' }}>
                        <button
                            onClick={isCalculating ? null : buildRoute}
                            disabled={isCalculating || points.length < 2}
                            style={{
                                padding: '8px 16px',
                                background: isCalculating || points.length < 2 ? '#70997b' : '#70997b',
                                color: isCalculating || points.length < 2 ? 'rgba(0, 0, 0, 0.25)' : 'white',
                                border: 'none',
                                borderRadius: '4px',
                                cursor: isCalculating || points.length < 2 ? 'not-allowed' : 'pointer',
                                marginTop: '8px'
                            }}
                        >
                            {isCalculating ? 'Расчет...' : points.length < 2 ? 'Добавьте точки' : 'Рассчитать маршрут'}
                        </button>

                        <button
                            onClick={clearRoute}
                            style={{
                                padding: '8px 16px',
                                background: '#fff',
                                border: '1px solid #453b3c',
                                borderRadius: '4px',
                                cursor: 'pointer',
                                marginLeft: '8px',
                                marginTop: '8px'
                            }}
                        >
                            Очистить
                        </button>
                    </div>

                    {routeInfo?.optimizedOrder && (
                        <RouteInfoContainer>
                            <h3>Информация о маршруте</h3>
                            <p><strong>Имя:</strong> {routeInfo.routeName}</p>
                            <p><strong>Тип:</strong>
                                {routeInfo.transportType === 'car' ? 'Автомобиль' :
                                    routeInfo.transportType === 'bus' ? 'Общественный транспорт' : 'Пешком'}
                            </p>
                            <p><strong>Расстояние:</strong> {routeInfo.distance}</p>
                            <p><strong>Время в пути:</strong> {routeInfo.duration}</p>
                            <p><strong>Количество точек:</strong> {routeInfo.points}</p>
                        </RouteInfoContainer>
                    )}
                </EmptyAddress>
            </LocationInfoCard>

            <MapContainer>
                <div style={{ width: '100%', height: '100%', position: 'relative', ns: "ymaps" }}>
                    <YMaps query={{ apikey: "3b3ba01b-3123-4812-b1bd-546b6b801d07", lang: 'ru_RU', load: "package.full" }}>
                        <Map
                            defaultState={{ center, zoom }}
                            width="100%"
                            height="100%"
                            onClick={handleMapClick}
                            modules={['multiRouter.MultiRoute', 'geocode', 'Polyline', 'templateLayoutFactory']}
                            onLoad={(ymaps) => {
                                window.ymaps = ymaps;
                                setMapReady(true);
                                buildRoute(points);
                            }}
                            instanceRef={mapRef}
                        >
                            {}
                            {points.map((point, index) => {
                                const coordsStr = point.join(',');
                                const address = addresses[coordsStr] || 'Загрузка...';

                                return (
                                    <Placemark
                                        key={index}
                                        geometry={point}
                                        properties={{
                                            hintContent: `Точка ${index + 1}: ${address}`, 
                                            balloonContent: `
                    <b>Точка ${index + 1}</b>
                    <p>${address}</p>
                    <p>Координаты: ${point[0].toFixed(6)}, ${point[1].toFixed(6)}</p>
                ` 
                                        }}
                                        options={{
                                            preset: 'islands#darkGreenCircleIcon', 
                                            iconColor: '#64cc67', 
                                            hideIconOnBalloonOpen: false 
                                        }}
                                    />
                                );
                            })}

                            {}
                            {paths.map((segment, index) => (
                                <Polyline
                                    key={`segment-${index}`}
                                    geometry={segment.getCoordinates()}
                                    options={{
                                        strokeColor: '#64cc67',
                                        strokeWidth: 4 + index,
                                        strokeOpacity: 0.6,
                                    }}
                                />
                            ))}
                        </Map>
                    </YMaps>
                </div>
            </MapContainer>
        </Container >
    );
}