import React, { useState } from "react";
import { useNavigate, Link } from "react-router-dom";
import "../../Styles/CabinetStyle.css";

// СТРАНИЦА ВХОДА (аналог Login.cshtml)
export function LoginPage() {
  const navigate = useNavigate();
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  const handleLogin = async (e) => {
    e.preventDefault();
    setError("");

    try {
      const res = await fetch("http://localhost/login.php", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ username, password }),
      });

      const data = await res.json();

      if (!res.ok || !data.id) {
        return setError(data.message || "Неверный логин или пароль.");
      }

      // Сохраняем сессию пользователя и открываем личный кабинет
      localStorage.setItem("split_bar_agent", JSON.stringify(data));
      navigate("/profile");
    } catch (err) {
      setError("Сбой связи с сервером XAMPP (проверьте, запущен ли Apache).");
    }
  };

  return (
    <div className="main-content-container">
      <div className="login-card-layout">
        <h2>Вход в аккаунт</h2>
        <p className="subtitle-text">Добро пожаловать обратно</p>

        {error && (
          <div className="text-danger" style={{ marginBottom: "15px" }}>
            {error}
          </div>
        )}

        <form onSubmit={handleLogin}>
          <table className="table-auth">
            <tbody>
              <tr>
                <td>
                  <label>Логин:</label>
                </td>
                <td>
                  <input
                    className="form-control"
                    placeholder="Введите логин"
                    value={username}
                    onChange={(e) => setUsername(e.target.value)}
                    required
                  />
                </td>
              </tr>
              <tr>
                <td>
                  <label>Пароль:</label>
                </td>
                <td>
                  <input
                    type="password"
                    className="form-control"
                    placeholder="Введите пароль"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    required
                  />
                </td>
              </tr>
              <tr>
                <td></td>
                <td>
                  <button type="submit" className="split-btn w-100">
                    ВОЙТИ
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </form>

        <div className="login-redirect-footer">
          <span>Ещё нет аккаунта? </span>
          <Link to="/register" className="back-link">
            Регистрация
          </Link>
          <div style={{ marginTop: "12px" }}>
            <Link
              to="/"
              className="back-link"
              style={{ color: "#8b9bb4", fontSize: "12px", fontWeight: "normal" }}
            >
              ← Вернуться на главную карту
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
}

// СТРАНИЦА РЕГИСТРАЦИИ (аналог Register.cshtml)
export function RegisterPage() {
  const navigate = useNavigate();
  const [username, setUsername] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [error, setError] = useState("");
  const [successMsg, setSuccessMsg] = useState("");

  const handleRegister = async (e) => {
    e.preventDefault();
    setError("");

    if (password !== confirmPassword) {
      return setError("Пароли не совпадают.");
    }

    try {
      const res = await fetch("http://localhost/register.php", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ username, email, password }),
      });

      const data = await res.json();

      if (!data.success) {
        return setError(data.message || "Ошибка регистрации.");
      }

      // Показываем красивое сообщение и через 1.5 секунды переводим на вход
      setSuccessMsg("АККАУНТ СОЗДАН // ПЕРЕНАПРАВЛЕНИЕ НА ВХОД...");
      setTimeout(() => {
        navigate("/login");
      }, 1500);
    } catch (err) {
      setError("Сбой связи с сервером XAMPP (проверьте, запущен ли Apache).");
    }
  };

  return (
    <div className="main-content-container">
      <div className="login-card-layout">
        <h2>Регистрация</h2>
        <p className="subtitle-text">Создайте новый аккаунт</p>

        {error && (
          <div className="text-danger" style={{ marginBottom: "15px" }}>
            {error}
          </div>
        )}

        {successMsg && (
          <div className="split-badge-info" style={{ marginBottom: "15px" }}>
            {successMsg}
          </div>
        )}

        <form onSubmit={handleRegister}>
          <table className="table-auth">
            <tbody>
              <tr>
                <td>
                  <label>Логин:</label>
                </td>
                <td>
                  <input
                    className="form-control"
                    placeholder="Придумайте логин"
                    value={username}
                    onChange={(e) => setUsername(e.target.value)}
                    required
                  />
                </td>
              </tr>
              <tr>
                <td>
                  <label>Email:</label>
                </td>
                <td>
                  <input
                    type="email"
                    className="form-control"
                    placeholder="user@example.com"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    required
                  />
                </td>
              </tr>
              <tr>
                <td>
                  <label>Пароль:</label>
                </td>
                <td>
                  <input
                    type="password"
                    className="form-control"
                    placeholder="Придумайте пароль"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    required
                  />
                </td>
              </tr>
              <tr>
                <td>
                  <label>Повтор:</label>
                </td>
                <td>
                  <input
                    type="password"
                    className="form-control"
                    placeholder="Повторите пароль"
                    value={confirmPassword}
                    onChange={(e) => setConfirmPassword(e.target.value)}
                    required
                  />
                </td>
              </tr>
              <tr>
                <td></td>
                <td>
                  <button type="submit" className="split-btn w-100">
                    СОЗДАТЬ
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </form>

        <div className="login-redirect-footer">
          <span>Уже есть аккаунт? </span>
          <Link to="/login" className="back-link">
            Войти
          </Link>
          <div style={{ marginTop: "12px" }}>
            <Link
              to="/"
              className="back-link"
              style={{ color: "#8b9bb4", fontSize: "12px", fontWeight: "normal" }}
            >
              ← Вернуться на главную карту
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
}
