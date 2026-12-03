import React from 'react';
import { Routes, Route } from 'react-router-dom';
import './App.css';
import About from './The_Split/About';
import Price from './The_Split/Price';
import MainHub from './The_Split/MainHubMap';
import DrinkSelectMenu from './The_Split/DrinkSelectMenu';
import { LoginPage, RegisterPage } from './The_Split/Cabinet/AuthPages';
import ProfileCabinet from './The_Split/Cabinet/ProfileCabinet';

function App() {
  return (
    <div className="App">
      <Routes>
        {/* Главная страница сайта сразу открывает тактическую карту */}
        <Route path="/" element={<MainHub />} />
        
        {/* Остальные роуты для навигации в приложении */}
        <Route path="/About" element={<About />} />
        <Route path="/MainHubMap" element={<MainHub />} />
        <Route path="/Price" element={<Price />} />
        <Route path="/DrinkMenu" element={<DrinkSelectMenu />} />

        {/* Страницы авторизации, регистрации и личного кабинета */}
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/profile" element={<ProfileCabinet />} />
      </Routes>
    </div>
  );
}

export default App;
