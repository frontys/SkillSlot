const workshops = [
    {
        title: "Быстрый старт на Python",
        category: "Программирование",
        duration: 90,
        description: "Разберём базовые конструкции Python, работу со списками и напишем небольшой консольный проект с нуля."
    },
    {
        title: "Веб-приложения на ASP.NET Core",
        category: "Программирование",
        duration: 120,
        description: "Познакомимся с Razor Pages, маршрутизацией, валидацией форм и подключением SQLite через EF Core."
    },
    {
        title: "Прототип лендинга в Figma",
        category: "Дизайн и UI",
        duration: 90,
        description: "Создадим адаптивный макет страницы с компонентами, сеткой и базовым UI-китом за одно занятие."
    }
];

const sessions = [
    {
        title: "Быстрый старт на Python",
        category: "Программирование",
        date: "11.12.2026",
        time: "16:00–17:30",
        trainer: "Игорь Бондарь",
        room: "Ауд. 204",
        capacity: 15,
        booked: 4
    },
    {
        title: "Веб-приложения на ASP.NET Core",
        category: "Программирование",
        date: "12.12.2026",
        time: "16:00–18:00",
        trainer: "Александр Коваленко",
        room: "Лаб. 310",
        capacity: 12,
        booked: 7
    },
    {
        title: "Прототип лендинга в Figma",
        category: "Дизайн и UI",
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
const sessionsGrid = document.getElementById("sessionsGrid");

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
        workshopsGrid.innerHTML = '<div class="empty-box"><p>По выбранным параметрам мастер-классы не найдены.</p></div>';
        return;
    }

    workshopsGrid.innerHTML = filtered.map(w => `
        <article class="card">
            <div class="card-top">
                <span class="category-tag">${w.category}</span>
                <span class="duration-tag">${w.duration} мин</span>
            </div>
            <h3>${w.title}</h3>
            <p class="card-desc">${w.description}</p>
        </article>
    `).join("");
}

function renderSessions() {
    sessionsGrid.innerHTML = sessions.map(s => {
        const available = Math.max(0, s.capacity - s.booked);
        const badge = available === 0
            ? '<span class="status-badge status-full">Мест нет</span>'
            : '<span class="status-badge status-open">Открыт</span>';

        return `
            <article class="card">
                <div class="card-top">
                    <span class="category-tag">${s.category}</span>
                    ${badge}
                </div>
                <h3>${s.title}</h3>
                <ul class="meta-list">
                    <li><strong>Дата:</strong> ${s.date}</li>
                    <li><strong>Время:</strong> ${s.time}</li>
                    <li><strong>Ведущий:</strong> ${s.trainer}</li>
                    <li><strong>Аудитория:</strong> ${s.room}</li>
                    <li><strong>Свободных мест:</strong> ${available} из ${s.capacity}</li>
                </ul>
            </article>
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
