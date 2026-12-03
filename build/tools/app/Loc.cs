using System;

namespace TiaBackup
{
    /// <summary>UI strings. Default language is Russian ("ru"). English is "en".</summary>
    static class Loc
    {
        static string _code = "ru";

        public static string Code { get { return _code; } }
        public static bool IsEn { get { return _code == "en"; } }

        public static void Set(string code)
        {
            string c = (code ?? "").Trim().ToLowerInvariant();
            _code = (c == "en") ? "en" : "ru";
        }

        static string T(string ru, string en) { return IsEn ? en : ru; }

        // ── Common ──
        public static string AppName { get { return "TIA Backup"; } }
        public static string AlreadyRunning { get { return T("TIA Backup уже запущен (смотрите значок в трее).", "TIA Backup is already running (see the tray icon)."); } }
        public static string Cancel { get { return T("Отмена", "Cancel"); } }
        public static string Save { get { return T("Сохранить", "Save"); } }
        public static string Close { get { return T("Закрыть", "Close"); } }
        public static string Exit { get { return T("Выход", "Exit"); } }
        public static string Continue { get { return T("Продолжить", "Continue"); } }
        public static string Untitled { get { return T("Без названия", "Untitled"); } }
        public static string RuleDefaultName { get { return T("Правило", "Rule"); } }
        public static string NewRuleName { get { return T("Новое правило", "New rule"); } }
        public static string EmDash { get { return "—"; } }

        // ── Rail / pages ──
        public static string NavRules { get { return T("Правила", "Rules"); } }
        public static string NavSettings { get { return T("Настройки", "Settings"); } }
        public static string NavLog { get { return T("Журнал", "Log"); } }
        public static string RulesTitle { get { return T("Правила копирования", "Backup rules"); } }
        public static string RulesSubtitle { get { return T("Выберите папку проекта и диск или папку для копии. Повторный запуск только обновляет изменённые файлы.", "Pick a project folder and a drive or folder for copies. Re-runs only update changed files."); } }
        public static string NewRule { get { return T("Новое правило", "New rule"); } }
        public static string SettingsTitle { get { return T("Настройки", "Settings"); } }
        public static string LogTitle { get { return T("Журнал", "Log"); } }
        public static string Refresh { get { return T("Обновить", "Refresh"); } }
        public static string LogEmpty { get { return T("Журнал пока пуст.", "Log is empty."); } }

        // ── Settings ──
        public static string SettingsBasics { get { return T("Основные", "General"); } }
        public static string OptAutostart { get { return T("Запускать вместе с Windows (нужно для «после включения» и расписания)", "Start with Windows (needed for “after startup” and schedule)"); } }
        public static string OptTray { get { return T("При закрытии окна сворачивать в трей", "Minimize to tray when the window is closed"); } }
        public static string OptNotify { get { return T("Показывать уведомление после копирования", "Show a notification when backup finishes"); } }
        public static string SecurityTitle { get { return T("Брандмауэр и антивирус", "Firewall and antivirus"); } }
        public static string ExcludeBtn { get { return T("Добавить приложение в исключения брандмауэра", "Add app to firewall exclusions"); } }
        public static string ExcludeHint
        {
            get
            {
                return T(
                    "Кнопка выше добавит программу в брандмауэр Windows (нужны права администратора).\r\nЕсли стоит антивирус (Avast и др.) — добавьте в него исключение вручную. Путь папки программы:",
                    "The button above adds the app to Windows Firewall (admin rights required).\r\nIf you use antivirus (Avast, etc.), add an exclusion there manually. App folder path:");
            }
        }
        public static string ExcludePathTip { get { return T("Нажмите, чтобы скопировать", "Click to copy"); } }
        public static string ExcludePathCopied { get { return T("Путь скопирован", "Path copied"); } }
        public static string ExcludeAskTitle { get { return T("Исключения Windows", "Windows exclusions"); } }
        public static string ExcludeAskBody
        {
            get
            {
                return T(
                    "Добавить TIA Backup в исключения брандмауэра Windows?\r\nПоявится запрос прав администратора.\r\n\r\nЕсли у вас установлен антивирус (Avast и др.), добавьте в него исключение вручную — путь папки программы:",
                    "Add TIA Backup to Windows Firewall exclusions?\r\nWindows will ask for administrator permission.\r\n\r\nIf you have antivirus (Avast, etc.), add an exclusion there manually — app folder path:");
            }
        }
        public static string ExcludeAskYes { get { return T("Добавить в брандмауэр", "Add to firewall"); } }
        public static string ExcludeAskNo { get { return T("Позже", "Later"); } }
        public static string ExcludeOk { get { return T("Приложение добавлено в исключения брандмауэра", "App added to firewall exclusions"); } }
        public static string ExcludeCancel { get { return T("Отменено — права администратора не выданы", "Cancelled — administrator rights were not granted"); } }
        public static string ExcludeFail { get { return T("Не удалось добавить исключения", "Could not add exclusions"); } }
        public static string Language { get { return T("Язык", "Language"); } }
        public static string LangRu { get { return "Русский"; } }
        public static string LangEn { get { return "English"; } }
        public static string About { get { return T("О программе", "About"); } }
        public static string VersionLabel { get { return T("TIA Backup, версия ", "TIA Backup, version "); } }
        public static string ContactEmailCap { get { return T("Почта:", "Email:"); } }
        public static string ContactEmailValue { get { return "tiacorp00@gmail.com"; } }
        public static string ContactSiteCap { get { return T("Сайт:", "Website:"); } }
        public static string ContactSiteValue { get { return "tiacorp.ru/apps/tia-backup"; } }
        public const string SiteUrl = "https://tiacorp.ru/apps/tia-backup";
        public static string PrivacyButton { get { return T("Политика конфиденциальности", "Privacy policy"); } }
        public static string InfoButton { get { return T("Инфо", "Info"); } }
        public static string GuideTitle { get { return T("Как работает TIA Backup", "How TIA Backup works"); } }
        public static string GuideSubtitle { get { return T("Короткое руководство", "A short guide"); } }
        public static string GuideBody
        {
            get
            {
                return IsEn ? GuideBodyEn : GuideBodyRu;
            }
        }

        // "# " = section heading. "**Label.** text" = bold feature name + normal text.
        const string GuideBodyRu =
            "# Что это за программа\r\n" +
            "Это простая программа для запасных копий.\r\n" +
            "Вы выбираете папку с важными файлами и место, куда их класть. " +
            "Программа копирует их туда. Если с компьютером что-то случится, копия останется.\r\n\r\n" +

            "# С чего начать\r\n" +
            "Зайдите в «Правила» и нажмите «Новое правило».\r\n" +
            "Придумайте название. Можно просто написать, что это за папка.\r\n" +
            "В «Откуда» укажите папку, которую хотите копировать.\r\n" +
            "В «Куда» укажите диск или папку, где будет лежать копия. Например флешка или другой диск.\r\n" +
            "Потом выберите, когда копировать, и нажмите «Сохранить».\r\n\r\n" +

            "# Куда складывается копия\r\n" +
            "В папке «Куда» появится ещё одна папка. Её имя совпадает с названием вашей исходной папки.\r\n" +
            "Например, если копируете папку МойПроект на диск D в Backups, получится так: D:\\Backups\\МойПроект.\r\n" +
            "Эта же папка используется снова и снова. Новые полные копии каждый раз не создаются.\r\n\r\n" +

            "# Что происходит при повторном копировании\r\n" +
            "Программа не гоняет одни и те же файлы по кругу.\r\n" +
            "Сначала смотрит, что уже есть в копии. Потом копирует только то, что новое или изменилось.\r\n" +
            "Если вы ничего не меняли, копирование закончится очень быстро.\r\n" +
            "Если вы удалили файл в исходной папке, в копии он сам не исчезнет.\r\n\r\n" +

            "# Когда копировать\r\n" +
            "**Вручную.** Вы сами нажимаете кнопку ▶ на карточке. Или в значке у часов выбираете «Копировать всё сейчас».\r\n\r\n" +
            "**Перед выключением.** Когда вы выключаете компьютер, программа успевает сделать копию. " +
            "Для этого она должна быть запущена. Обычно она тихо сидит у часов внизу экрана.\r\n\r\n" +
            "**После включения.** Копия делается, когда вы включили компьютер и вошли в систему. " +
            "Чтобы это работало, в настройках включите «Запускать вместе с Windows».\r\n\r\n" +
            "**По расписанию.** Вы сами выбираете дни и время. Например каждый будний день в 21:00. " +
            "Тут тоже лучше включить запуск вместе с Windows.\r\n\r\n" +

            "# Про правила\r\n" +
            "Правил может быть много. На каждое своя папка и своё время.\r\n" +
            "Слева на карточке есть переключатель. Им можно временно выключить правило, не удаляя его.\r\n" +
            "Справа три кнопки. Запустить копирование сейчас, изменить правило или удалить его.\r\n" +
            "Внизу справа зелёным написано, когда копирование делалось в последний раз.\r\n\r\n" +

            "# Про настройки\r\n" +
            "**Запускать вместе с Windows.** Программа сама стартует после включения компьютера. " +
            "Это нужно, если хотите копирование по расписанию или после включения.\r\n\r\n" +
            "**Сворачивать в трей.** Если закрыть окно крестиком, программа не выключится. " +
            "Она останется маленьким значком возле часов.\r\n\r\n" +
            "**Уведомление.** После копирования всплывёт короткое сообщение, что всё готово.\r\n\r\n" +
            "**Язык.** Можно выбрать русский или английский.\r\n\r\n" +

            "# Значок у часов\r\n" +
            "По правому клику можно открыть программу, сразу скопировать все включённые правила или полностью выйти.\r\n\r\n" +

            "# Журнал\r\n" +
            "Тут видно, что программа делала. Самые свежие записи всегда сверху.";

        const string GuideBodyEn =
            "# What this app is\r\n" +
            "It is a simple backup helper.\r\n" +
            "You pick a folder with important files and a place to keep a copy. " +
            "The app copies them there. If something happens to the computer, the copy stays safe.\r\n\r\n" +

            "# Getting started\r\n" +
            "Open Rules and tap New rule.\r\n" +
            "Give it a name. Just say what the folder is.\r\n" +
            "In From, pick the folder you want to copy.\r\n" +
            "In To, pick a drive or folder for the copy. A USB stick or another disk is fine.\r\n" +
            "Then choose when to copy and tap Save.\r\n\r\n" +

            "# Where the copy goes\r\n" +
            "Inside the To folder the app creates one more folder. Its name matches your source folder.\r\n" +
            "For example, if you copy MyProject into D:\\Backups, you get D:\\Backups\\MyProject.\r\n" +
            "The same folder is reused every time. It does not make a brand-new full copy each run.\r\n\r\n" +

            "# What happens on the next run\r\n" +
            "The app does not copy the same files over and over for no reason.\r\n" +
            "It checks what is already in the copy. Then it copies only what is new or changed.\r\n" +
            "If nothing changed, it finishes very quickly.\r\n" +
            "If you delete a file in the source folder, it will not vanish from the copy by itself.\r\n\r\n" +

            "# When copying runs\r\n" +
            "**Manual.** You press ▶ on the rule card. Or use Back up all now from the tray icon.\r\n\r\n" +
            "**Before shutdown.** When you turn the computer off, the app tries to make a copy first. " +
            "It needs to be running. Usually it sits quietly by the clock.\r\n\r\n" +
            "**After startup.** The copy runs after you turn the computer on and sign in. " +
            "Turn on Start with Windows in Settings for this.\r\n\r\n" +
            "**On schedule.** You pick the days and time. For example weekdays at 21:00. " +
            "Start with Windows helps here too.\r\n\r\n" +

            "# About rules\r\n" +
            "You can have many rules. Each one has its own folder and its own timing.\r\n" +
            "The switch on the left can turn a rule off without deleting it.\r\n" +
            "On the right there are three buttons. Run now, edit, or delete.\r\n" +
            "At the bottom right, green text shows the last time a copy was made.\r\n\r\n" +

            "# About settings\r\n" +
            "**Start with Windows.** The app opens by itself after you sign in. " +
            "You need this for schedule and after-startup copies.\r\n\r\n" +
            "**Minimize to tray.** If you close the window with the X, the app keeps running. " +
            "It stays as a small icon by the clock.\r\n\r\n" +
            "**Notification.** After a copy finishes, a short message appears.\r\n\r\n" +
            "**Language.** Choose Russian or English.\r\n\r\n" +

            "# Tray icon\r\n" +
            "Right-click it to open the app, copy all enabled rules at once, or exit completely.\r\n\r\n" +

            "# Log\r\n" +
            "Here you can see what the app did. The newest lines are always at the top.";

        // ── Empty / cards ──
        public static string EmptyTitle { get { return T("Пока нет правил", "No rules yet"); } }
        public static string EmptyHint { get { return T("Создайте правило: папка проекта → диск или папка для копии → когда копировать.", "Create a rule: project folder → drive or folder for copies → when to run."); } }
        public static string From { get { return T("Откуда:   ", "From:     "); } }
        public static string To { get { return T("Куда:       ", "To:         "); } }
        public static string TipRun { get { return T("Копировать сейчас", "Back up now"); } }
        public static string TipStop { get { return T("Остановить копирование", "Stop backup"); } }
        public static string StatusCancelling { get { return T("Остановка…", "Stopping…"); } }
        public static string TipEdit { get { return T("Изменить правило", "Edit rule"); } }
        public static string TipDelete { get { return T("Удалить правило", "Delete rule"); } }
        public static string TipToggle { get { return T("Включить / выключить правило", "Enable / disable rule"); } }
        public static string TipOpenFolder { get { return T("Открыть папку в проводнике", "Open folder in Explorer"); } }

        // ── Triggers ──
        public static string TriggerManual { get { return T("Вручную", "Manual"); } }
        public static string TriggerShutdown { get { return T("Перед выключением", "Before shutdown"); } }
        public static string TriggerStartup { get { return T("После включения", "After startup"); } }
        public static string TriggerSchedule { get { return T("По расписанию", "On schedule"); } }
        public static string TriggerShutdownPc { get { return T("Перед выключением ПК", "Before PC shutdown"); } }
        public static string TriggerStartupPc { get { return T("После включения ПК", "After PC startup"); } }
        public static string EveryDay { get { return T("каждый день", "every day"); } }
        public static string SchedulePrefix { get { return T("По расписанию · ", "On schedule · "); } }

        public static string[] DayShort
        {
            get
            {
                return IsEn
                    ? new[] { "Su", "Mo", "Tu", "We", "Th", "Fr", "Sa" }
                    : new[] { "Вс", "Пн", "Вт", "Ср", "Чт", "Пт", "Сб" };
            }
        }

        public static string[] TriggerNames
        {
            get
            {
                return new[] { TriggerManual, TriggerShutdown, TriggerStartup, TriggerSchedule };
            }
        }

        public static string[] TriggerHints
        {
            get
            {
                return IsEn
                    ? new[]
                    {
                        "Backup runs only when you press ▶ on the card or use the tray menu.",
                        "Backup runs when Windows is shutting down. The app must be running (tray icon).",
                        "Backup runs when you sign in to Windows. Turn on “Start with Windows” in Settings.",
                        ""
                    }
                    : new[]
                    {
                        "Копия делается только по кнопке ▶ на карточке или из меню в трее.",
                        "Копия делается, когда Windows завершает работу. Программа должна быть запущена (значок в трее).",
                        "Копия делается при входе в Windows. Включите «Запускать вместе с Windows» в настройках.",
                        ""
                    };
            }
        }

        // ── Rule editor ──
        public static string EditTitle { get { return T("Правило копирования", "Backup rule"); } }
        public static string EditSubtitle { get { return T("Копия в одной папке с именем проекта: новые и изменённые файлы обновляются, без полной перезаписи.", "One folder named after the project: only new and changed files are updated — no full re-copy."); } }
        public static string CapName { get { return T("Название", "Name"); } }
        public static string CapSource { get { return T("Откуда (папка проекта)", "From (project folder)"); } }
        public static string CapDest { get { return T("Куда (диск или папка для копий)", "To (drive or folder for copies)"); } }
        public static string CapWhen { get { return T("Когда копировать", "When to back up"); } }
        public static string CapTime { get { return T("Время", "Time"); } }
        public static string CapDays { get { return T("Дни недели", "Days of week"); } }
        public static string NamePlaceholder { get { return T("Например: МойПроект", "Example: MyProject"); } }
        public static string PickFolder { get { return T("Выберите папку", "Choose a folder"); } }
        public static string WarnSource { get { return T("Укажите папку-источник.", "Specify the source folder."); } }
        public static string WarnDest { get { return T("Укажите папку назначения.", "Specify the destination folder."); } }
        public static string WarnNested { get { return T("Папка назначения не должна совпадать с источником и не должна быть внутри него.", "Destination must not be the same as the source or inside it."); } }
        public static string WarnBadPath { get { return T("Некорректный путь: ", "Invalid path: "); } }
        public static string WarnTime { get { return T("Время укажите как ЧЧ:ММ, например 21:00.", "Enter time as HH:mm, for example 21:00."); } }
        public static string WarnDays { get { return T("Выберите хотя бы один день недели.", "Select at least one day of the week."); } }

        // ── Tray / status ──
        public static string TrayOpen { get { return T("Открыть", "Open"); } }
        public static string TrayRunAll { get { return T("Копировать всё сейчас", "Back up all now"); } }
        public static string StatusAdded { get { return T("Правило добавлено", "Rule added"); } }
        public static string StatusSaved { get { return T("Правило сохранено", "Rule saved"); } }
        public static string StatusDeleted { get { return T("Правило удалено", "Rule deleted"); } }
        public static string StatusNoEnabled { get { return T("Нет включённых правил", "No enabled rules"); } }
        public static string StatusDisabled { get { return T("Правило выключено", "Rule is disabled"); } }
        public static string StatusBusy { get { return T("Копирование уже идёт…", "Backup already in progress…"); } }
        public static string StatusWorking { get { return T("Копирование…", "Backing up…"); } }
        public static string ProgressScanning { get { return T("Просмотр файлов…", "Scanning files…"); } }
        public static string ProgressComparing { get { return T("Сверка…", "Comparing…"); } }
        public static string FormatSize(long bytes)
        {
            if (bytes < 0) bytes = 0;
            if (bytes < 1024) return bytes + " " + T("Б", "B");
            double kb = bytes / 1024.0;
            if (kb < 1024) return kb.ToString("0.#") + " " + T("КБ", "KB");
            double mb = kb / 1024.0;
            if (mb < 1024) return mb.ToString("0.#") + " " + T("МБ", "MB");
            double gb = mb / 1024.0;
            return gb.ToString("0.##") + " " + T("ГБ", "GB");
        }
        public static string FormatSpeed(double bytesPerSec)
        {
            if (bytesPerSec <= 0) return T("—", "—");
            return FormatSize((long)bytesPerSec) + T("/с", "/s");
        }
        public static string FormatEtaSeconds(double sec)
        {
            if (double.IsNaN(sec) || double.IsInfinity(sec) || sec < 0) return T("осталось —", "left —");
            if (sec < 60) return T("осталось ~", "left ~") + ((int)sec) + T(" с", " s");
            if (sec < 3600) return T("осталось ~", "left ~") + ((int)(sec / 60)) + T(" мин", " min");
            int hours = (int)(sec / 3600);
            if (hours > 999) return T("осталось >999 ч", "left >999 h");
            return T("осталось ~", "left ~") + hours + T(" ч", " h");
        }
        public static string FormatEta(long bytesLeft, double bytesPerSec)
        {
            if (bytesPerSec < 1 || bytesLeft <= 0) return T("осталось —", "left —");
            return FormatEtaSeconds(bytesLeft / bytesPerSec);
        }
        /// <summary>Compact progress text for a rule card (no rule name).</summary>
        public static string CardProgressLine(BackupProgress p)
        {
            if (p == null) return StatusWorking;
            if (p.Phase == 0)
            {
                string label = p.BytesTotal > 0 ? ProgressComparing : ProgressScanning;
                return label + " " + p.FilesDone + T(" из ", " of ") + p.FilesTotal;
            }
            if (p.FilesTotal <= 0) return StatusWorking;
            long left = p.BytesTotal - p.BytesDone;
            if (left < 0) left = 0;
            int filesLeft = p.FilesTotal - p.FilesDone;
            if (filesLeft < 0) filesLeft = 0;

            double secBytes = double.NaN;
            double secFiles = double.NaN;
            if (p.BytesPerSec >= 1 && left > 0) secBytes = left / p.BytesPerSec;
            if (p.FilesPerSec >= 0.05 && filesLeft > 0) secFiles = filesLeft / p.FilesPerSec;

            double sec;
            if (!double.IsNaN(secBytes) && !double.IsNaN(secFiles))
            {
                // If byte ETA is absurd vs file pace (counter moved, KB stuck), trust files.
                if (secBytes > secFiles * 8 || secBytes > 3600 * 12)
                    sec = secFiles;
                else
                    sec = secBytes;
            }
            else if (!double.IsNaN(secBytes)) sec = secBytes;
            else sec = secFiles;

            return p.FilesDone + T(" из ", " of ") + p.FilesTotal
                + " · " + FormatSize(p.BytesDone) + T(" / ", " / ") + FormatSize(p.BytesTotal)
                + " · " + FormatSpeed(p.BytesPerSec)
                + " · " + FormatEtaSeconds(sec);
        }
        public static string StatusCopied(int ok, int total)
        {
            return T("Скопировано: " + ok + " из " + total, "Copied: " + ok + " of " + total);
        }
        public static string BalloonCopied(int ok, int total, string reason)
        {
            return T("Скопировано правил: " + ok + " из " + total + " (" + reason + ")",
                "Rules copied: " + ok + " of " + total + " (" + reason + ")");
        }
        public static string DeleteConfirm(string name)
        {
            return T("Удалить правило «" + name + "»?", "Delete rule “" + name + "”?");
        }
        public static string ReasonManual { get { return T("вручную", "manual"); } }
        public static string ReasonAllEnabled { get { return T("все включённые", "all enabled"); } }
        public static string ReasonSchedule { get { return T("по расписанию", "on schedule"); } }
        public static string ReasonStartup { get { return T("после включения", "after startup"); } }
        public static string ReasonShutdown { get { return T("перед выключением", "before shutdown"); } }

        // ── Backup engine ──
        public static string ErrEmptyRule { get { return T("Правило пустое", "Empty rule"); } }
        public static string ErrSourceMissing { get { return T("Папка-источник не найдена: ", "Source folder not found: "); } }
        public static string ErrDestMissing { get { return T("Не указана папка назначения", "Destination folder is not set"); } }
        public static string ErrBadPath { get { return T("Некорректный путь: ", "Invalid path: "); } }
        public static string ErrSamePath { get { return T("Папка назначения совпадает с источником", "Destination is the same as the source"); } }
        public static string ErrNested { get { return T("Папка назначения находится внутри источника", "Destination is inside the source"); } }
        public static string OkFiles(int n) { return T("Скопировано файлов: " + n, "Files copied: " + n); }
        public static string OkStatus(int n) { return "OK · " + n + T(" файлов", " files"); }
        public static string OkSyncStatus(int copied, int skipped)
        {
            return OkSyncStatus(copied, skipped, 0);
        }
        public static string OkSyncStatus(int copied, int skipped, int skippedLong)
        {
            string core;
            if (copied <= 0)
                core = T("OK · всё актуально · " + skipped + " файлов", "OK · up to date · " + skipped + " files");
            else
                core = T("OK · обновлено " + copied + " · без изменений " + skipped,
                    "OK · updated " + copied + " · unchanged " + skipped);
            if (skippedLong > 0)
                core += T(" · пропущено длинных путей: " + skippedLong, " · skipped long paths: " + skippedLong);
            return core;
        }
        public static string LastCopyAt(DateTime local)
        {
            return T("Последнее копирование: ", "Last backup: ")
                + local.ToString("dd.MM.yyyy HH:mm");
        }
        public static string Cancelled { get { return T("Отменено", "Cancelled"); } }
        public static string ErrorPrefix { get { return T("Ошибка: ", "Error: "); } }
        public static string ErrorWord { get { return T("Ошибка", "Error"); } }
        public static string RobocopyOk { get { return T("Готово (robocopy)", "Done (robocopy)"); } }
        public static string RobocopyCode(int code) { return T("Robocopy код " + code, "Robocopy code " + code); }

        // ── Privacy ──
        public static string PrivacyTitle { get { return T("Политика конфиденциальности — TIA Backup", "Privacy Policy — TIA Backup"); } }
        public static string PrivacyAccept { get { return T("Я ознакомился(ась) и согласен(на) с политикой конфиденциальности", "I have read and agree to the privacy policy"); } }
        public static string PrivacyFallback
        {
            get
            {
                return IsEn
                    ? "Privacy Policy — TIA Backup\r\n\r\nCopyright © 2026 TIA Corporation Global Technology Systems, Toporov Igor Aleksandrovich.\r\n\r\nTIA Backup is a local app. Rules and logs stay on your computer. We do not collect or send your files to the developer’s servers. Policy file not found (legal\\privacy_policy.en.txt)."
                    : "Политика конфиденциальности — TIA Backup\r\n\r\nCopyright © 2026 TIA Corporation Global Technology Systems, Toporov Igor Aleksandrovich.\r\n\r\nTIA Backup — локальная программа. Правила и журнал хранятся только на вашем компьютере. Мы не собираем и не отправляем содержимое ваших файлов на серверы разработчика. Файл политики не найден (legal\\privacy_policy.txt).";
            }
        }
    }
}
