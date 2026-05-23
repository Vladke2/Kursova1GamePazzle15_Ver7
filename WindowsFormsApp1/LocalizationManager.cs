using System.Collections.Generic;

namespace Puzzle15
{
    public enum AppLanguage { Ukrainian, English }

    public static class LocalizationManager
    {
        public static AppLanguage CurrentLanguage { get; set; } = AppLanguage.Ukrainian;

        private static readonly Dictionary<string, Dictionary<AppLanguage, string>> Texts = new Dictionary<string, Dictionary<AppLanguage, string>>
        {
            { "MenuTitle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "П'ятнашки Pro - Меню" }, { AppLanguage.English, "Puzzle 15 Pro - Menu" } } },
            { "InputSize", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Введіть розмір поля (3-10):" }, { AppLanguage.English, "Enter board size (3-10):" } } },
            { "StartGame", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ПОЧАТИ НОВУ ГРУ" }, { AppLanguage.English, "START NEW GAME" } } },
            { "ContinueGame", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ПРОДОВЖИТИ ГРУ" }, { AppLanguage.English, "CONTINUE GAME" } } },
            { "AuthBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "АВТОРИЗАЦІЯ" }, { AppLanguage.English, "LOG IN" } } },
            { "LogoutBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ВИЙТИ З АКАУНТА" }, { AppLanguage.English, "LOG OUT" } } },
            { "SettingsBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "НАЛАШТУВАННЯ" }, { AppLanguage.English, "SETTINGS" } } },
            { "ProfileGuest", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Профіль: Гість" }, { AppLanguage.English, "Profile: Guest" } } },
            { "Profile", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Профіль: " }, { AppLanguage.English, "Profile: " } } },
            { "AuthPrompt", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Авторизуйтесь, щоб зберігати рекорди" }, { AppLanguage.English, "Log in to save your records" } } },

            { "SettingsTitle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Налаштування" }, { AppLanguage.English, "Settings" } } },
            { "LangLabel", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Мова інтерфейсу:" }, { AppLanguage.English, "Interface Language:" } } },
            { "LangToggle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "УКРАЇНСЬКА" }, { AppLanguage.English, "ENGLISH" } } },
            { "ThemeLabel", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Тема:" }, { AppLanguage.English, "Theme:" } } },
            { "ThemeDark", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ТЕМНА" }, { AppLanguage.English, "DARK" } } },
            { "ThemeLight", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "СВІТЛА" }, { AppLanguage.English, "LIGHT" } } },
            { "SpeedrunLabel", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Спідран (хід наведенням):" }, { AppLanguage.English, "Speedrun (hover to move):" } } },
            { "MusicLabel", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Музика в меню:" }, { AppLanguage.English, "Menu Music:" } } },
            { "GradientLabel", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Градієнт фішок:" }, { AppLanguage.English, "Tile Gradient:" } } },
            { "On", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "УВІМК" }, { AppLanguage.English, "ON" } } },
            { "Off", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ВИМК" }, { AppLanguage.English, "OFF" } } },
            { "CloseBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ЗАКРИТИ" }, { AppLanguage.English, "CLOSE" } } },

            { "AuthTitle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Авторизація" }, { AppLanguage.English, "Authorization" } } },
            { "NameLbl", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Нікнейм:" }, { AppLanguage.English, "Nickname:" } } },
            { "PassLbl", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Пароль (мін. 4 симв.):" }, { AppLanguage.English, "Password (min. 4 chars):" } } },
            { "LoginBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "УВІЙТИ" }, { AppLanguage.English, "LOG IN" } } },
            { "RegBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "РЕЄСТРАЦІЯ" }, { AppLanguage.English, "REGISTER" } } },
            { "ErrFillFields", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Заповніть всі поля!" }, { AppLanguage.English, "Please fill in all fields!" } } },
            { "ErrPassLen", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Пароль повинен містити\nне менше 4 символів!" }, { AppLanguage.English, "Password must be\nat least 4 characters long!" } } },
            { "ErrLogin", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Невірний нікнейм або пароль!" }, { AppLanguage.English, "Invalid nickname or password!" } } },
            { "ErrRegExists", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Користувач з таким нікнеймом\nвже існує!" }, { AppLanguage.English, "A user with this nickname\nalready exists!" } } },
            { "SuccReg", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Акаунт успішно створено!\nВи увійшли в систему." }, { AppLanguage.English, "Account successfully created!\nYou are logged in." } } },
            { "ErrorTitle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Помилка" }, { AppLanguage.English, "Error" } } },
            { "SuccessTitle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Успіх" }, { AppLanguage.English, "Success" } } },

            { "GameTitle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "П'ятнашки Pro" }, { AppLanguage.English, "Puzzle 15 Pro" } } },
            { "PauseBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ПАУЗА" }, { AppLanguage.English, "PAUSE" } } },
            { "ResumeBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ПРОДОВЖИТИ" }, { AppLanguage.English, "RESUME" } } },
            { "PauseOverlay", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ГРА НА ПАУЗІ" }, { AppLanguage.English, "GAME PAUSED" } } },
            { "StatsFmt", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Ходи: {0} | Час: {1}" }, { AppLanguage.English, "Moves: {0} | Time: {1}" } } },

            { "VicTitle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Результат" }, { AppLanguage.English, "Result" } } },
            { "VicMsg", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Вітаємо з перемогою!\n\nЧас гри: {0}\nЗроблено ходів: {1}" }, { AppLanguage.English, "Congratulations! You won!\n\nTime: {0}\nMoves made: {1}" } } },
            { "ContinueBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ПРОДОВЖИТИ" }, { AppLanguage.English, "CONTINUE" } } },
            { "OkBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ОК" }, { AppLanguage.English, "OK" } } },
            { "ToMenuBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ГОЛОВНЕ МЕНЮ" }, { AppLanguage.English, "MAIN MENU" } } },
            { "AutoSolveBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "АВТОРОЗВ'ЯЗОК" }, { AppLanguage.English, "AUTO SOLVE" } } },
            { "NoHistory", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Немає збереженої історії ходів\nдля цієї партії!" }, { AppLanguage.English, "No move history available\nfor this session!" } } },
            { "AutoSolveComplete", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Збірка завершена успішно!" }, { AppLanguage.English, "Solving completed successfully!" } } },

            { "StatsBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "СТАТИСТИКА" }, { AppLanguage.English, "STATISTICS" } } },
            { "StatsFormTitle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Статистика" }, { AppLanguage.English, "Statistics" } } },
            { "TabPersonal", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ОСОБИСТА" }, { AppLanguage.English, "PERSONAL" } } },
            { "TabGlobal", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ГЛОБАЛЬНА" }, { AppLanguage.English, "GLOBAL" } } },
            { "NoStats", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Ще немає статистики." }, { AppLanguage.English, "No statistics yet." } } },
            { "PersonalStatsText", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Гравець: {0}\n\nНайкращий час (загалом): {1}\nМінімум ходів (загалом): {2}\n\nСтатистика ігор:\n" }, { AppLanguage.English, "Player: {0}\n\nBest Time (Overall): {1}\nBest Moves (Overall): {2}\n\nGames Statistics:\n" } } },
            { "GlobalStatsText", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ТОП-5 ГРАВЦІВ (Найкращий час)\n\n" }, { AppLanguage.English, "TOP-5 PLAYERS (Best Time) \n\n" } } },

            { "ChangePassBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ЗМІНИТИ ПАРОЛЬ" }, { AppLanguage.English, "CHANGE PASSWORD" } } },
            { "ChangePassTitle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Зміна пароля" }, { AppLanguage.English, "Change Password" } } },
            { "OldPassLbl", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Старий пароль:" }, { AppLanguage.English, "Old password:" } } },
            { "NewPassLbl", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Новий пароль:" }, { AppLanguage.English, "New password:" } } },
            { "ConfirmPassLbl", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Підтвердіть пароль:" }, { AppLanguage.English, "Confirm password:" } } },
            { "ErrWrongOldPass", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Невірний старий пароль!" }, { AppLanguage.English, "Incorrect old password!" } } },
            { "ErrPassMismatch", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Нові паролі не співпадають!" }, { AppLanguage.English, "New passwords do not match!" } } },
            { "SuccPassChanged", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Пароль успішно змінено!" }, { AppLanguage.English, "Password successfully changed!" } } },
            { "ErrGuestSize", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Для гри на сітках більших за 4x4 необхідно авторизуватися!" }, { AppLanguage.English, "You need to log in to play on grids larger than 4x4!" } } },

            { "RulesBtn", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "ПРАВИЛА ГРИ" }, { AppLanguage.English, "GAME RULES" } } },
            { "RulesTitle", new Dictionary<AppLanguage, string> { { AppLanguage.Ukrainian, "Правила гри" }, { AppLanguage.English, "Game Rules" } } },
            { "RulesText", new Dictionary<AppLanguage, string> {
                { AppLanguage.Ukrainian, "МЕТА ГРИ:\nРозставити фішки по порядку (від 1 до 15 або більше, залежно від розміру), залишивши порожню клітинку в правому нижньому куті.\n\nКЕРУВАННЯ:\nНатискайте на фішку поруч з порожньою клітинкою, щоб посунути її. Якщо у налаштуваннях увімкнено 'Спідран', фішки будуть рухатися просто при наведенні курсора миші.\n\nХІД НАЗАД:\nКнопка 'Назад' скасовує вашу останню дію, але додає +1 до лічильника ходів. Зловживати не вийде!\n\nАВТОРОЗВ'ЯЗОК:\nГра сама прорахує ідеальний шлях і складе пазл за вас. Проте майте на увазі: якщо ви використовуєте авторозв'язок, ваш рекорд за цю партію НЕ буде збережено у статистику.\n\nОБМЕЖЕННЯ:\nГравці без акаунта (Гості) можуть грати лише на полях 3x3 та 4x4. Для доступу до великих полів необхідно зареєструватися." },
                { AppLanguage.English, "GOAL:\nArrange the tiles in numerical order, leaving the empty space in the bottom-right corner.\n\nCONTROLS:\nClick on a tile next to the empty space to move it. If 'Speedrun' is enabled in settings, tiles will move simply by hovering your mouse over them.\n\nUNDO MOVE:\nThe 'Undo' button cancels your last action but adds +1 to your move counter.\n\nAUTO SOLVE:\nOur Game will calculate the perfect path and solve the puzzle for you. Note: if you use Auto Solve, your record for this session will NOT be saved to statistics.\n\nRESTRICTIONS:\nGuest players can only play on 3x3 and 4x4 grids. To access larger grids, you need to register an account." }
            } }
        };

        public static string Get(string key)
        {
            if (Texts.TryGetValue(key, out var localizedTexts))
            {
                if (localizedTexts.TryGetValue(CurrentLanguage, out string value))
                {
                    return value;
                }
            }
            return key;
        }
    }
}