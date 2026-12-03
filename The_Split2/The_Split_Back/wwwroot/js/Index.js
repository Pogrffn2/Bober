function chooseSide(sideName) {
    const gates = document.getElementById('splitGates');
    const content = document.getElementById('menuContent');
    const title = document.getElementById('menuMainTitle');

    gates.classList.add('gates-opened');

    // Сбрасываем старые темы, чтобы они не смешивались
    document.body.classList.remove('light-theme', 'dark-theme');

    if (sideName === 'light') {
        title.innerText = "☀️ СВЕТЛАЯ СТОРОНА";
        title.className = "dynamic-title light-title";
        document.body.classList.add('light-theme'); // Включаем светлую тему
    } else {
        title.innerText = "🌙 ТЁМНАЯ СТОРОНА";
        title.className = "dynamic-title dark-title";
        document.body.classList.add('dark-theme'); // Включаем темную тему
    }

    const cards = document.querySelectorAll('.mix-card-wrapper');
    cards.forEach(card => {
        if (card.getAttribute('data-side') === sideName) {
            card.style.display = 'block';
        } else {
            card.style.display = 'none';
        }
    });

    setTimeout(() => {
        gates.style.display = 'none';
        content.classList.remove('hidden-content');
        content.classList.add('fade-in-content');
    }, 600);
}



function toggleCardContent(drinkId) {
    const imgBox = document.getElementById('img-box-' + drinkId);
    const tasteBox = document.getElementById('taste-box-' + drinkId);
    const btn = document.getElementById('btn-' + drinkId);

    if (!tasteBox.classList.contains('active-text')) {
        imgBox.style.setProperty('display', 'none', 'important');
        tasteBox.classList.add('active-text');
        btn.innerText = "Картинка";
    } else {
        imgBox.style.setProperty('display', 'flex', 'important');
        tasteBox.classList.remove('active-text');
        btn.innerText = "Подробнее";
    }
}

function handleImageError(imgElement, cardId) {
    imgElement.style.display = 'none';
    const card = document.getElementById('card-' + cardId);
    if (card) {
        card.classList.add('no-image');
    }
}

function resetGates() {
    const gates = document.getElementById('splitGates');
    const content = document.getElementById('menuContent');

    document.querySelectorAll('.card-image-box').forEach(el => el.style.setProperty('display', 'flex', 'important'));
    document.querySelectorAll('.card-taste-box').forEach(el => el.classList.remove('active-text'));
    document.querySelectorAll('.flip-trigger-btn').forEach(el => el.innerText = "Подробнее");

    // Удаляем классы тем при возврате к экрану выбора
    document.body.classList.remove('light-theme', 'dark-theme');

    content.classList.remove('fade-in-content');
    content.classList.add('hidden-content');

    setTimeout(() => {
        gates.style.display = 'flex';
        gates.classList.remove('gates-opened');
    }, 300);
}


