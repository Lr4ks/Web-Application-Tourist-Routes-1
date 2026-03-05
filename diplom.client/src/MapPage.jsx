import React from 'react';
import GeocodeMap from './Geocode-map';
import './styles.css'
import Header from './Header';

const MapPage = () => {
    return (
        <div className="background">
            <Header />
            <div className="map-page">
                <GeocodeMap />
            </div>
        </div>
    );
};
export default MapPage;