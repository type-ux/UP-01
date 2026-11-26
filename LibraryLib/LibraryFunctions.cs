using System;
using System.Collections.Generic;
namespace LibraryLib
{
    public class LibraryFunctions
    {
        // Генератор случайных чисел
        private Random random = new Random();
        // Название библиотеки
        private string libraryName = "Городская библиотека г. Чита";

        // Главный библиотекарь
        private string chiefLibrarian = "Иванова Мария Петровна";

        // Список сотрудников
        private List<string> staff = new List<string>()
        {
            "Петров П.С.",
            "Сидорова А.В.",
            "Козлов И.Д.",
            "Иванова М.П."
        };
        public string GetChiefLibrarian()
        {
            return chiefLibrarian;
        }

        // Возвращает название библиотеки
        public string GetLibraryName()
        {
            return libraryName;
        }
        // Изменяет главного библиотекаря, если он есть в списке сотрудников
        public void SetChiefLibrarian(string fullname)
        {
            if (staff.Contains(fullname))
            {
                chiefLibrarian = fullname;
            }
        }
        // Генерирует код книги
        public string GenerateBookCode(string category, int number)
        {
            int randomNumber = random.Next(1, number + 1);

            return category + "_" + randomNumber;
        }
        // Возвращает список сотрудников библиотеки
        public List<string> GetStaff()
        {
            return staff;
        }
        // Добавляет нового сотрудника в список
        public void AddStaff(string fullname)
        {
            staff.Add(fullname);
        }
    }
}
