const workshops = [
    {
        title: "Быстрый старт на Python",
        category: "Программирование",
        duration: 90,
        description: "Базовые конструкции языка, работа со списками и небольшой консольный проект за одно занятие."
    },
    {
        title: "Веб-приложения на ASP.NET Core",
        category: "Программирование",
        duration: 120,
        description: "Razor Pages, маршрутизация, серверная валидация форм и работа с SQLite через Entity Framework Core."
    },
    {
        title: "Прототип лендинга в Figma",
        category: "Дизайн и UI",
        duration: 90,
        description: "Сетка, компоненты, базовый набор стилей и адаптивный макет страницы с нуля."
    }
];

const sessions = [
    {
        title: "Быстрый старт на Python",
        date: "11.12.2026",
        time: "16:00–17:30",
        trainer: "Игорь Бондарь",
        room: "Ауд. 204",
        capacity: 15,
        booked: 4
    },
    {
        title: "Веб-приложения на ASP.NET Core",
        date: "12.12.2026",
        time: "16:00–18:00",
        trainer: "Александр Коваленко",
        room: "Лаб. 310",
        capacity: 12,
        booked: 7
    },
    {
        title: "Прототип лендинга в Figma",
        date: "13.12.2026",
        time: "18:00–19:30",
        trainer: "Мария Савченко",
        room: "Ауд. 108",
        capacity: 10,
        booked: 10
    }
];

const searchInput = document.getElementById("searchText");
const categorySelect = document.getElementById("categoryFilter");
const resetBtn = document.getElementById("resetBtn");
const workshopsGrid = document.getElementById("workshopsGrid");
const sessionsList = document.getElementById("sessionsList");

function renderWorkshops() {
    const query = searchInput.value.trim().toLowerCase();
    const category = categorySelect.value;

    const filtered = workshops.filter(w => {
        const matchesCat = !category || w.category === category;
        const matchesQuery = !query
            || w.title.toLowerCase().includes(query)
            || w.description.toLowerCase().includes(query);
        return matchesCat && matchesQuery;
    });

    if (filtered.length === 0) {
        workshopsGrid.innerHTML = '<div class="empty-box">По выбранным условиям мастер-классы не найдены.</div>';
        return;
    }

    workshopsGrid.innerHTML = filtered.map(w => `
        <article class="catalog-item">
            <div class="catalog-meta">
                <span class="catalog-category">${w.category}</span>
                <span>${w.duration} мин</span>
            </div>
            <h3>${w.title}</h3>
            <p class="catalog-desc">${w.description}</p>
        </article>
    `).join("");
}

function renderSessions() {
    sessionsList.innerHTML = sessions.map(s => {
        const available = Math.max(0, s.capacity - s.booked);
        const badge = available === 0
            ? '<span class="status-badge status-full">Мест нет</span>'
            : '<span class="status-badge status-open">Открыт</span>';

        return `
            <div class="schedule-row">
                <div class="schedule-when">
                    <span class="schedule-date">${s.date}</span>
                    <span class="schedule-time">${s.time}</span>
                </div>
                <div class="schedule-main">
                    <span class="schedule-title">${s.title}</span>
                    <span class="schedule-trainer">${s.trainer}</span>
                </div>
                <div class="schedule-room">${s.room}</div>
                <div class="schedule-seats">Свободно: <strong>${available}</strong> / ${s.capacity}</div>
                <div>${badge}</div>
            </div>
        `;
    }).join("");
}

searchInput.addEventListener("input", renderWorkshops);
categorySelect.addEventListener("change", renderWorkshops);
resetBtn.addEventListener("click", () => {
    searchInput.value = "";
    categorySelect.value = "";
    renderWorkshops();
});

renderWorkshops();
renderSessions();
