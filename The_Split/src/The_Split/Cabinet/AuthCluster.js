import React, { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";

export default function AuthCluster({ showNotification }) {
  const navigate = useNavigate();
  const [currentUser, setCurrentUser] = useState(null);

  useEffect(() => {
    const savedUser = localStorage.getItem("split_bar_agent");
    if (savedUser) {
      setCurrentUser(JSON.parse(savedUser));
    }
  }, []);

  const handleLogout = () => {
    setCurrentUser(null);
    localStorage.removeItem("split_bar_agent");
    if (showNotification) showNotification("Доступ агента отозван!", "error");
    navigate("/");
  };

  return (
    <div className="val-auth-cluster" style={{ display: "flex", alignItems: "center", gap: "10px" }}>
      {!currentUser ? (
        <>
          <button className="val-auth-btn" onClick={() => navigate("/register")}>
            Регистрация
          </button>
          <button className="val-auth-btn val-auth-btn-primary" onClick={() => navigate("/login")}>
            Логин
          </button>
        </>
      ) : (
        <>
          <span className="agent-session-name" style={{ color: "#ff4655", fontWeight: "bold", marginRight: "10px" }}>
            АГЕНТ: {currentUser.username.toUpperCase()}
          </span>
          <button className="val-auth-btn val-cabinet-btn" onClick={() => navigate("/profile")}>
            Личный кабинет
          </button>
          <button className="val-auth-btn" style={{ background: "#222", borderColor: "#444" }} onClick={handleLogout}>
            Выход
          </button>
        </>
      )}
    </div>
  );
}
