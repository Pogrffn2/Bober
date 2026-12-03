import React, { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import "../../Styles/CabinetStyle.css";

export default function ProfileCabinet() {
  const navigate = useNavigate();
  const [user, setUser] = useState(null);
  const [tab, setTab] = useState("Index");
  const [products, setProducts] = useState([]);
  const [reviews, setReviews] = useState([]);
  const [editItem, setEditItem] = useState(null);
  const [msg, setMsg] = useState({ error: "", success: "" });
    const [deleteTargetId, setDeleteTargetId] = useState(null);
  const [toastText, setToastText] = useState("");

  const showToast = (text) => {
    setToastText(text);
    setTimeout(() => setToastText(""), 3500);
  };


  useEffect(() => {
    const saved = localStorage.getItem("split_bar_agent");
    if (!saved) {
      navigate("/login");
      return;
    }
    const parsedUser = JSON.parse(saved);
    setUser(parsedUser);
    loadData(parsedUser);
  }, [navigate]);

  const loadData = async (currentUser) => {
    try {
      const prodRes = await fetch("http://localhost/cabinet.php?action=getProducts");
      setProducts(await prodRes.json());

      if (currentUser.role !== "Admin") {
        const revRes = await fetch(`http://localhost/cabinet.php?action=getReviews&userId=${currentUser.id}`);
        setReviews(await revRes.json());
      }
    } catch (err) {
      console.error("Ошибка загрузки данных кабинета:", err);
    }
  };

  if (!user) return null;

  const isAdmin = user.role === "Admin";
  const firstLetter = user.username ? user.username.substring(0, 1).toUpperCase() : "U";
  const itemsCount = isAdmin ? products.length : reviews.length;

  const handleLogout = () => {
    localStorage.removeItem("split_bar_agent");
    navigate("/login");
  };

  const handleSaveItem = async (e) => {
    e.preventDefault();
    const form = new FormData(e.target);

    if (isAdmin) {
      const payload = {
        Id: editItem ? editItem.Id : null,
        CharterName: form.get("CharacterName"),
        DrinkName: form.get("DrinkName"),
        Category: form.get("Category"),
        Price: form.get("Price"),
        ViewDescripiton: form.get("ViewDescription"),
        TasteDescripiton: form.get("TasteDescription"),
      };
      await fetch("http://localhost/cabinet.php?action=saveProduct", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload),
      });
    } else {
      const payload = {
        id: editItem ? editItem.id : null,
        user_id: user.id,
        product_id: form.get("ProductId"),
        rating: form.get("Rating"),
        comment: form.get("Comment"),
      };
      await fetch("http://localhost/cabinet.php?action=saveReview", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload),
      });
    }

    setEditItem(null);
    await loadData(user);
    setTab("MyItems");
  };

  // Открываем авторское окно подтверждения
  const handleDelete = (id) => {
    setDeleteTargetId(id);
  };

  // Выполняем удаление после нажатия «Подтвердить» в модалке
  const confirmDelete = async () => {
    if (!deleteTargetId) return;
    const action = isAdmin ? "deleteProduct" : "deleteReview";
    await fetch(`http://localhost/cabinet.php?action=${action}`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ id: deleteTargetId }),
    });
    setDeleteTargetId(null);
    await loadData(user);
    showToast("ЗАПИСЬ УСПЕШНО УДАЛЕНА ИЗ БАЗЫ");
  };


  const handleProfileUpdate = async (e) => {
    e.preventDefault();
    setMsg({ error: "", success: "" });
    const form = new FormData(e.target);
    const updated = { ...user, username: form.get("Username"), email: form.get("Email") };

    await fetch("http://localhost/cabinet.php?action=updateProfile", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(updated),
    });

    setUser(updated);
    localStorage.setItem("split_bar_agent", JSON.stringify(updated));
    setMsg({ error: "", success: "Личные данные успешно сохранены." });
  };

  const handlePasswordChange = async (e) => {
    e.preventDefault();
    setMsg({ error: "", success: "" });
    const form = new FormData(e.target);
    if (form.get("newPassword") !== form.get("confirmPassword")) {
      return setMsg({ error: "Новый пароль и подтверждение не совпадают.", success: "" });
    }

    const res = await fetch("http://localhost/cabinet.php?action=changePassword", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        id: user.id,
        oldPassword: form.get("oldPassword"),
        newPassword: form.get("newPassword"),
      }),
    });
    const data = await res.json();
    if (!res.ok) return setMsg({ error: data.message, success: "" });

    e.target.reset();
    setMsg({ error: "", success: data.message });
  };
  return (
    <div className="cabinet-wrapper">
      <div className="hud-cabinet-grid">
        {/* БОКОВАЯ ПАНЕЛЬ (_CabinetSidebar.cshtml) */}
        <aside className="hud-profile-panel">
          <div className="hud-avatar-box">
            <div className="hud-avatar-letter">{firstLetter}</div>
            <div className="hud-user-meta">
              <h3>{user.username}</h3>
              <span className={`hud-role-tag ${isAdmin ? "is-admin" : ""}`}>
                {isAdmin ? "ADMIN // FULL ACCESS" : "USER // STANDARD"}
              </span>
            </div>
          </div>

          <nav className="hud-sidebar-nav">
            <button className={`hud-nav-item ${tab === "Index" ? "active" : ""}`} onClick={() => setTab("Index")}>
              <span>01 // Главная ЛК</span><span>→</span>
            </button>
            <button className={`hud-nav-item ${tab === "MyItems" || tab === "Edit" ? "active" : ""}`} onClick={() => setTab("MyItems")}>
              <span>02 // {isAdmin ? "База напитков" : "Мои отзывы"}</span><span>→</span>
            </button>
            <button className={`hud-nav-item ${tab === "Create" ? "active" : ""}`} onClick={() => { setEditItem(null); setTab("Create"); }}>
              <span>03 // {isAdmin ? "Добавить напиток" : "Написать отзыв"}</span><span>+</span>
            </button>
            <button className={`hud-nav-item ${tab === "Profile" ? "active" : ""}`} onClick={() => { setMsg({ error: "", success: "" }); setTab("Profile"); }}>
              <span>04 // Личный профиль</span><span>→</span>
            </button>
            <button className={`hud-nav-item ${tab === "ChangePassword" ? "active" : ""}`} onClick={() => { setMsg({ error: "", success: "" }); setTab("ChangePassword"); }}>
              <span>05 // Смена пароля</span><span>→</span>
            </button>
            <button className="hud-nav-item" onClick={() => navigate("/")}>
              <span>00 // На главную сайта</span><span>⌂</span>
            </button>
          </nav>

          <button onClick={handleLogout} className="split-btn split-btn-danger" style={{ width: "100%" }}>
            ВЫЙТИ ИЗ АККАУНТА
          </button>
        </aside>

        {/* РАБОЧАЯ ПАНЕЛЬ */}
        <section className="hud-work-panel">
          {/* 01. ОБЗОР (Index.cshtml) */}
          {tab === "Index" && (
            <>
              <div className="hud-section-header">
                <div>
                  <div className="hud-section-code">TERMINAL // OVERVIEW</div>
                  <h2>Добро пожаловать, {user.username}</h2>
                </div>
                <div className="split-badge-info">
                  У вас <strong>{itemsCount}</strong> {isAdmin ? "напитков в базе" : "отзывов"}
                </div>
              </div>

              <div className="hud-tiles-grid">
                <div className="hud-tile" onClick={() => setTab("MyItems")}>
                  <div className="hud-tile-code">MOD // 01 — {isAdmin ? "DATABASE" : "REVIEWS"}</div>
                  <h4 className="hud-tile-title">{isAdmin ? "Управление напитками" : "Мои отзывы"}</h4>
                  <p className="hud-tile-desc">{isAdmin ? "Просмотр, редактирование и удаление всех позиций барной карты." : "Просмотр, редактирование и удаление ваших отзывов о напитках."}</p>
                </div>

                <div className="hud-tile" onClick={() => { setEditItem(null); setTab("Create"); }}>
                  <div className="hud-tile-code">MOD // 02 — NEW ENTRY</div>
                  <h4 className="hud-tile-title">{isAdmin ? "+ Добавить напиток" : "+ Написать отзыв"}</h4>
                  <p className="hud-tile-desc">{isAdmin ? "Создание новой авторской позиции для Светлой или Тёмной стороны." : "Выберите напиток из меню и поделитесь впечатлениями."}</p>
                </div>

                <div className="hud-tile" onClick={() => setTab("Profile")}>
                  <div className="hud-tile-code">MOD // 03 — ACCOUNT</div>
                  <h4 className="hud-tile-title">Личный профиль</h4>
                  <p className="hud-tile-desc">Редактирование логина, email и просмотр даты регистрации.</p>
                </div>

                <div className="hud-tile" onClick={() => setTab("ChangePassword")}>
                  <div className="hud-tile-code">MOD // 04 — SECURITY</div>
                  <h4 className="hud-tile-title">Смена пароля</h4>
                  <p className="hud-tile-desc">Обновление ключа доступа с криптографическим хешированием.</p>
                </div>
              </div>
            </>
          )}

          {/* 02. СПИСОК (MyItems.cshtml) */}
          {tab === "MyItems" && (
            <>
              <div className="hud-section-header">
                <div>
                  <div className="hud-section-code">{isAdmin ? "DATABASE // PRODUCTS" : "ACCOUNT // MY REVIEWS"}</div>
                  <h2>{isAdmin ? "Управление напитками" : "Мои отзывы"}</h2>
                </div>
                <button className="split-btn" onClick={() => { setEditItem(null); setTab("Create"); }}>
                  {isAdmin ? "+ Добавить напиток" : "+ Написать отзыв"}
                </button>
              </div>

              {isAdmin ? (
                <table className="split-table">
                  <thead>
                    <tr><th>ID</th><th>Персонаж</th><th>Напиток</th><th>Сторона</th><th>Цена</th><th>Действия</th></tr>
                  </thead>
                  <tbody>
                    {products.map((item) => (
                      <tr key={item.Id}>
                        <td><strong>#{item.Id}</strong></td>
                        <td>{item.CharterName}</td>
                        <td>{item.DrinkName}</td>
                        <td><span className={`side-pill ${item.Category}`}>{item.Category}</span></td>
                        <td><strong>{Number(item.Price).toFixed(0)} ₽</strong></td>
                        <td>
                          <button className="split-btn split-btn-outline btn-xs" onClick={() => { setEditItem(item); setTab("Edit"); }}>Изменить</button>
                          <button className="split-btn split-btn-danger btn-xs" onClick={() => handleDelete(item.Id)}>Удалить</button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              ) : (
                <table className="split-table">
                  <thead>
                    <tr><th>Напиток</th><th>Оценка</th><th>Комментарий</th><th>Дата</th><th>Действия</th></tr>
                  </thead>
                  <tbody>
                    {reviews.map((rev) => (
                      <tr key={rev.id}>
                        <td><strong>{rev.DrinkName}</strong></td>
                        <td style={{ color: "#ff6838", fontWeight: "bold" }}>{rev.rating} / 5 ★</td>
                        <td>{rev.comment}</td>
                        <td style={{ fontSize: "11px", color: "#848b82" }}>{rev.created_at}</td>
                        <td>
                          <button className="split-btn split-btn-outline btn-xs" onClick={() => { setEditItem(rev); setTab("Edit"); }}>Изменить</button>
                          <button className="split-btn split-btn-danger btn-xs" onClick={() => handleDelete(rev.id)}>Удалить</button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </>
          )}
          {/* 03. СОЗДАНИЕ / РЕДАКТИРОВАНИЕ (Create.cshtml & Edit.cshtml) */}
          {(tab === "Create" || tab === "Edit") && (
            <>
              <div className="hud-section-header">
                <div>
                  <div className="hud-section-code">{isAdmin ? "DATABASE // PRODUCT" : "REVIEWS // ENTRY"}</div>
                  <h2>{tab === "Edit" ? "Редактирование записи" : isAdmin ? "Новый напиток" : "Оставить отзыв о напитке"}</h2>
                </div>
              </div>

              <form onSubmit={handleSaveItem} className="hud-form-grid">
                {isAdmin ? (
                  <>
                    <div className="input-field-group">
                      <label>Персонаж (CharacterName)</label>
                      <input name="CharacterName" defaultValue={editItem?.CharterName || ""} className="form-control" required />
                    </div>
                    <div className="input-field-group">
                      <label>Название напитка (DrinkName)</label>
                      <input name="DrinkName" defaultValue={editItem?.DrinkName || ""} className="form-control" required />
                    </div>
                    <div className="input-field-group">
                      <label>Сторона (Category)</label>
                      <select name="Category" defaultValue={editItem?.Category || "light"} className="form-control" required>
                        <option value="light">Светлая сторона (light)</option>
                        <option value="dark">Тёмная сторона (dark)</option>
                      </select>
                    </div>
                    <div className="input-field-group">
                      <label>Цена (Price)</label>
                      <input name="Price" type="number" step="0.01" defaultValue={editItem?.Price || ""} className="form-control" required />
                    </div>
                    <div className="input-field-group hud-form-full">
                      <label>Описание внешнего вида (ViewDescription)</label>
                      <textarea name="ViewDescription" defaultValue={editItem?.ViewDescripiton || ""} className="form-control" rows="2" required />
                    </div>
                    <div className="input-field-group hud-form-full">
                      <label>Профиль вкуса (TasteDescription)</label>
                      <textarea name="TasteDescription" defaultValue={editItem?.TasteDescripiton || ""} className="form-control" rows="2" required />
                    </div>
                  </>
                ) : (
                  <>
                    <div className="input-field-group">
                      <label>Выберите напиток из меню</label>
                      <select name="ProductId" defaultValue={editItem?.product_id || ""} className="form-control" required>
                        {products.map((p) => (
                          <option key={p.Id} value={p.Id}>{p.DrinkName} ({p.CharterName})</option>
                        ))}
                      </select>
                    </div>
                    <div className="input-field-group">
                      <label>Оценка (от 1 до 5)</label>
                      <select name="Rating" defaultValue={editItem?.rating || 5} className="form-control" required>
                        <option value="5">5 ★ — Шедевр</option>
                        <option value="4">4 ★ — Отлично</option>
                        <option value="3">3 ★ — Нормально</option>
                        <option value="2">2 ★ — Слабо</option>
                        <option value="1">1 ★ — Не понравилось</option>
                      </select>
                    </div>
                    <div className="input-field-group hud-form-full">
                      <label>Ваш отзыв</label>
                      <textarea name="Comment" defaultValue={editItem?.comment || ""} className="form-control" rows="3" placeholder="Опишите вкус, подачу и атмосферу..." required />
                    </div>
                  </>
                )}

                <div className="hud-form-full" style={{ display: "flex", gap: "10px", justifyContent: "flex-end" }}>
                  <button type="button" className="split-btn split-btn-outline" onClick={() => setTab("MyItems")}>Отмена</button>
                  <button type="submit" className="split-btn">Сохранить в базу</button>
                </div>
              </form>
            </>
          )}

          {/* 04. ПРОФИЛЬ (Profile.cshtml) */}
          {tab === "Profile" && (
            <>
              <div className="hud-section-header">
                <div>
                  <div className="hud-section-code">ACCOUNT // PROFILE</div>
                  <h2>Личные данные</h2>
                </div>
                <div className="split-badge-info">Дата регистрации: <strong>{user.created_at || "Не указана"}</strong></div>
              </div>

              {msg.success && <div className="split-badge-info" style={{ marginBottom: "15px" }}>{msg.success}</div>}

              <form onSubmit={handleProfileUpdate} className="hud-form-grid">
                <div className="input-field-group">
                  <label>Логин (Username)</label>
                  <input name="Username" defaultValue={user.username} className="form-control" required />
                </div>
                <div className="input-field-group">
                  <label>Email</label>
                  <input name="Email" type="email" defaultValue={user.email || ""} className="form-control" required />
                </div>
                <div className="hud-form-full">
                  <button type="submit" className="split-btn">Сохранить изменения</button>
                </div>
              </form>
            </>
          )}

          {/* 05. СМЕНА ПАРОЛЯ (ChangePassword.cshtml) */}
          {tab === "ChangePassword" && (
            <>
              <div className="hud-section-header">
                <div>
                  <div className="hud-section-code">SECURITY // PASSWORD</div>
                  <h2>Смена пароля</h2>
                </div>
              </div>

              {msg.error && <div className="alert-danger" style={{ marginBottom: "15px" }}>{msg.error}</div>}
              {msg.success && <div className="split-badge-info" style={{ marginBottom: "15px" }}>{msg.success}</div>}

              <form onSubmit={handlePasswordChange} style={{ maxWidth: "450px" }}>
                <div className="input-field-group">
                  <label>Старый пароль</label>
                  <input type="password" name="oldPassword" className="form-control" required />
                </div>
                <div className="input-field-group">
                  <label>Новый пароль</label>
                  <input type="password" name="newPassword" className="form-control" required />
                </div>
                <div className="input-field-group">
                  <label>Подтвердите новый пароль</label>
                  <input type="password" name="confirmPassword" className="form-control" required />
                </div>
                <button type="submit" className="split-btn">Обновить пароль</button>
              </form>
            </>
          )}
        </section>
      </div>

      {/* АВТОРСКОЕ МОДАЛЬНОЕ ОКНО ПОДТВЕРЖДЕНИЯ УДАЛЕНИЯ */}
      {deleteTargetId && (
        <div className="hud-modal-overlay" onClick={() => setDeleteTargetId(null)}>
          <div className="hud-modal-box" onClick={(e) => e.stopPropagation()}>
            <div className="hud-modal-code">SYSTEM // WARNING</div>
            <h3 className="hud-modal-title">Подтвердите действие</h3>
            <p className="hud-modal-text">
              Вы действительно хотите безвозвратно удалить выбранную запись из базы данных?
            </p>
            <div className="hud-modal-actions">
              <button
                type="button"
                className="split-btn split-btn-outline"
                onClick={() => setDeleteTargetId(null)}
              >
                Отмена
              </button>
              <button
                type="button"
                className="split-btn split-btn-danger"
                onClick={confirmDelete}
              >
                Удалить запись
              </button>
            </div>
          </div>
        </div>
      )}

      {/* ТАКТИЧЕСКОЕ УВЕДОМЛЕНИЕ */}
      {toastText && <div className="hud-toast">{toastText}</div>}
    </div>
  );
}
