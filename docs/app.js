(function () {
  const DATA = window.WIKI_DATA;
  let lang = localStorage.getItem("hcr_wiki_lang") || "ru";

  const UI = {
    en: {
      home: "Home",
      panel: "In-Game Panel & Config",
      categories: "Categories",
      contents: "Contents",
      stats: "Statistics",
      behavior: "Behavior",
      loot: "Loot Table",
      proj: "Projectile",
      gore: "Gore",
      vfx: "Visual and Sound Effects",
      crafting: "Crafting",
      usedIn: "Used In",
      obtaining: "Obtaining",
      notes: "Notes",
      history: "History",
      item: "Item",
      equipped: "Equipped",
      projCreated: "Projectile created",
      sprite: "Sprite",
      overview: "Overview",
      added: "Added",
      station: "Station",
      ingredients: "Ingredients",
      result: "Result",
      amount: "Required",
      drop: "Drop",
      qty: "Quantity",
      chance: "Chance",
      version: "Version",
      changes: "Changes",
      prev: "Previous",
      next: "Next",
      all: "All",
      searchPlaceholder: "Search 80 items (EN / RU)...",
      homeLead: "Hidden Content Restored is a tModLoader mod that brings back cut items from Old-Gen Console, 3DS, and Mobile editions, unlocks hidden vanilla items, and gives lore-friendly mechanics and stats to unimplemented placeholder items.",
      homeQuote: "A tModLoader mod that restores unobtainable, unimplemented, and removed Terraria content from the game's files and legacy versions.",
      modFeatures: "Mod Features",
      featuresList: [
        "<strong>In-Game Panel & Config</strong> - collapsible pixel-art menu inside your inventory with category tabs, subcategory sorting, item counters, and scrollbar.",
        "<strong>Natural Obtaining</strong> - recipes, Clothier seasonal & Blood Moon shops, Plantera's Zapinator drop, and planned bosses (Ocram, Lepus) in future updates.",
        "<strong>Multiplayer Ready</strong> - synchronized projectiles, First Fractal clone fixes, trapped chest drops, and server-safe explosions."
      ],
      catDesc: {
        Unobtainable: "Hidden vanilla items with working mechanics unlocked and fixed.",
        Unimplemented: "Empty vanilla placeholders given balanced stats, sprites, and abilities.",
        Removed: "Legacy weapons, ammo, armor, vanity, and materials from Old-Gen, 3DS & Mobile."
      }
    },
    ru: {
      home: "Главная",
      panel: "Панель и настройки",
      categories: "Категории",
      contents: "Содержание",
      stats: "Характеристики",
      behavior: "Механика",
      loot: "Таблица дропа",
      proj: "Снаряд",
      gore: "Гор и осколки",
      vfx: "Визуальные и звуковые эффекты",
      crafting: "Крафт",
      usedIn: "Используется в крафте",
      obtaining: "Получение",
      notes: "Примечания",
      history: "История",
      item: "Предмет",
      equipped: "На персонаже",
      projCreated: "Создаваемый снаряд",
      sprite: "Спрайт",
      overview: "Описание",
      added: "Версия",
      station: "Станция крафта",
      ingredients: "Ингредиенты",
      result: "Предмет",
      amount: "Требуется",
      drop: "Предмет",
      qty: "Количество",
      chance: "Шанс",
      version: "Версия",
      changes: "Изменения",
      prev: "Предыдущий",
      next: "Следующий",
      all: "Все",
      searchPlaceholder: "Поиск по 80 предметам (RU / EN)...",
      homeLead: "Hidden Content Restored - мод для tModLoader, который возвращает вырезанные предметы из старых консольных (Old-Gen), 3DS и мобильных версий Terraria, разблокирует скрытые ванильные предметы и даёт полноценные механики предметам-пустышкам.",
      homeQuote: "Мод для tModLoader, возвращающий недоступный, нереализованный и удалённый контент Terraria из файлов игры и старых версий.",
      modFeatures: "Особенности мода",
      featuresList: [
        "<strong>Панель и настройки</strong> - сворачиваемое пиксельное меню прямо в инвентаре с вкладками категорий, сортировкой по подкатегориям, счётчиками и скроллбаром.",
        "<strong>Обычное получение в игре</strong> - рецепты крафта, сезонные товары и Кровавая луна у Портного, дроп Запинатора с Плантеры, а в будущих версиях - возвращение боссов (Окрам, Заяц).",
        "<strong>Мультиплеер</strong> - синхронизированные снаряды, фикс клонов Первого фрактала, дроп сундуков-ловушек и безопасные взрывы на сервере."
      ],
      catDesc: {
        Unobtainable: "Скрытые ванильные предметы из файлов Terraria с фиксами и разблокировкой.",
        Unimplemented: "Предметы-пустышки, получившие сбалансированные статы, спрайты и механики.",
        Removed: "Оружие, боеприпасы, броня, украшения и материалы из Old-Gen, 3DS и Mobile."
      }
    }
  };

  function t(key) { return UI[lang][key]; }

  function resolveSlug(raw) {
    if (DATA.items[raw]) return "#item/" + raw;
    if (DATA.ruToEn[raw]) return "#item/" + DATA.ruToEn[raw];
    return "#home";
  }

  function formatRich(str) {
    if (!str) return "";
    let s = str;
    // Convert existing <a href="Slug"> to hash links
    s = s.replace(/<a href="([^"]+)">([^<]+)<\/a>/g, (_, target, label) => {
      return `<a href="${resolveSlug(target)}">${label}</a>`;
    });
    // Convert markdown [Label](Target)
    s = s.replace(/\[([^\]]+)\]\(([^)]+)\)/g, (_, label, target) => {
      return `<a href="${resolveSlug(target)}">${label}</a>`;
    });
    // Bold & italic
    s = s.replace(/\*\*([^*]+)\*\*/g, "<strong>$1</strong>");
    s = s.replace(/\*([^*]+)\*/g, "<em>$1</em>");
    return s;
  }

  function formatRarity(val) {
    const v = val.toLowerCase();
    if (v.includes("expert") || v.includes("эксперт")) return `<span class="rar-expert">${val}</span>`;
    if (v.includes("light red") || v.includes("светло-красн")) return `<span class="rar-lightred">${val}</span>`;
    if (v === "red" || v.includes("красн")) return `<span class="rar-red">${val}</span>`;
    if (v.includes("pink") || v.includes("розов")) return `<span class="rar-pink">${val}</span>`;
    if (v.includes("lime") || v.includes("лайм")) return `<span class="rar-lime">${val}</span>`;
    if (v.includes("yellow") || v.includes("жёлт") || v.includes("желт")) return `<span class="rar-yellow">${val}</span>`;
    if (v.includes("orange") || v.includes("оранж")) return `<span class="rar-orange">${val}</span>`;
    if (v.includes("green") || v.includes("зелён") || v.includes("зелен")) return `<span class="rar-green">${val}</span>`;
    if (v.includes("blue") || v.includes("син")) return `<span class="rar-blue">${val}</span>`;
    if (v.includes("white") || v.includes("бел")) return `<span class="rar-white">${val}</span>`;
    return val;
  }

  function renderSidebar(activeRoute) {
    const nav = document.getElementById("sidebar-nav");
    let html = `<div class="nav-group">
      <div class="nav-heading">Wiki</div>
      <a href="#home" class="nav-link ${activeRoute === "home" ? "active" : ""}">${t("home")}</a>
      <a href="#panel" class="nav-link ${activeRoute === "panel" ? "active" : ""}">${t("panel")}</a>
    </div>`;

    html += `<div class="nav-group"><div class="nav-heading">${t("categories")}</div>`;
    for (const cat of DATA.categories) {
      const count = cat.subs.reduce((acc, s) => acc + s.item_ids.length, 0);
      const title = lang === "en" ? cat.title_en : cat.title_ru;
      const isActive = activeRoute === "cat:" + cat.id;
      html += `<a href="#category/${cat.id}" class="nav-link ${isActive ? "active" : ""}">
        <span>${title}</span><span class="nav-count">${count}</span>
      </a>`;
      for (const sub of cat.subs) {
        const st = lang === "en" ? sub.title_en : sub.title_ru;
        html += `<a href="#category/${cat.id}/${sub.id}" class="nav-sub">${st} (${sub.item_ids.length})</a>`;
      }
    }
    html += `</div>`;
    nav.innerHTML = html;
  }

  function renderHome() {
    renderSidebar("home");
    const app = document.getElementById("app");
    const cards = DATA.categories.map(cat => {
      const count = cat.subs.reduce((a, s) => a + s.item_ids.length, 0);
      const title = lang === "en" ? cat.title_en : cat.title_ru;
      return `<a href="#category/${cat.id}" class="cat-card">
        <div class="cat-card-head">
          <span class="cat-card-title">${title}</span>
          <span class="ver-pill">${count}</span>
        </div>
        <div class="cat-card-desc">${UI[lang].catDesc[cat.id]}</div>
      </a>`;
    }).join("");

    app.innerHTML = `
      <div class="article-body">
        <aside class="infobox">
          <div class="infobox-title">
            <div class="infobox-title-main">Hidden Content Restored</div>
            <div class="infobox-title-sub">Official Mod Wiki</div>
          </div>
          <div class="infobox-image" style="gap: 14px;">
            <img src="images/vanilla/FirstFractal.png" alt="First Fractal" class="pixel" style="height:56px;" />
            <img src="images/items/SoulOfBlight.png" alt="Soul of Blight" class="pixel" style="height:44px;" />
            <img src="images/items/Tizona.png" alt="Tizona" class="pixel" style="height:52px;" />
          </div>
          <div class="infobox-section">${t("stats")}</div>
          <div class="infobox-rows">
            <div class="infobox-row"><span class="infobox-key">Mod Version</span><span class="infobox-val"><span class="ver-pill">${DATA.meta.modVersion}</span></span></div>
            <div class="infobox-row"><span class="infobox-key">Wiki Version</span><span class="infobox-val"><span class="ver-pill">${DATA.meta.wikiVersion}</span></span></div>
            <div class="infobox-row"><span class="infobox-key">${lang === "en" ? "Total Items" : "Всего предметов"}</span><span class="infobox-val">80</span></div>
            <div class="infobox-row"><span class="infobox-key">${lang === "en" ? "Languages" : "Языки"}</span><span class="infobox-val">EN / RU</span></div>
          </div>
        </aside>

        <h1 class="page-title">Hidden Content Restored Wiki</h1>
        <div class="page-alt">${DATA.meta.modVersion} &bull; 80 ${lang === "en" ? "restored items" : "восстановленных предметов"}</div>
        <p class="lead-text">${t("homeLead")}</p>
        <div class="tooltip-box">"${t("homeQuote")}"</div>

        <h2 class="sec-title">${t("categories")}</h2>
        <div class="cat-grid">${cards}</div>

        <h2 class="sec-title">${t("modFeatures")}</h2>
        <ul class="wiki-list">
          ${UI[lang].featuresList.map(x => `<li>${x}</li>`).join("")}
        </ul>
      </div>
    `;
  }

  function renderPanel() {
    renderSidebar("panel");
    const app = document.getElementById("app");
    if (lang === "ru") {
      app.innerHTML = `
        <div class="breadcrumbs"><a href="#home">Главная</a><span class="sep">&#9656;</span><span>Панель и настройки</span></div>
        <h1 class="page-title">Панель и настройки</h1>
        <p class="lead-text">Встроенное сворачиваемое пиксельное меню прямо в инвентаре, позволяющее просматривать и брать любые восстановленные предметы с сортировкой по категориям и подкатегориям.</p>
        <h2 class="sec-title">Управление</h2>
        <table class="wiki-table">
          <thead><tr><th>Действие</th><th>Управление</th></tr></thead>
          <tbody>
            <tr><td><strong>Открыть панель</strong></td><td>Открыть инвентарь (Esc), если меню включено в конфиге</td></tr>
            <tr><td><strong>Взять полный стак</strong></td><td>ЛКМ по слоту предмета</td></tr>
            <tr><td><strong>Взять 1 предмет (или удерживать)</strong></td><td>ПКМ по слоту предмета</td></tr>
            <tr><td><strong>Прокрутка списка</strong></td><td>Колёсико мыши или скроллбар</td></tr>
            <tr><td><strong>Свернуть / Развернуть</strong></td><td>Кнопка со стрелкой в правом верхнем углу</td></tr>
          </tbody>
        </table>
        <h2 class="sec-title">Конфиг</h2>
        <p class="lead-text">Настройки -> Настройки модов -> Hidden Content Restored: можно полностью отключить панель (<code>Show Hidden Items Menu = false</code>) для честного прохождения в выживании.</p>
        <h2 class="sec-title">История</h2>
        <table class="wiki-table">
          <thead><tr><th class="col-center" style="width:90px;">Версия</th><th>Изменения</th></tr></thead>
          <tbody>
            <tr><td class="col-center"><span class="ver-pill">v0.3.1</span></td><td>Исправлен критический баг интерфейса, из-за которого не брались предметы ниже области прокрутки.</td></tr>
            <tr><td class="col-center"><span class="ver-pill">v0.3</span></td><td>Переработан дизайн панели: сортировка по подкатегориям, счётчики предметов и скроллбар.</td></tr>
            <tr><td class="col-center"><span class="ver-pill">v0.1</span></td><td>Добавлена сворачиваемая внутриигровая панель Скрытого контента.</td></tr>
          </tbody>
        </table>`;
    } else {
      app.innerHTML = `
        <div class="breadcrumbs"><a href="#home">Home</a><span class="sep">&#9656;</span><span>In-Game Panel & Config</span></div>
        <h1 class="page-title">In-Game Panel & Config</h1>
        <p class="lead-text">A built-in collapsible pixel-art interface inside your inventory allowing you to browse and pick up any restored item sorted by category and subcategory.</p>
        <h2 class="sec-title">Controls</h2>
        <table class="wiki-table">
          <thead><tr><th>Action</th><th>Control</th></tr></thead>
          <tbody>
            <tr><td><strong>Open Panel</strong></td><td>Open your inventory (Esc) while enabled in config</td></tr>
            <tr><td><strong>Take Full Stack</strong></td><td>Left Click on an item slot</td></tr>
            <tr><td><strong>Take 1 Item (or hold)</strong></td><td>Right Click on an item slot</td></tr>
            <tr><td><strong>Scroll List</strong></td><td>Mouse Wheel or drag the scrollbar</td></tr>
            <tr><td><strong>Collapse / Expand</strong></td><td>Click the arrow button in the top-right corner</td></tr>
          </tbody>
        </table>
        <h2 class="sec-title">Configuration</h2>
        <p class="lead-text">Settings -> Mod Configuration -> Hidden Content Restored: disable <code>Show Hidden Items Menu</code> for a pure survival playthrough.</p>
        <h2 class="sec-title">History</h2>
        <table class="wiki-table">
          <thead><tr><th class="col-center" style="width:90px;">Version</th><th>Changes</th></tr></thead>
          <tbody>
            <tr><td class="col-center"><span class="ver-pill">v0.3.1</span></td><td>Fixed a critical UI bug where items below the initial scroll area could not be picked up.</td></tr>
            <tr><td class="col-center"><span class="ver-pill">v0.3</span></td><td>Redesigned the panel with subcategory sorting, item counters, and a custom scrollbar.</td></tr>
            <tr><td class="col-center"><span class="ver-pill">v0.1</span></td><td>Introduced the collapsible Hidden Content inventory panel.</td></tr>
          </tbody>
        </table>`;
    }
  }

  function renderCategory(catId, scrollSubId) {
    const cat = DATA.categories.find(c => c.id === catId);
    if (!cat) return renderHome();
    renderSidebar("cat:" + cat.id);

    const title = lang === "en" ? cat.title_en : cat.title_ru;
    const altTitle = lang === "en" ? cat.title_ru : cat.title_en;
    const hist = lang === "en" ? cat.hist_en : cat.hist_ru;

    let subsHtml = "";
    for (const sub of cat.subs) {
      const subTitle = lang === "en" ? sub.title_en : sub.title_ru;
      const rows = sub.item_ids.map(id => {
        const it = DATA.items[id];
        const nm = lang === "en" ? it.name_en : it.name_ru;
        const sh = lang === "en" ? it.short_en : it.short_ru;
        return `<tr>
          <td class="col-center" style="width:58px;"><a href="#item/${it.id}"><img src="${it.sprite}" alt="${nm}" class="tbl-sprite pixel" /></a></td>
          <td style="width:220px;"><a href="#item/${it.id}"><strong>${nm}</strong></a></td>
          <td>${sh}</td>
          <td class="col-center" style="width:76px;"><span class="ver-pill">${it.added}</span></td>
        </tr>`;
      }).join("");

      subsHtml += `<h2 class="sec-title" id="sub-${sub.id}">${subTitle}</h2>
        <table class="wiki-table">
          <thead><tr><th class="col-center">${t("sprite")}</th><th>${t("item")}</th><th>${t("overview")}</th><th class="col-center">${t("added")}</th></tr></thead>
          <tbody>${rows}</tbody>
        </table>`;
    }

    const histRows = hist.map(([v, ch]) => `<tr><td class="col-center" style="width:90px;"><span class="ver-pill">${v}</span></td><td>${ch}</td></tr>`).join("");

    document.getElementById("app").innerHTML = `
      <div class="breadcrumbs"><a href="#home">${t("home")}</a><span class="sep">&#9656;</span><span>${title}</span></div>
      <h1 class="page-title">${title}</h1>
      <div class="page-alt">${altTitle}</div>
      <p class="lead-text">${UI[lang].catDesc[cat.id]}</p>
      ${subsHtml}
      <h2 class="sec-title">${t("history")}</h2>
      <table class="wiki-table">
        <thead><tr><th class="col-center">${t("version")}</th><th>${t("changes")}</th></tr></thead>
        <tbody>${histRows}</tbody>
      </table>
    `;

    if (scrollSubId) {
      const el = document.getElementById("sub-" + scrollSubId);
      if (el) el.scrollIntoView({ behavior: "smooth", block: "start" });
    }
  }

  function renderItem(slug) {
    const it = DATA.items[slug] || DATA.items[DATA.ruToEn[slug]];
    if (!it) return renderHome();

    const cat = DATA.categories.find(c => c.id === it.cat);
    const sub = cat.subs.find(s => s.id === it.sub);
    renderSidebar("cat:" + cat.id);

    const d = it[lang];
    const name = lang === "en" ? it.name_en : it.name_ru;
    const altName = lang === "en" ? it.name_ru : it.name_en;
    const catTitle = lang === "en" ? cat.title_en : cat.title_ru;
    const subTitle = lang === "en" ? sub.title_en : sub.title_ru;

    // Infobox stats
    const statRows = d.stats.map(([k, v]) => {
      const isRar = k.toLowerCase().includes("rarity") || k.toLowerCase().includes("редкость");
      return `<div class="infobox-row"><span class="infobox-key">${k}</span><span class="infobox-val">${isRar ? formatRarity(v) : v}</span></div>`;
    }).join("");

    // Infobox extra bottom block (Equipped or Projectile created)
    let extraBox = "";
    if (d.second_sprite) {
      const lbl = (d.second_label && (d.second_label.toLowerCase().includes("proj") || d.second_label.toLowerCase().includes("снаряд")))
        ? t("projCreated")
        : t("equipped");
      extraBox = `<div class="infobox-section">${lbl}</div>
        <div class="infobox-extra">
          <img src="${d.second_sprite}" alt="${name}" class="pixel" />
          ${d.proj && lbl === t("projCreated") ? `<span>${d.proj.name}</span>` : ""}
        </div>`;
    }

    // Build sections + dynamic TOC
    const toc = [];
    let bodySections = "";

    function addSec(id, title, innerHtml) {
      toc.push({ id, title });
      bodySections += `<h2 class="sec-title" id="sec-${id}">${title}</h2>${innerHtml}`;
    }

    if (d.mech && d.mech.length) {
      addSec("mech", t("behavior"), `<ul class="wiki-list">${d.mech.map(x => `<li>${formatRich(x)}</li>`).join("")}</ul>`);
    }

    if (d.loot && d.loot.length) {
      const rows = d.loot.map(([a, b, c]) => `<tr><td><strong>${a}</strong></td><td class="col-center">${b}</td><td class="col-center">${c}</td></tr>`).join("");
      addSec("loot", t("loot"), `<table class="wiki-table"><thead><tr><th>${t("drop")}</th><th class="col-center">${t("qty")}</th><th class="col-center">${t("chance")}</th></tr></thead><tbody>${rows}</tbody></table>`);
    }

    if (d.proj) {
      const pRows = d.proj.stats.map(([k, v]) => `<tr><td style="width:200px;"><strong>${k}</strong></td><td>${v}</td></tr>`).join("");
      const pNotes = d.proj.notes.length ? `<ul class="wiki-list">${d.proj.notes.map(x => `<li>${formatRich(x)}</li>`).join("")}</ul>` : "";
      const pHead = d.proj.sprite ? `<div style="display:flex;align-items:center;gap:12px;margin-bottom:10px;"><img src="${d.proj.sprite}" alt="${d.proj.name}" class="pixel" style="max-height:42px;" /><strong>${d.proj.name}</strong></div>` : `<p><strong>${d.proj.name}</strong></p>`;
      addSec("proj", t("proj"), `${pHead}<table class="wiki-table"><tbody>${pRows}</tbody></table>${pNotes}`);
    }

    if (d.gore) {
      const gHead = d.gore.sprite ? `<div style="display:flex;align-items:center;gap:12px;margin-bottom:8px;"><img src="${d.gore.sprite}" alt="${d.gore.name}" class="pixel" style="max-height:38px;" /><strong>${d.gore.name}</strong></div>` : "";
      addSec("gore", t("gore"), `${gHead}<ul class="wiki-list">${d.gore.notes.map(x => `<li>${formatRich(x)}</li>`).join("")}</ul>`);
    }

    if (d.vfx && d.vfx.length) {
      addSec("vfx", t("vfx"), `<ul class="wiki-list">${d.vfx.map(x => `<li>${formatRich(x)}</li>`).join("")}</ul>`);
    }

    if (d.recipes && d.recipes.length) {
      const rows = d.recipes.map(([st, ing]) => `<tr><td style="width:230px;"><strong>${st}</strong></td><td>${formatRich(ing)}</td></tr>`).join("");
      addSec("craft", t("crafting"), `<table class="wiki-table"><thead><tr><th>${t("station")}</th><th>${t("ingredients")}</th></tr></thead><tbody>${rows}</tbody></table>`);
    }

    if (d.used_in && d.used_in.length) {
      const rows = d.used_in.map(([res, amt]) => `<tr><td>${formatRich(res)}</td><td class="col-center" style="width:120px;">${amt}</td></tr>`).join("");
      addSec("used", t("usedIn"), `<table class="wiki-table"><thead><tr><th>${t("result")}</th><th class="col-center">${t("amount")}</th></tr></thead><tbody>${rows}</tbody></table>`);
    }

    if (d.obt && d.obt.length) {
      addSec("obt", t("obtaining"), `<ul class="wiki-list">${d.obt.map(x => `<li>${formatRich(x)}</li>`).join("")}</ul>`);
    }

    if (d.notes && d.notes.length) {
      addSec("notes", t("notes"), `<ul class="wiki-list">${d.notes.map(x => `<li>${formatRich(x)}</li>`).join("")}</ul>`);
    }

    if (d.hist && d.hist.length) {
      const rows = d.hist.map(([v, ch]) => `<tr><td class="col-center" style="width:90px;"><span class="ver-pill">${v}</span></td><td>${formatRich(ch)}</td></tr>`).join("");
      addSec("hist", t("history"), `<table class="wiki-table"><thead><tr><th class="col-center">${t("version")}</th><th>${t("changes")}</th></tr></thead><tbody>${rows}</tbody></table>`);
    }

    // Prev / Next
    const idx = sub.item_ids.indexOf(it.id);
    const prevIt = idx > 0 ? DATA.items[sub.item_ids[idx - 1]] : null;
    const nextIt = idx < sub.item_ids.length - 1 ? DATA.items[sub.item_ids[idx + 1]] : null;
    const prevHtml = prevIt ? `<a href="#item/${prevIt.id}">&larr; ${lang === "en" ? prevIt.name_en : prevIt.name_ru}</a>` : `<span style="color:#475569;">${t("prev")}: -</span>`;
    const nextHtml = nextIt ? `<a href="#item/${nextIt.id}">${lang === "en" ? nextIt.name_en : nextIt.name_ru} &rarr;</a>` : `<span style="color:#475569;">${t("next")}: -</span>`;

    const tocHtml = `<details class="toc-box" open>
      <summary>${t("contents")}</summary>
      <ol>${toc.map(x => `<li><a href="javascript:void(0)" onclick="document.getElementById('sec-${x.id}').scrollIntoView({behavior:'smooth'})">${x.title}</a></li>`).join("")}</ol>
    </details>`;

    document.getElementById("app").innerHTML = `
      <div class="breadcrumbs">
        <a href="#home">${t("home")}</a><span class="sep">&#9656;</span>
        <a href="#category/${cat.id}">${catTitle}</a><span class="sep">&#9656;</span>
        <a href="#category/${cat.id}/${sub.id}">${subTitle}</a><span class="sep">&#9656;</span>
        <span>${name}</span>
      </div>

      <div class="article-body">
        <aside class="infobox">
          <div class="infobox-title">
            <div class="infobox-title-main">${name}</div>
            <div class="infobox-title-sub">${altName}</div>
          </div>
          <div class="infobox-image">
            <img src="${it.sprite}" alt="${name}" class="pixel" />
          </div>
          <div class="infobox-section">${t("stats")}</div>
          <div class="infobox-rows">${statRows}</div>
          ${extraBox}
        </aside>

        <h1 class="page-title">${name}</h1>
        <div class="page-alt">${altName}</div>

        <p class="lead-text"><strong>${name}</strong> - ${formatRich(d.desc_html)}</p>
        ${d.tooltip ? `<div class="tooltip-box">"${d.tooltip}"</div>` : ""}
        ${tocHtml}
        ${bodySections}
      </div>

      <div class="bottom-nav">
        <div class="bottom-nav-side">${prevHtml}</div>
        <div><a href="#category/${cat.id}/${sub.id}"><strong>${t("all")}: ${subTitle}</strong></a></div>
        <div class="bottom-nav-side bottom-nav-right">${nextHtml}</div>
      </div>
    `;
  }

  function route() {
    const hash = (location.hash || "#home").slice(1);
    const parts = hash.split("/");
    const page = parts[0];

    document.getElementById("sidebar").classList.remove("open");
    document.getElementById("search-results").classList.add("hidden");

    if (page === "item" && parts[1]) {
      renderItem(decodeURIComponent(parts[1]));
      window.scrollTo(0, 0);
    } else if (page === "category" && parts[1]) {
      renderCategory(parts[1], parts[2] || null);
      if (!parts[2]) window.scrollTo(0, 0);
    } else if (page === "panel") {
      renderPanel();
      window.scrollTo(0, 0);
    } else {
      renderHome();
      window.scrollTo(0, 0);
    }
  }

  // Language switcher
  function setLang(newLang) {
    lang = newLang;
    localStorage.setItem("hcr_wiki_lang", lang);
    document.getElementById("btn-en").classList.toggle("active", lang === "en");
    document.getElementById("btn-ru").classList.toggle("active", lang === "ru");
    document.getElementById("search-input").placeholder = t("searchPlaceholder");
    route();
  }

  document.getElementById("btn-en").addEventListener("click", () => setLang("en"));
  document.getElementById("btn-ru").addEventListener("click", () => setLang("ru"));
  document.getElementById("menu-toggle").addEventListener("click", () => {
    document.getElementById("sidebar").classList.toggle("open");
  });

  // Live Search
  const searchInput = document.getElementById("search-input");
  const searchResults = document.getElementById("search-results");
  const allItemsList = Object.values(DATA.items);

  searchInput.addEventListener("input", () => {
    const q = searchInput.value.trim().toLowerCase();
    if (!q) {
      searchResults.classList.add("hidden");
      return;
    }
    const hits = allItemsList.filter(it =>
      it.name_en.toLowerCase().includes(q) ||
      it.name_ru.toLowerCase().includes(q) ||
      it.short_en.toLowerCase().includes(q) ||
      it.short_ru.toLowerCase().includes(q)
    ).slice(0, 12);

    if (!hits.length) {
      searchResults.innerHTML = `<div class="search-item"><span class="search-item-sub">${lang === "en" ? "No items found" : "Ничего не найдено"}</span></div>`;
    } else {
      searchResults.innerHTML = hits.map(it => {
        const nm = lang === "en" ? it.name_en : it.name_ru;
        const alt = lang === "en" ? it.name_ru : it.name_en;
        const sh = lang === "en" ? it.short_en : it.short_ru;
        return `<a href="#item/${it.id}" class="search-item">
          <img src="${it.sprite}" alt="${nm}" class="pixel" />
          <div class="search-item-info">
            <span class="search-item-name">${nm} <span style="font-weight:400;color:#64748b;font-size:12px;">(${alt})</span></span>
            <span class="search-item-sub">${sh}</span>
          </div>
        </a>`;
      }).join("");
    }
    searchResults.classList.remove("hidden");
  });

  document.addEventListener("click", (e) => {
    if (!e.target.closest(".search-wrap")) searchResults.classList.add("hidden");
  });

  window.addEventListener("hashchange", route);
  setLang(lang);
})();
