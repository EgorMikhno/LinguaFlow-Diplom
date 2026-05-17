#nullable disable
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Speech.Synthesis; // Для аудіо

namespace диплом
{
    public partial class Form1 : Form
    {
        // ===== UI ELEMENTS =====
        private Panel sidebar;
        private Panel mainContent;
        private Button btnTranslator, btnLearning, btnDictionary, btnHistory, btnStats, btnLevels;

        // Translator Controls
        private TextBox txtInput, txtOutput;
        private Button btnTranslate, btnSwap, btnAddToDict;
        private ComboBox cmbLangDirection;
        private Label lblStatus, lblTitle;

        // Learning Controls
        private Panel cardPanel;
        private Label lblWord, lblTranslation, lblLevel, lblCategory, lblProgress;
        private Button btnShowAnswer, btnNextCard, btnMarkKnown, btnMarkLearning;
        private ProgressBar pbLevelProgress;
        private SpeechSynthesizer speechSynthesizer; // Аудіо синтезатор

        // Level Selection
        private FlowLayoutPanel levelsPanel;

        // Dictionary & History
        private FlowLayoutPanel dictFlow, historyFlow;

        // ===== VOCABULARY SYSTEM WITH LEVELS (300+ WORDS!) =====
        private readonly Dictionary<string, (string Ukrainian, string Category, int Level)> Vocabulary = new Dictionary<string, (string, string, int)>
        {
            // LEVEL 1 - BEGINNER (A1) - 80 words
            {"Apple", ("Яблуко", "Food", 1)},
            {"Book", ("Книга", "Education", 1)},
            {"Cat", ("Кіт", "Animals", 1)},
            {"Dog", ("Собака", "Animals", 1)},
            {"House", ("Будинок", "Places", 1)},
            {"Water", ("Вода", "Food", 1)},
            {"Food", ("Їжа", "Food", 1)},
            {"Friend", ("Друг", "People", 1)},
            {"Family", ("Сім'я", "People", 1)},
            {"Time", ("Час", "Abstract", 1)},
            {"Day", ("День", "Time", 1)},
            {"Week", ("Тиждень", "Time", 1)},
            {"Month", ("Місяць", "Time", 1)},
            {"Year", ("Рік", "Time", 1)},
            {"One", ("Один", "Numbers", 1)},
            {"Two", ("Два", "Numbers", 1)},
            {"Three", ("Три", "Numbers", 1)},
            {"Four", ("Чотири", "Numbers", 1)},
            {"Five", ("П'ять", "Numbers", 1)},
            {"Red", ("Червоний", "Colors", 1)},
            {"Blue", ("Синій", "Colors", 1)},
            {"Green", ("Зелений", "Colors", 1)},
            {"Yellow", ("Жовтий", "Colors", 1)},
            {"Black", ("Чорний", "Colors", 1)},
            {"White", ("Білий", "Colors", 1)},
            {"Big", ("Великий", "Adjectives", 1)},
            {"Small", ("Маленький", "Adjectives", 1)},
            {"Good", ("Хороший", "Adjectives", 1)},
            {"Bad", ("Поганий", "Adjectives", 1)},
            {"New", ("Новий", "Adjectives", 1)},
            {"Old", ("Старий", "Adjectives", 1)},
            {"Happy", ("Щасливий", "Adjectives", 1)},
            {"Sad", ("Сумний", "Adjectives", 1)},
            {"Hot", ("Гарячий", "Adjectives", 1)},
            {"Cold", ("Холодний", "Adjectives", 1)},
            {"To Be", ("Бути", "Verbs", 1)},
            {"To Have", ("Мати", "Verbs", 1)},
            {"To Do", ("Робити", "Verbs", 1)},
            {"To Go", ("Йти", "Verbs", 1)},
            {"To See", ("Бачити", "Verbs", 1)},
            {"To Know", ("Знати", "Verbs", 1)},
            {"To Want", ("Хотіти", "Verbs", 1)},
            {"To Eat", ("Їсти", "Verbs", 1)},
            {"To Drink", ("Пити", "Verbs", 1)},
            {"To Sleep", ("Спати", "Verbs", 1)},
            {"To Read", ("Читати", "Verbs", 1)},
            {"To Write", ("Писати", "Verbs", 1)},
            {"To Speak", ("Говорити", "Verbs", 1)},
            {"To Listen", ("Слухати", "Verbs", 1)},
            {"To Love", ("Любити", "Verbs", 1)},
            {"To Like", ("Подобатися", "Verbs", 1)},
            {"To Need", ("Потребувати", "Verbs", 1)},
            {"To Buy", ("Купувати", "Verbs", 1)},
            {"Hello", ("Привіт", "Greetings", 1)},
            {"Goodbye", ("До побачення", "Greetings", 1)},
            {"Thank you", ("Дякую", "Greetings", 1)},
            {"Please", ("Будь ласка", "Greetings", 1)},
            {"Sorry", ("Вибач", "Greetings", 1)},
            {"Yes", ("Так", "Basics", 1)},
            {"No", ("Ні", "Basics", 1)},
            {"I", ("Я", "Pronouns", 1)},
            {"You", ("Ти/Ви", "Pronouns", 1)},
            {"He", ("Він", "Pronouns", 1)},
            {"She", ("Вона", "Pronouns", 1)},
            {"We", ("Ми", "Pronouns", 1)},
            {"They", ("Вони", "Pronouns", 1)},
            {"My", ("Мій", "Pronouns", 1)},
            {"Your", ("Твій", "Pronouns", 1)},
            {"His", ("Його", "Pronouns", 1)},
            {"Her", ("Її", "Pronouns", 1)},
            {"Our", ("Наш", "Pronouns", 1)},
            {"Their", ("Їхній", "Pronouns", 1)},
            {"Man", ("Чоловік", "People", 1)},
            {"Woman", ("Жінка", "People", 1)},
            {"Child", ("Дитина", "People", 1)},
            {"Boy", ("Хлопчик", "People", 1)},
            {"Girl", ("Дівчинка", "People", 1)},
            {"Mother", ("Мати", "People", 1)},
            {"Father", ("Батько", "People", 1)},
            {"Brother", ("Брат", "People", 1)},
            {"Sister", ("Сестра", "People", 1)},
            
            // LEVEL 2 - ELEMENTARY (A2) - 80 words
            {"Computer", ("Комп'ютер", "Technology", 2)},
            {"Internet", ("Інтернет", "Technology", 2)},
            {"Phone", ("Телефон", "Technology", 2)},
            {"Email", ("Електронна пошта", "Technology", 2)},
            {"Website", ("Вебсайт", "Technology", 2)},
            {"Password", ("Пароль", "Technology", 2)},
            {"File", ("Файл", "Technology", 2)},
            {"Folder", ("Папка", "Technology", 2)},
            {"Work", ("Робота", "Business", 2)},
            {"Office", ("Офіс", "Business", 2)},
            {"Meeting", ("Зустріч", "Business", 2)},
            {"Money", ("Гроші", "Business", 2)},
            {"Price", ("Ціна", "Business", 2)},
            {"Buy", ("Купувати", "Business", 2)},
            {"Sell", ("Продавати", "Business", 2)},
            {"Pay", ("Платити", "Business", 2)},
            {"Cost", ("Вартість", "Business", 2)},
            {"Car", ("Машина", "Transport", 2)},
            {"Bus", ("Автобус", "Transport", 2)},
            {"Train", ("Поїзд", "Transport", 2)},
            {"Plane", ("Літак", "Transport", 2)},
            {"Taxi", ("Таксі", "Transport", 2)},
            {"Bicycle", ("Велосипед", "Transport", 2)},
            {"Hotel", ("Готель", "Travel", 2)},
            {"Restaurant", ("Ресторан", "Travel", 2)},
            {"Cafe", ("Кафе", "Travel", 2)},
            {"Airport", ("Аеропорт", "Travel", 2)},
            {"Station", ("Станція", "Travel", 2)},
            {"City", ("Місто", "Places", 2)},
            {"Country", ("Країна", "Places", 2)},
            {"Street", ("Вулиця", "Places", 2)},
            {"Road", ("Дорога", "Places", 2)},
            {"Park", ("Парк", "Places", 2)},
            {"Shop", ("Магазин", "Places", 2)},
            {"School", ("Школа", "Education", 2)},
            {"University", ("Університет", "Education", 2)},
            {"Student", ("Студент", "Education", 2)},
            {"Teacher", ("Викладач", "Education", 2)},
            {"Lesson", ("Урок", "Education", 2)},
            {"Exam", ("Іспит", "Education", 2)},
            {"Question", ("Питання", "Education", 2)},
            {"Answer", ("Відповідь", "Education", 2)},
            {"Study", ("Вчитися", "Education", 2)},
            {"Learn", ("Навчатися", "Education", 2)},
            {"Problem", ("Проблема", "Abstract", 2)},
            {"Solution", ("Рішення", "Abstract", 2)},
            {"Idea", ("Ідея", "Abstract", 2)},
            {"Help", ("Допомога", "Abstract", 2)},
            {"Important", ("Важливий", "Adjectives", 2)},
            {"Different", ("Різний", "Adjectives", 2)},
            {"Possible", ("Можливий", "Adjectives", 2)},
            {"Necessary", ("Необхідний", "Adjectives", 2)},
            {"Beautiful", ("Гарний", "Adjectives", 2)},
            {"Interesting", ("Цікавий", "Adjectives", 2)},
            {"Difficult", ("Складний", "Adjectives", 2)},
            {"Easy", ("Легкий", "Adjectives", 2)},
            {"To Work", ("Працювати", "Verbs", 2)},
            {"To Study", ("Вчитися", "Verbs", 2)},
            {"To Live", ("Жити", "Verbs", 2)},
            {"To Think", ("Думати", "Verbs", 2)},
            {"To Understand", ("Розуміти", "Verbs", 2)},
            {"To Remember", ("Пам'ятати", "Verbs", 2)},
            {"To Forget", ("Забувати", "Verbs", 2)},
            {"To Try", ("Намагатися", "Verbs", 2)},
            {"To Start", ("Починати", "Verbs", 2)},
            {"To Finish", ("Закінчувати", "Verbs", 2)},
            {"To Wait", ("Чекати", "Verbs", 2)},
            {"To Call", ("Телефонувати", "Verbs", 2)},
            {"To Send", ("Надсилати", "Verbs", 2)},
            {"To Receive", ("Отримувати", "Verbs", 2)},
            {"To Open", ("Відкривати", "Verbs", 2)},
            {"To Close", ("Закривати", "Verbs", 2)},
            {"Today", ("Сьогодні", "Time", 2)},
            {"Tomorrow", ("Завтра", "Time", 2)},
            {"Yesterday", ("Вчора", "Time", 2)},
            {"Morning", ("Ранок", "Time", 2)},
            {"Evening", ("Вечір", "Time", 2)},
            {"Night", ("Ніч", "Time", 2)},
            {"Now", ("Зараз", "Time", 2)},
            {"Later", ("Пізніше", "Time", 2)},
            
            // LEVEL 3 - INTERMEDIATE (B1) - 70 words
            {"Development", ("Розробка", "Technology", 3)},
            {"Programming", ("Програмування", "Technology", 3)},
            {"Database", ("База даних", "Technology", 3)},
            {"Algorithm", ("Алгоритм", "Technology", 3)},
            {"Interface", ("Інтерфейс", "Technology", 3)},
            {"Security", ("Безпека", "Technology", 3)},
            {"Network", ("Мережа", "Technology", 3)},
            {"System", ("Система", "Technology", 3)},
            {"Application", ("Додаток", "Technology", 3)},
            {"Software", ("Програмне забезпечення", "Technology", 3)},
            {"Hardware", ("Апаратне забезпечення", "Technology", 3)},
            {"Project", ("Проєкт", "Business", 3)},
            {"Manager", ("Менеджер", "Business", 3)},
            {"Director", ("Директор", "Business", 3)},
            {"Company", ("Компанія", "Business", 3)},
            {"Client", ("Клієнт", "Business", 3)},
            {"Service", ("Послуга", "Business", 3)},
            {"Product", ("Продукт", "Business", 3)},
            {"Market", ("Ринок", "Business", 3)},
            {"Strategy", ("Стратегія", "Business", 3)},
            {"Analysis", ("Аналіз", "Business", 3)},
            {"Report", ("Звіт", "Business", 3)},
            {"Success", ("Успіх", "Abstract", 3)},
            {"Failure", ("Невдача", "Abstract", 3)},
            {"Experience", ("Досвід", "Abstract", 3)},
            {"Knowledge", ("Знання", "Abstract", 3)},
            {"Skill", ("Навичка", "Abstract", 3)},
            {"Ability", ("Здібність", "Abstract", 3)},
            {"Opportunity", ("Можливість", "Abstract", 3)},
            {"Challenge", ("Виклик", "Abstract", 3)},
            {"Efficient", ("Ефективний", "Adjectives", 3)},
            {"Effective", ("Дієвий", "Adjectives", 3)},
            {"Reliable", ("Надійний", "Adjectives", 3)},
            {"Flexible", ("Гнучкий", "Adjectives", 3)},
            {"Complex", ("Складний", "Adjectives", 3)},
            {"Simple", ("Простий", "Adjectives", 3)},
            {"Modern", ("Сучасний", "Adjectives", 3)},
            {"Traditional", ("Традиційний", "Adjectives", 3)},
            {"To Create", ("Створювати", "Verbs", 3)},
            {"To Design", ("Проєктувати", "Verbs", 3)},
            {"To Implement", ("Впроваджувати", "Verbs", 3)},
            {"To Manage", ("Керувати", "Verbs", 3)},
            {"To Control", ("Контролювати", "Verbs", 3)},
            {"To Improve", ("Покращувати", "Verbs", 3)},
            {"To Increase", ("Збільшувати", "Verbs", 3)},
            {"To Decrease", ("Зменшувати", "Verbs", 3)},
            {"To Achieve", ("Досягати", "Verbs", 3)},
            {"To Provide", ("Надавати", "Verbs", 3)},
            {"To Support", ("Підтримувати", "Verbs", 3)},
            {"To Communicate", ("Спілкуватися", "Verbs", 3)},
            {"To Collaborate", ("Співпрацювати", "Verbs", 3)},
            {"To Organize", ("Організовувати", "Verbs", 3)},
            {"To Plan", ("Планувати", "Verbs", 3)},
            {"To Decide", ("Вирішувати", "Verbs", 3)},
            {"To Choose", ("Обирати", "Verbs", 3)},
            {"To Explain", ("Пояснювати", "Verbs", 3)},
            {"To Describe", ("Описувати", "Verbs", 3)},
            {"To Discuss", ("Обговорювати", "Verbs", 3)},
            {"To Suggest", ("Пропонувати", "Verbs", 3)},
            {"To Agree", ("Погоджуватися", "Verbs", 3)},
            {"To Disagree", ("Не погоджуватися", "Verbs", 3)},
            {"However", ("Однак", "Conjunctions", 3)},
            {"Therefore", ("Отже", "Conjunctions", 3)},
            {"Although", ("Хоча", "Conjunctions", 3)},
            {"Because", ("Тому що", "Conjunctions", 3)},
            {"Unless", ("Якщо ні", "Conjunctions", 3)},
            {"While", ("Поки", "Conjunctions", 3)},
            {"Since", ("Оскільки", "Conjunctions", 3)},
            
            // LEVEL 4 - UPPER INTERMEDIATE (B2) - 50 words
            {"Innovation", ("Інновація", "Business", 4)},
            {"Technology", ("Технологія", "Technology", 4)},
            {"Infrastructure", ("Інфраструктура", "Technology", 4)},
            {"Architecture", ("Архітектура", "Technology", 4)},
            {"Framework", ("Фреймворк", "Technology", 4)},
            {"Platform", ("Платформа", "Technology", 4)},
            {"Integration", ("Інтеграція", "Technology", 4)},
            {"Automation", ("Автоматизація", "Technology", 4)},
            {"Optimization", ("Оптимізація", "Technology", 4)},
            {"Implementation", ("Імплементація", "Technology", 4)},
            {"Collaboration", ("Співпраця", "Business", 4)},
            {"Communication", ("Комунікація", "Business", 4)},
            {"Negotiation", ("Переговори", "Business", 4)},
            {"Leadership", ("Лідерство", "Business", 4)},
            {"Management", ("Менеджмент", "Business", 4)},
            {"Organization", ("Організація", "Business", 4)},
            {"Administration", ("Адміністрування", "Business", 4)},
            {"Investment", ("Інвестиція", "Business", 4)},
            {"Revenue", ("Дохід", "Business", 4)},
            {"Profit", ("Прибуток", "Business", 4)},
            {"Comprehensive", ("Всебічний", "Adjectives", 4)},
            {"Significant", ("Значний", "Adjectives", 4)},
            {"Substantial", ("Істотний", "Adjectives", 4)},
            {"Considerable", ("Вагомий", "Adjectives", 4)},
            {"Sophisticated", ("Витончений", "Adjectives", 4)},
            {"Advanced", ("Передовий", "Adjectives", 4)},
            {"To Evaluate", ("Оцінювати", "Verbs", 4)},
            {"To Assess", ("Оцінювати", "Verbs", 4)},
            {"To Analyze", ("Аналізувати", "Verbs", 4)},
            {"To Determine", ("Визначати", "Verbs", 4)},
            {"To Establish", ("Встановлювати", "Verbs", 4)},
            {"To Maintain", ("Підтримувати", "Verbs", 4)},
            {"To Facilitate", ("Сприяти", "Verbs", 4)},
            {"To Enhance", ("Покращувати", "Verbs", 4)},
            {"To Maximize", ("Максимізувати", "Verbs", 4)},
            {"To Minimize", ("Мінімізувати", "Verbs", 4)},
            {"To Utilize", ("Використовувати", "Verbs", 4)},
            {"To Demonstrate", ("Демонструвати", "Verbs", 4)},
            {"To Illustrate", ("Ілюструвати", "Verbs", 4)},
            {"To Clarify", ("Пояснювати", "Verbs", 4)},
            {"To Emphasize", ("Підкреслювати", "Verbs", 4)},
            {"To Interpret", ("Інтерпретувати", "Verbs", 4)},
            {"To Predict", ("Прогнозувати", "Verbs", 4)},
            {"To Recommend", ("Рекомендувати", "Verbs", 4)},
            {"Furthermore", ("Крім того", "Conjunctions", 4)},
            {"Nevertheless", ("Тим не менш", "Conjunctions", 4)},
            {"Consequently", ("Отже", "Conjunctions", 4)},
            {"Moreover", ("Більше того", "Conjunctions", 4)},
            {"Otherwise", ("Інакше", "Conjunctions", 4)},
            {"Meanwhile", ("Тим часом", "Conjunctions", 4)},
            
            // LEVEL 5 - ADVANCED (C1) - 40 words
            {"Artificial Intelligence", ("Штучний інтелект", "Technology", 5)},
            {"Machine Learning", ("Машинне навчання", "Technology", 5)},
            {"Neural Network", ("Нейронна мережа", "Technology", 5)},
            {"Deep Learning", ("Глибоке навчання", "Technology", 5)},
            {"Cloud Computing", ("Хмарні обчислення", "Technology", 5)},
            {"Cybersecurity", ("Кібербезпека", "Technology", 5)},
            {"Cryptography", ("Криптографія", "Technology", 5)},
            {"Blockchain", ("Блокчейн", "Technology", 5)},
            {"Entrepreneurship", ("Підприємництво", "Business", 5)},
            {"Sustainability", ("Сталість", "Business", 5)},
            {"Globalization", ("Глобалізація", "Business", 5)},
            {"Digitalization", ("Діджиталізація", "Business", 5)},
            {"Transformation", ("Трансформація", "Business", 5)},
            {"Methodology", ("Методологія", "Abstract", 5)},
            {"Philosophy", ("Філософія", "Abstract", 5)},
            {"Perspective", ("Перспектива", "Abstract", 5)},
            {"Paradigm", ("Парадигма", "Abstract", 5)},
            {"Phenomenon", ("Феномен", "Abstract", 5)},
            {"Inevitable", ("Неминучий", "Adjectives", 5)},
            {"Unprecedented", ("Безпрецедентний", "Adjectives", 5)},
            {"Revolutionary", ("Революційний", "Adjectives", 5)},
            {"Groundbreaking", ("Проривний", "Adjectives", 5)},
            {"To Conceptualize", ("Концептуалізувати", "Verbs", 5)},
            {"To Theorize", ("Теоретизувати", "Verbs", 5)},
            {"To Synthesize", ("Синтезувати", "Verbs", 5)},
            {"To Extrapolate", ("Екстраполювати", "Verbs", 5)},
            {"To Comprehend", ("Осягнути", "Verbs", 5)},
            {"To Distinguish", ("Розрізняти", "Verbs", 5)},
            {"To Differentiate", ("Диференціювати", "Verbs", 5)},
            {"To Specialize", ("Спеціалізуватися", "Verbs", 5)},
          
            {"Notwithstanding", ("Незважаючи на", "Conjunctions", 5)},
            {"Accordingly", ("Відповідно", "Conjunctions", 5)},
            {"Subsequently", ("Згодом", "Conjunctions", 5)},
            {"Simultaneously", ("Одночасно", "Conjunctions", 5)},
            {"Hypothetically", ("Гіпотетично", "Adverbs", 5)},
            {"Theoretically", ("Теоретично", "Adverbs", 5)},
            {"Practically", ("Практично", "Adverbs", 5)},
            {"Fundamentally", ("Фундаментально", "Adverbs", 5)},
            {"Significantly", ("Значно", "Adverbs", 5)}
        };

        // User Progress Tracking
        private Dictionary<int, (int Learned, int Total, int Mastery)> levelProgress;
        private HashSet<string> learnedWords;
        private HashSet<string> masteredWords;

        // Current Learning State
        private int currentLevel = 1;
        private List<string> currentLevelWords;
        private int currentWordIndex = 0;
        private bool showingTranslation = false;
        private System.Collections.Generic.List<(string English, string Ukrainian)> userDictionary;

        // ===== COLORS =====
        private readonly Color COLOR_PRIMARY = Color.FromArgb(0, 150, 220);
        private readonly Color COLOR_SUCCESS = Color.FromArgb(76, 175, 80);
        private readonly Color COLOR_ACCENT = Color.FromArgb(255, 152, 0);
        private readonly Color COLOR_SIDEBAR = Color.FromArgb(30, 30, 40);
        private readonly Color COLOR_BACKGROUND = Color.FromArgb(245, 247, 250);
        private readonly Color COLOR_TEXT = Color.FromArgb(33, 33, 33);

        public Form1()
        {
            InitializeComponent();
            speechSynthesizer = new SpeechSynthesizer(); // Ініціалізація аудіо
            speechSynthesizer.Rate = 0; // Нормальна швидкість
            speechSynthesizer.Volume = 100; // Гучність 100%

            userDictionary = new System.Collections.Generic.List<(string, string)>();
            learnedWords = new HashSet<string>();
            masteredWords = new HashSet<string>();
            levelProgress = new Dictionary<int, (int, int, int)>();
            InitializeUI();
            InitializeLevelProgress();
            HistoryManager.Load();
            StatsManager.Load();
            LoadTranslator();
        }

        private void InitializeLevelProgress()
        {
            // Initialize progress for all 5 levels
            for (int i = 1; i <= 5; i++)
            {
                int total = Vocabulary.Count(kv => kv.Value.Level == i);
                levelProgress[i] = (0, total, 0);
            }
        }

        private void InitializeUI()
        {
            // Main Form
            this.Text = "LinguaFlow Pro – Інтерактивна система вивчення мов";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.MinimumSize = new Size(1000, 700);

            // ===== SIDEBAR =====
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 280,
                BackColor = COLOR_SIDEBAR,
                Padding = new Padding(0, 40, 0, 0)
            };

            // Logo
            Label logoLabel = new Label
            {
                Text = "🦉 LinguaFlow",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 220, 120),
                AutoSize = true,
                Location = new Point(30, 20)
            };
            sidebar.Controls.Add(logoLabel);

            // Navigation Buttons
            CreateNavButtons();

            // ===== MAIN CONTENT =====
            mainContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(50)
            };

            this.Controls.Add(mainContent);
            this.Controls.Add(sidebar);
        }

        private void CreateNavButtons()
        {
            btnTranslator = CreateNavButton("📚 Перекладач", 0, 120);
            btnLevels = CreateNavButton("📊 Рівні", 1, 180);
            btnLearning = CreateNavButton("🎮 Навчання", 2, 240);
            btnDictionary = CreateNavButton("📖 Словник", 3, 300);
            btnHistory = CreateNavButton("📜 Історія", 4, 360);
            btnStats = CreateNavButton("📈 Статистика", 5, 420);
        }

        private Button CreateNavButton(string text, int tag, int top)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(280, 50),
                Location = new Point(0, top),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(30, 0, 0, 0),
                Cursor = Cursors.Hand,
                Tag = tag
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 50, 65);
            btn.Click += NavButton_Click;

            sidebar.Controls.Add(btn);
            return btn;
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            // Reset all buttons
            btnTranslator.BackColor = Color.Transparent;
            btnLevels.BackColor = Color.Transparent;
            btnLearning.BackColor = Color.Transparent;
            btnDictionary.BackColor = Color.Transparent;
            btnHistory.BackColor = Color.Transparent;
            btnStats.BackColor = Color.Transparent;

            // Highlight active
            Button clicked = (Button)sender;
            clicked.BackColor = COLOR_PRIMARY;

            // Show corresponding view
            int viewTag = (int)clicked.Tag;
            mainContent.Controls.Clear();

            switch (viewTag)
            {
                case 0: LoadTranslator(); break;
                case 1: LoadLevelsOverview(); break;
                case 2: LoadLearning(); break;
                case 3: LoadDictionary(); break;
                case 4: LoadHistory(); break;
                case 5: LoadStats(); break;
            }
        }

        // ===== VIEW 1: TRANSLATOR =====
        private void LoadTranslator()
        {
            lblTitle = new Label
            {
                Text = "🌐 Онлайн-перекладач",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = COLOR_TEXT,
                AutoSize = true,
                Location = new Point(0, 20)
            };
            mainContent.Controls.Add(lblTitle);

            // Input Panel
            Panel inputPanel = new Panel
            {
                Location = new Point(0, 100),
                Size = new Size(500, 280),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 250, 250)
            };

            Label lblInput = new Label
            {
                Text = "Введіть текст:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = COLOR_PRIMARY,
                Location = new Point(15, 10),
                AutoSize = true
            };
            inputPanel.Controls.Add(lblInput);

            txtInput = new TextBox
            {
                Location = new Point(15, 40),
                Size = new Size(470, 225),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 13),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            inputPanel.Controls.Add(txtInput);
            mainContent.Controls.Add(inputPanel);

            // Output Panel
            Panel outputPanel = new Panel
            {
                Location = new Point(550, 100),
                Size = new Size(500, 280),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(255, 253, 240)
            };

            Label lblOutput = new Label
            {
                Text = "Переклад:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = COLOR_SUCCESS,
                Location = new Point(15, 10),
                AutoSize = true
            };
            outputPanel.Controls.Add(lblOutput);

            txtOutput = new TextBox
            {
                Location = new Point(15, 40),
                Size = new Size(470, 225),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Segoe UI", 13),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            outputPanel.Controls.Add(txtOutput);
            mainContent.Controls.Add(outputPanel);

            // Language Direction
            cmbLangDirection = new ComboBox
            {
                Location = new Point(0, 410),
                Size = new Size(280, 35),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbLangDirection.Items.Add("🇬🇧 Англійська → 🇺🇦 Українська");
            cmbLangDirection.Items.Add("🇺 Українська → 🇧 Англійська");
            cmbLangDirection.SelectedIndex = 0;
            mainContent.Controls.Add(cmbLangDirection);

            // Buttons Panel
            Panel btnPanel = new Panel
            {
                Location = new Point(0, 460),
                Size = new Size(1050, 60)
            };

            btnSwap = new Button
            {
                Text = "⇄ Обміняти",
                Location = new Point(300, 10),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(230, 230, 230),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSwap.FlatAppearance.BorderSize = 0;
            btnSwap.Click += (s, e) => SwapLanguages();
            btnPanel.Controls.Add(btnSwap);

            btnTranslate = new Button
            {
                Text = "✨ Перекласти",
                Location = new Point(440, 10),
                Size = new Size(160, 40),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = COLOR_PRIMARY,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnTranslate.FlatAppearance.BorderSize = 0;
            btnTranslate.Click += BtnTranslate_Click;
            btnPanel.Controls.Add(btnTranslate);

            btnAddToDict = new Button
            {
                Text = "📥 До словника",
                Location = new Point(620, 10),
                Size = new Size(160, 40),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = COLOR_SUCCESS,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAddToDict.FlatAppearance.BorderSize = 0;
            btnAddToDict.Click += (s, e) => AddToDictionary();
            btnPanel.Controls.Add(btnAddToDict);

            mainContent.Controls.Add(btnPanel);

            // Status
            lblStatus = new Label
            {
                Text = "✅ Готовий до роботи",
                Location = new Point(0, 540),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = COLOR_SUCCESS
            };
            mainContent.Controls.Add(lblStatus);
        }

        private async void BtnTranslate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                MessageBox.Show("Будь ласка, введіть текст для перекладу", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnTranslate.Enabled = false;
            btnTranslate.Text = "⏳ Перекладаю...";
            lblStatus.Text = "⏳ Виконується переклад...";
            lblStatus.ForeColor = COLOR_ACCENT;

            try
            {
                string result;
                bool isEnToUk = cmbLangDirection.SelectedIndex == 0;

                if (isEnToUk)
                    result = await TranslatorService.TranslateAsync(txtInput.Text);
                else
                    result = await TranslatorService.TranslateToEnglishAsync(txtInput.Text);

                txtOutput.Text = result;
                lblStatus.Text = "✅ Переклад успішно виконано!";
                lblStatus.ForeColor = COLOR_SUCCESS;
                StatsManager.AddTranslation();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Помилка: " + ex.Message;
                lblStatus.ForeColor = Color.FromArgb(244, 67, 54);
            }
            finally
            {
                btnTranslate.Enabled = true;
                btnTranslate.Text = "✨ Перекласти";
            }
        }

        private void SwapLanguages()
        {
            string temp = txtInput.Text;
            txtInput.Text = txtOutput.Text;
            txtOutput.Text = temp;
            cmbLangDirection.SelectedIndex = cmbLangDirection.SelectedIndex == 0 ? 1 : 0;
        }

        private void AddToDictionary()
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text) || string.IsNullOrWhiteSpace(txtOutput.Text))
            {
                MessageBox.Show("Спочатку виконайте переклад", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isEnToUk = cmbLangDirection.SelectedIndex == 0;
            string en = isEnToUk ? txtInput.Text.Trim() : txtOutput.Text.Trim();
            string uk = isEnToUk ? txtOutput.Text.Trim() : txtInput.Text.Trim();

            if (!userDictionary.Any(w => w.English.ToLower() == en.ToLower()))
            {
                userDictionary.Add((en, uk));
                MessageBox.Show($"✅ Додано до словника:\n\n{en}\n↓\n{uk}",
                    "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Це слово вже є у словнику", "Інформація",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ===== VIEW 2: LEVELS OVERVIEW =====
        private void LoadLevelsOverview()
        {
            lblTitle = new Label
            {
                Text = "📊 Ваші рівні та прогрес",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = COLOR_TEXT,
                AutoSize = true,
                Location = new Point(0, 20)
            };
            mainContent.Controls.Add(lblTitle);

            Label lblSubtitle = new Label
            {
                Text = "Оберіть рівень для навчання",
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.Gray,
                Location = new Point(0, 65),
                AutoSize = true
            };
            mainContent.Controls.Add(lblSubtitle);

            levelsPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 120),
                Size = new Size(1050, 500),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            string[] levelNames = { "Початковий A1", "Елементарний A2", "Середній B1", "Вище середнього B2", "Просунутий C1" };
            string[] levelColors = { "#4CAF50", "#8BC34A", "#FFC107", "#FF9800", "#F44336" };
            string[] levelDescriptions = {
                "Базові слова та фрази. 80 слів",
                "Повсякденні теми. 80 слів",
                "Професійна лексика. 70 слів",
                "Складні теми. 50 слів",
                "Академічна лексика. 40 слів"
            };

            for (int i = 1; i <= 5; i++)
            {
                Panel levelCard = CreateLevelCard(i, levelNames[i-1], levelColors[i-1], levelDescriptions[i-1]);
                levelsPanel.Controls.Add(levelCard);
            }

            mainContent.Controls.Add(levelsPanel);
        }

        private Panel CreateLevelCard(int level, string name, string colorHex, string description)
        {
            Color color = ColorTranslator.FromHtml(colorHex);
            var progress = levelProgress[level];
            int percent = progress.Total > 0 ? (progress.Learned * 100 / progress.Total) : 0;

            Panel card = new Panel
            {
                Size = new Size(1000, 90),
                Margin = new Padding(0, 0, 0, 15),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            // Level badge
            Panel badge = new Panel
            {
                Location = new Point(15, 15),
                Size = new Size(60, 60),
                BackColor = color
            };
            Label lblLevel = new Label
            {
                Text = $"L{level}",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 15),
                AutoSize = false,
                Size = new Size(30, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            badge.Controls.Add(lblLevel);
            card.Controls.Add(badge);

            // Info
            Label lblName = new Label
            {
                Text = $"Рівень {level}: {name}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = COLOR_TEXT,
                Location = new Point(90, 15),
                AutoSize = true
            };
            card.Controls.Add(lblName);

            Label lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(90, 42),
                AutoSize = true
            };
            card.Controls.Add(lblDesc);

            // Progress
            Label lblProgress = new Label
            {
                Text = $"{progress.Learned}/{progress.Total} слів ({percent}%)",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(750, 20),
                AutoSize = true
            };
            card.Controls.Add(lblProgress);

            // Progress bar
            ProgressBar pb = new ProgressBar
            {
                Location = new Point(750, 50),
                Size = new Size(150, 20),
                Value = percent,
                Maximum = 100
            };
            card.Controls.Add(pb);

            // Button
            Button btnStart = new Button
            {
                Text = percent == 100 ? "✅ Повторити" : (progress.Learned > 0 ? "▶️ Продовжити" : "🚀 Почати"),
                Location = new Point(920, 25),
                Size = new Size(70, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Click += (s, e) => StartLevelLearning(level);
            card.Controls.Add(btnStart);

            return card;
        }

        private void StartLevelLearning(int level)
        {
            currentLevel = level;
            currentLevelWords = Vocabulary.Where(kv => kv.Value.Level == level)
                                         .Select(kv => kv.Key)
                                         .ToList();
            currentWordIndex = 0;
            LoadLearning();
        }

        // ===== VIEW 3: LEARNING WITH FLASHCARDS (FIXED!) =====
        private void LoadLearning()
        {
            if (currentLevelWords == null || currentLevelWords.Count == 0)
            {
                StartLevelLearning(1);
                return;
            }

            lblTitle = new Label
            {
                Text = $"🎮 Навчання – Рівень {currentLevel}",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = COLOR_TEXT,
                Location = new Point(0, 20),
                AutoSize = true
            };
            mainContent.Controls.Add(lblTitle);

            // Progress
            var progress = levelProgress[currentLevel];
            lblProgress = new Label
            {
                Text = $"Слово {currentWordIndex + 1} з {currentLevelWords.Count} | Вивчено: {progress.Learned}/{progress.Total}",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gray,
                Location = new Point(0, 65),
                AutoSize = true
            };
            mainContent.Controls.Add(lblProgress);

            // Level progress bar
            pbLevelProgress = new ProgressBar
            {
                Location = new Point(0, 95),
                Size = new Size(1050, 10),
                Value = progress.Total > 0 ? (progress.Learned * 100 / progress.Total) : 0,
                Maximum = 100
            };
            mainContent.Controls.Add(pbLevelProgress);

            // Flashcard
            cardPanel = new Panel
            {
                Location = new Point(200, 130),
                Size = new Size(650, 350),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };

            string currentWord = currentLevelWords[currentWordIndex];
            var wordData = Vocabulary[currentWord];

            lblWord = new Label
            {
                Text = currentWord,
                Font = new Font("Segoe UI", 42, FontStyle.Bold),
                ForeColor = COLOR_PRIMARY,
                Location = new Point(0, 80),
                Size = new Size(650, 100),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false
            };
            cardPanel.Controls.Add(lblWord);

            lblTranslation = new Label
            {
                Text = wordData.Ukrainian,
                Font = new Font("Segoe UI", 32),
                ForeColor = COLOR_SUCCESS,
                Location = new Point(0, 180),
                Size = new Size(650, 80),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Visible = false
            };
            cardPanel.Controls.Add(lblTranslation);

            lblCategory = new Label
            {
                Text = $"📁 Категорія: {wordData.Category}",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                Location = new Point(20, 310),
                AutoSize = true
            };
            cardPanel.Controls.Add(lblCategory);

            lblLevel = new Label
            {
                Text = $" Рівень: {wordData.Level}",
                Font = new Font("Segoe UI", 11),
                ForeColor = COLOR_ACCENT,
                Location = new Point(450, 310),
                AutoSize = true
            };
            cardPanel.Controls.Add(lblLevel);

            mainContent.Controls.Add(cardPanel);

            // Buttons - ВАЖЛИВО: не перезавантажувати всю сторінку!
            btnShowAnswer = new Button
            {
                Text = "👁 Показати переклад",
                Location = new Point(200, 510),
                Size = new Size(220, 50),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = COLOR_ACCENT,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnShowAnswer.FlatAppearance.BorderSize = 0;
            btnShowAnswer.Click += (s, e) => ToggleTranslation();
            mainContent.Controls.Add(btnShowAnswer);

            btnMarkLearning = new Button
            {
                Text = "🔁 Ще вчу",
                Location = new Point(440, 510),
                Size = new Size(160, 50),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMarkLearning.FlatAppearance.BorderSize = 0;
            btnMarkLearning.Click += (s, e) => MarkAsLearning();
            mainContent.Controls.Add(btnMarkLearning);

            btnMarkKnown = new Button
            {
                Text = "✅ Знаю",
                Location = new Point(620, 510),
                Size = new Size(160, 50),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = COLOR_SUCCESS,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMarkKnown.FlatAppearance.BorderSize = 0;
            btnMarkKnown.Click += (s, e) => MarkAsKnown();
            mainContent.Controls.Add(btnMarkKnown);

            btnNextCard = new Button
            {
                Text = "➡️ Далі",
                Location = new Point(800, 510),
                Size = new Size(150, 50),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = COLOR_PRIMARY,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnNextCard.FlatAppearance.BorderSize = 0;
            btnNextCard.Click += (s, e) => NextCardDirect(); // ВИПРАВЛЕНО!
            mainContent.Controls.Add(btnNextCard);
        }

        private void ToggleTranslation()
        {
            showingTranslation = !showingTranslation;
            lblTranslation.Visible = showingTranslation;
            btnShowAnswer.Text = showingTranslation ? "🙈 Сховати переклад" : "👁 Показати переклад";

            // Озвучити слово коли показуємо переклад
            if (showingTranslation)
            {
                SpeakCurrentWord();
            }
        }

        private void MarkAsKnown()
        {
            string currentWord = currentLevelWords[currentWordIndex];
            if (!learnedWords.Contains(currentWord))
            {
                learnedWords.Add(currentWord);
                var progress = levelProgress[currentLevel];
                levelProgress[currentLevel] = (progress.Learned + 1, progress.Total, progress.Mastery + 10);
            }
            NextCardDirect();
        }

        private void MarkAsLearning()
        {
            NextCardDirect();
        }

        // ВИПРАВЛЕНО: Тепер не перезавантажує всю сторінку!
        private void NextCardDirect()
        {
            currentWordIndex = (currentWordIndex + 1) % currentLevelWords.Count;
            showingTranslation = false;

            string currentWord = currentLevelWords[currentWordIndex];
            var wordData = Vocabulary[currentWord];

            // Просто оновлюємо текст, а не всю сторінку!
            lblWord.Text = currentWord;
            lblTranslation.Text = wordData.Ukrainian;
            lblCategory.Text = $"📁 Категорія: {wordData.Category}";
            lblTranslation.Visible = false;
            btnShowAnswer.Text = "👁 Показати переклад";

            // Оновити прогрес
            var progress = levelProgress[currentLevel];
            lblProgress.Text = $"Слово {currentWordIndex + 1} з {currentLevelWords.Count} | Вивчено: {progress.Learned}/{progress.Total}";
            pbLevelProgress.Value = progress.Total > 0 ? (progress.Learned * 100 / progress.Total) : 0;

            StatsManager.AddLearnedWord();
        }

        // АУДІО ФУНКЦІЯ
        private void SpeakCurrentWord()
        {
            try
            {
                string currentWord = currentLevelWords[currentWordIndex];
                speechSynthesizer.SpeakAsync(currentWord);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка аудіо: {ex.Message}", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ===== VIEW 4: DICTIONARY =====
        private void LoadDictionary()
        {
            lblTitle = new Label
            {
                Text = "📖 Мій Словник",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = COLOR_TEXT,
                AutoSize = true,
                Location = new Point(0, 20)
            };
            mainContent.Controls.Add(lblTitle);

            Button btnClear = new Button
            {
                Text = "🗑️ Очистити",
                Location = new Point(850, 25),
                Size = new Size(150, 40),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => {
                if (MessageBox.Show("Очистити весь словник?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    userDictionary.Clear();
                    LoadDictionary();
                }
            };
            mainContent.Controls.Add(btnClear);

            dictFlow = new FlowLayoutPanel
            {
                Location = new Point(0, 90),
                Size = new Size(1000, 550),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            mainContent.Controls.Add(dictFlow);

            if (!userDictionary.Any())
            {
                Label lblEmpty = new Label
                {
                    Text = "📭 Словник порожній\n\nПерекладайте слова та додавайте їх до словника",
                    Font = new Font("Segoe UI", 14),
                    ForeColor = Color.Gray,
                    AutoSize = false,
                    Size = new Size(1000, 200),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                dictFlow.Controls.Add(lblEmpty);
            }
            else
            {
                foreach (var item in userDictionary)
                {
                    Panel row = new Panel
                    {
                        Size = new Size(970, 65),
                        Margin = new Padding(0, 0, 0, 10),
                        BackColor = Color.FromArgb(245, 255, 245),
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    Label lblEn = new Label
                    {
                        Text = $"🇬🇧 {item.English}",
                        Font = new Font("Segoe UI", 14, FontStyle.Bold),
                        ForeColor = COLOR_PRIMARY,
                        Location = new Point(25, 18),
                        AutoSize = true
                    };

                    Label lblUk = new Label
                    {
                        Text = $"🇺🇦 {item.Ukrainian}",
                        Font = new Font("Segoe UI", 14),
                        ForeColor = COLOR_SUCCESS,
                        Location = new Point(350, 18),
                        AutoSize = true
                    };

                    row.Controls.Add(lblEn);
                    row.Controls.Add(lblUk);
                    dictFlow.Controls.Add(row);
                }
            }
        }

        // ===== VIEW 5: HISTORY =====
        private void LoadHistory()
        {
            lblTitle = new Label
            {
                Text = "📜 Історія перекладів",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = COLOR_TEXT,
                AutoSize = true,
                Location = new Point(0, 20)
            };
            mainContent.Controls.Add(lblTitle);

            historyFlow = new FlowLayoutPanel
            {
                Location = new Point(0, 90),
                Size = new Size(1000, 550),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            mainContent.Controls.Add(historyFlow);

            var history = HistoryManager.GetAll().OrderByDescending(h => h.DateTime).Take(30);

            if (!history.Any())
            {
                Label lblEmpty = new Label
                {
                    Text = "📭 Історія порожня\n\nЗробіть перший переклад",
                    Font = new Font("Segoe UI", 14),
                    ForeColor = Color.Gray,
                    AutoSize = false,
                    Size = new Size(1000, 200),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                historyFlow.Controls.Add(lblEmpty);
            }
            else
            {
                foreach (var item in history)
                {
                    Panel row = new Panel
                    {
                        Size = new Size(970, 65),
                        Margin = new Padding(0, 0, 0, 10),
                        BackColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    Label lblTime = new Label
                    {
                        Text = item.DateTime.ToString("HH:mm"),
                        Font = new Font("Segoe UI", 10),
                        ForeColor = Color.Gray,
                        Location = new Point(20, 10),
                        AutoSize = true
                    };

                    Label lblText = new Label
                    {
                        Text = $"{item.Original} → {item.Translated}",
                        Font = new Font("Segoe UI", 11),
                        ForeColor = COLOR_TEXT,
                        Location = new Point(100, 10),
                        AutoSize = true,
                        MaximumSize = new Size(850, 45)
                    };

                    row.Controls.Add(lblTime);
                    row.Controls.Add(lblText);
                    historyFlow.Controls.Add(row);
                }
            }
        }

        // ===== VIEW 6: STATS =====
        private void LoadStats()
        {
            lblTitle = new Label
            {
                Text = "📈 Ваша статистика та прогрес",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = COLOR_TEXT,
                AutoSize = true,
                Location = new Point(0, 20)
            };
            mainContent.Controls.Add(lblTitle);

            // Overall Stats
            int totalLearned = learnedWords.Count;
            int totalWords = Vocabulary.Count;
            int totalMastered = masteredWords.Count;

            CreateStatCard("📚 Всього перекладів",
                StatsManager.TotalTranslations.ToString(), COLOR_PRIMARY, 50, 100);

            CreateStatCard("🎯 Вивчено слів",
                $"{totalLearned}/{totalWords}", COLOR_SUCCESS, 380, 100);

            CreateStatCard("🏆 Освоєно",
                $"{totalMastered} слів", COLOR_ACCENT, 710, 100);

            // Level Progress
            Label lblLevels = new Label
            {
                Text = "📊 Прогрес по рівнях",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = COLOR_TEXT,
                Location = new Point(50, 280),
                AutoSize = true
            };
            mainContent.Controls.Add(lblLevels);

            int yPos = 330;
            string[] levelNames = { "A1", "A2", "B1", "B2", "C1" };

            for (int i = 1; i <= 5; i++)
            {
                var progress = levelProgress[i];
                int percent = progress.Total > 0 ? (progress.Learned * 100 / progress.Total) : 0;

                Panel levelRow = new Panel
                {
                    Location = new Point(50, yPos),
                    Size = new Size(900, 50)
                };

                Label lblLevelName = new Label
                {
                    Text = $"Рівень {i} ({levelNames[i-1]})",
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = COLOR_TEXT,
                    Location = new Point(0, 12),
                    AutoSize = true
                };
                levelRow.Controls.Add(lblLevelName);

                ProgressBar pb = new ProgressBar
                {
                    Location = new Point(200, 15),
                    Size = new Size(500, 20),
                    Value = percent,
                    Maximum = 100
                };
                levelRow.Controls.Add(pb);

                Label lblPercent = new Label
                {
                    Text = $"{progress.Learned}/{progress.Total} ({percent}%)",
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = GetLevelColor(i),
                    Location = new Point(720, 12),
                    AutoSize = true
                };
                levelRow.Controls.Add(lblPercent);

                mainContent.Controls.Add(levelRow);
                yPos += 60;
            }
        }

        private Color GetLevelColor(int level)
        {
            return level switch
            {
                1 => Color.FromArgb(76, 175, 80),
                2 => Color.FromArgb(139, 195, 74),
                3 => Color.FromArgb(255, 193, 7),
                4 => Color.FromArgb(255, 152, 0),
                5 => Color.FromArgb(244, 67, 54),
                _ => COLOR_PRIMARY
            };
        }

        private void CreateStatCard(string title, string value, Color color, int x, int y)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(280, 160),
                BackColor = color,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 40, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 60),
                AutoSize = true
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            mainContent.Controls.Add(card);
        }
    }
}