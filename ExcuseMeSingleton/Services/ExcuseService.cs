using ExcuseMeSingleton.Models;

namespace ExcuseMeSingleton.Services
{
    public class ExcuseService: IExcuseService
    {
        private readonly List<Excuse> _excuses;
        private int _viewCount;
        private readonly Random _random;

        public ExcuseService()
        {
            _random = new Random();
            _viewCount = 0;

            _excuses = new List<Excuse>
            {
                new Excuse { Id = 1, Description = "Мій комп'ютер зламався", Category = CategoryEnum.Технічна },
                new Excuse { Id = 2, Description = "Я загубив ключі від дому", Category = CategoryEnum.Творча },
                new Excuse { Id = 3, Description = "Мій будильник не спрацював", Category = CategoryEnum.Філософська },
                new Excuse { Id = 4, Description = "Я застряг у пробці", Category = CategoryEnum.Технічна },
                new Excuse { Id = 5, Description = "Мій пес з'їв мої домашні завдання", Category = CategoryEnum.Творча },
                new Excuse { Id = 6, Description = "Інтернет зник саме тоді", Category = CategoryEnum.Технічна },
                new Excuse { Id = 7, Description = "Я чекав на натхнення від космосу", Category = CategoryEnum.Творча },
                new Excuse { Id = 8, Description = "Час — це лише ілюзія", Category = CategoryEnum.Філософська },
                new Excuse { Id = 9, Description = "Мій телефон розрядився", Category = CategoryEnum.Технічна },
                new Excuse { Id = 10, Description = "Я малював картину і забув про все", Category = CategoryEnum.Творча },
                new Excuse { Id = 11, Description = "А може, все це сон?", Category = CategoryEnum.Філософська },
                new Excuse { Id = 12, Description = "Принтер зажував папір", Category = CategoryEnum.Технічна },
                new Excuse { Id = 13, Description = "Я писав вірш і загубився у римах", Category = CategoryEnum.Творча },
                new Excuse { Id = 14, Description = "Сенс життя відволік мене", Category = CategoryEnum.Філософська },
                new Excuse { Id = 15, Description = "Оновлення Windows тривало вічність", Category = CategoryEnum.Технічна },
                new Excuse { Id = 16, Description = "Я грав на гітарі і забув час", Category = CategoryEnum.Творча },
                new Excuse { Id = 17, Description = "Світ — це театр, і я загрався", Category = CategoryEnum.Філософська },
                new Excuse { Id = 18, Description = "Мишка перестала працювати", Category = CategoryEnum.Технічна },
                new Excuse { Id = 19, Description = "Я писав сценарій для фільму", Category = CategoryEnum.Творча },
                new Excuse { Id = 20, Description = "Ми всі лише піщинки у Всесвіті", Category = CategoryEnum.Філософська },
                new Excuse { Id = 21, Description = "Wi-Fi був недоступний", Category = CategoryEnum.Технічна },
                new Excuse { Id = 22, Description = "Я складав музику і загубився у звуках", Category = CategoryEnum.Творча },
                new Excuse { Id = 23, Description = "Чи має значення запізнення у вічності?", Category = CategoryEnum.Філософська },
                new Excuse { Id = 24, Description = "Клавіатура перестала друкувати", Category = CategoryEnum.Технічна },
                new Excuse { Id = 25, Description = "Я писав роман і забув про час", Category = CategoryEnum.Творча },
                new Excuse { Id = 26, Description = "Ми всі лише персонажі у чужій історії", Category = CategoryEnum.Філософська },
                new Excuse { Id = 27, Description = "Система дала синій екран смерті", Category = CategoryEnum.Технічна },
                new Excuse { Id = 28, Description = "Я займався малюванням коміксу", Category = CategoryEnum.Творча },
                new Excuse { Id = 29, Description = "А може, запізнення — це свобода?", Category = CategoryEnum.Філософська },
                new Excuse { Id = 30, Description = "Мій акаунт заблокували", Category = CategoryEnum.Технічна },
                new Excuse { Id = 31, Description = "Стояв в черзі за пивом та чіпсами", Category = CategoryEnum.Творча },
                new Excuse { Id = 32, Description = "Я плакав через ціни на бензин", Category = CategoryEnum.Філософська }
            };
        }

        public Excuse GetRandomExcuse()
        {
            _viewCount++;
            int index = _random.Next(_excuses.Count);
            return _excuses[index];
        }

        public int GetViewCount()
        {
            return _viewCount;
        }
    }
}
