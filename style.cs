
/* =================================
   GLOBAL SETTINGS
================================= */

* {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
}

html {
    scroll-behavior: smooth;
}

body {
    background: #080808;
    color: #ffffff;
    font-family: Arial, Helvetica, sans-serif;
    line-height: 1.6;
}

a {
    text-decoration: none;
    color: inherit;
}

button {
    font-family: inherit;
    cursor: pointer;
}


/* =================================
   NAVIGATION BAR
================================= */

.navbar {
    width: 100%;
    padding: 20px 7%;
    display: flex;
    justify-content: space-between;
    align-items: center;
    background: #111111;
    border-bottom: 1px solid #333333;
    position: sticky;
    top: 0;
    z-index: 100;
}

.logo {
    font-size: 27px;
    font-weight: 900;
    letter-spacing: 2px;
}

.logo span,
footer span {
    color: #888888;
}

.navbar nav {
    display: flex;
    gap: 30px;
}

.navbar nav a {
    color: #cccccc;
    font-size: 14px;
    transition: 0.3s;
}

.navbar nav a:hover {
    color: white;
}

.nav-btn {
    padding: 11px 20px;
    background: white;
    color: black;
    font-size: 12px;
    font-weight: bold;
}


/* =================================
   HERO SECTION
================================= */

.hero {
    min-height: 480px;
    padding: 100px 7%;
    display: flex;
    align-items: center;

    background:
        linear-gradient(90deg, #000000, #151515 70%, #333333);
}

.hero-content {
    max-width: 650px;
}

.tagline {
    color: #999999;
    font-size: 12px;
    font-weight: bold;
    letter-spacing: 4px;
    margin-bottom: 15px;
}

.hero h1 {
    font-size: clamp(42px, 7vw, 75px);
    font-weight: 900;
    line-height: 1.05;
    margin-bottom: 25px;
}

.hero-content > p:not(.tagline) {
    color: #aaaaaa;
    max-width: 530px;
    margin-bottom: 30px;
}

.main-btn {
    display: inline-block;
    padding: 15px 28px;
    background: white;
    color: black;
    font-size: 13px;
    font-weight: bold;
    transition: 0.3s;
}

.main-btn:hover {
    background: #999999;
    transform: translateY(-3px);
}


/* =================================
   COMMON SECTION
================================= */

.section {
    padding: 80px 7%;
}

.section-heading {
    text-align: center;
    margin-bottom: 45px;
}

.section-heading h2 {
    font-size: clamp(26px, 4vw, 38px);
    margin-bottom: 10px;
}

.section-heading > p:last-child {
    color: #999999;
}


/* =================================
   ANATOMY SECTION
================================= */

.anatomy-container {
    display: grid;
    grid-template-columns: 1.2fr 0.8fr;
    gap: 35px;
    align-items: center;
}

.anatomy-box,
.muscle-list {
    background: #141414;
    border: 1px solid #333333;
    padding: 30px;
    border-radius: 12px;
}

.anatomy-box h3,
.muscle-list h3 {
    text-align: center;
    margin-bottom: 20px;
    font-size: 20px;
}

.body-toggle {
    display: flex;
    justify-content: center;
    gap: 12px;
    margin-bottom: 20px;
}

.body-toggle button {
    background: #292929;
    color: white;
    border: 1px solid #555555;
    padding: 10px 20px;
    font-size: 12px;
}

.body-toggle button.active,
.body-toggle button:hover {
    background: white;
    color: black;
}

.body-svg {
    display: block;
    width: 100%;
    max-width: 300px;
    height: 400px;
    margin: auto;
}

.hidden {
    display: none;
}

.body-base {
    fill: #777777;
    stroke: #aaaaaa;
    stroke-width: 2;
}

.muscle {
    fill: #cccccc;
    stroke: #111111;
    stroke-width: 2;
    cursor: pointer;
    transition: 0.2s;
}

.muscle:hover,
.muscle.selected {
    fill: white;
    stroke: black;
    stroke-width: 3;
}

.anatomy-note {
    text-align: center;
    color: #888888;
    font-size: 12px;
    margin-top: 15px;
}

.muscle-list {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 13px;
}

.muscle-list h3 {
    grid-column: span 2;
}

.muscle-list button {
    background: #242424;
    color: white;
    border: 1px solid #444444;
    padding: 16px 8px;
    font-weight: bold;
    font-size: 12px;
    transition: 0.3s;
}

.muscle-list button:hover,
.muscle-list button.active {
    background: white;
    color: black;
}


/* =================================
   EXERCISE SECTION
================================= */

.exercise-section {
    background: #101010;
}

.filters {
    display: flex;
    justify-content: center;
    flex-wrap: wrap;
    gap: 12px;
    margin-bottom: 35px;
}

.filter-btn {
    background: #252525;
    color: white;
    border: 1px solid #555555;
    padding: 12px 22px;
    border-radius: 30px;
    font-size: 12px;
    transition: 0.3s;
}

.filter-btn:hover,
.filter-btn.active {
    background: white;
    color: black;
}

.exercise-grid {
    display: grid;
    grid-template-columns:
        repeat(auto-fit, minmax(240px, 1fr));
    gap: 22px;
}

.exercise-card {
    background: #191919;
    border: 1px solid #333333;
    border-radius: 10px;
    overflow: hidden;
    transition: 0.3s;
}

.exercise-card:hover {
    transform: translateY(-6px);
    border-color: white;
}

.exercise-image {
    width: 100%;
    height: 190px;
    object-fit: cover;
    filter: grayscale(100%);
}

.exercise-info {
    padding: 20px;
}

.exercise-info h3 {
    font-size: 19px;
    margin-bottom: 10px;
}

.exercise-info p {
    color: #999999;
    font-size: 13px;
    margin-bottom: 9px;
}

.exercise-type {
    display: inline-block;
    background: #333333;
    padding: 5px 10px;
    font-size: 11px;
    margin-top: 8px;
}

.video-btn {
    display: inline-block;
    background: white;
    color: black;
    padding: 11px 17px;
    margin-top: 15px;
    font-size: 11px;
    font-weight: bold;
    transition: 0.3s;
}

.video-btn:hover {
    background: #aaaaaa;
}

.empty-message {
    grid-column: 1 / -1;
    text-align: center;
    padding: 55px 15px;
    background: #191919;
    border: 1px dashed #555555;
}

.empty-message p {
    color: #999999;
}


/* =================================
   SCHEDULE SECTION
================================= */

.schedule-grid {
    display: grid;
    grid-template-columns:
        repeat(auto-fit, minmax(180px, 1fr));
    gap: 18px;
}

.schedule-card {
    background: #181818;
    border: 1px solid #444444;
    padding: 25px 18px;
    border-radius: 10px;
    transition: 0.3s;
}

.schedule-card:hover {
    background: #252525;
    transform: translateY(-5px);
}

.schedule-card span {
    display: inline-block;
    background: white;
    color: black;
    padding: 7px 14px;
    font-size: 12px;
    font-weight: bold;
    margin-bottom: 18px;
}

.schedule-card h3 {
    font-size: 17px;
    margin-bottom: 10px;
}

.schedule-card p {
    color: #aaaaaa;
    font-size: 13px;
}

.schedule-card small {
    display: block;
    color: #777777;
    margin-top: 15px;
}

.rest-day {
    border-color: white;
}


/* =================================
   FOOTER
================================= */

footer {
    text-align: center;
    padding: 40px 15px;
    background: #111111;
    border-top: 1px solid #333333;
}

footer h2 {
    font-size: 27px;
    margin-bottom: 12px;
}

footer p {
    color: #888888;
    font-size: 12px;
    margin-top: 8px;
}


/* =================================
   RESPONSIVE DESIGN
================================= */

@media(max-width: 900px) {

    .navbar {
        flex-wrap: wrap;
        gap: 18px;
    }

    .anatomy-container {
        grid-template-columns: 1fr;
    }

}

@media(max-width: 600px) {

    .navbar {
        justify-content: center;
    }

    .navbar nav {
        width: 100%;
        justify-content: center;
        flex-wrap: wrap;
        gap: 15px;
    }

    .nav-btn {
        display: none;
    }

    .hero {
        padding: 75px 6%;
    }

    .section {
        padding: 55px 5%;
    }

    .muscle-list {
        padding: 20px;
    }

    .anatomy-box {
        padding: 15px;
    }

    .body-svg {
        height: 350px;
    }

    .exercise-grid {
        grid-template-columns: 1fr;
    }

    .filters button {
        font-size: 10px;
        padding: 10px 13px;
    }

}
