Отчёт по SOLID
S — Single Responsibility Principle

Каждый класс выполняет только одну задачу:

GuessGame — игровая логика;
RandomNumberGenerator — генерация числа;
ConsoleInputService — ввод данных;
ConsoleMessageService — вывод сообщений;
GameSettings — хранение настроек.
O — Open/Closed Principle

Программа открыта для расширения:

Можно добавить:

генератор чисел из API;
GUI вместо консоли;
новый способ вывода сообщений;

без изменения GuessGame.

L — Liskov Substitution Principle

Любая реализация интерфейсов:

INumberGenerator
IUserInputService
IMessageService

может быть подставлена вместо базовой.

I — Interface Segregation Principle

Интерфейсы разделены:

ввод;
вывод;
генерация чисел;

классы не зависят от ненужных методов.

D — Dependency Inversion Principle

GuessGame зависит не от конкретных классов, а от абстракций:

INumberGenerator
IUserInputService
IMessageService

Зависимости передаются через конструктор.