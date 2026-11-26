using System;
using LibraryLib;

// Создаём объект библиотеки
LibraryFunctions library = new LibraryFunctions();

// Получаем название библиотеки
Console.WriteLine("Название: " + library.GetLibraryName());

// Получаем главного библиотекаря
Console.WriteLine("Главный библиотекарь: " + library.GetChiefLibrarian());

// Меняем главного библиотекаря
library.SetChiefLibrarian("Петров П.С.");
Console.WriteLine("Новый главный библиотекарь: " + library.GetChiefLibrarian());

// Генерируем код книги
string bookCode = library.GenerateBookCode("CAT", 1000);
Console.WriteLine("Код книги: " + bookCode);

// Добавляем нового сотрудника
library.AddStaff("Смирнов А.А.");

// Выводим список сотрудников
Console.WriteLine("\nСписок сотрудников:");

foreach (string employee in library.GetStaff())
{
    Console.WriteLine(employee);
}