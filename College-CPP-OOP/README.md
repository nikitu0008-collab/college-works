<div align="center">

# College C++ OOP

<img src="https://img.shields.io/badge/C%2B%2B-23-blue?style=flat-square&logo=c%2B%2B"/>
<img src="https://img.shields.io/badge/%D0%9E%D0%9E%D0%9F-practice-orange?style=flat-square"/>
<img src="https://img.shields.io/badge/IT%20TOP%20College-2024%E2%80%942025-green?style=flat-square"/>

Практические работы по объектно-ориентированному программированию на C++,
выполненные в IT TOP COLLEGE.

</div>

---

## Описание

| 🇷🇺 | 🇬🇧 |
|:---:|:---:|
| Практические работы по объектно-ориентированному программированию на C++, выполненные в колледже IT TOP (Сочи), 2024–2025. | Practical works on object-oriented programming in C++, completed at IT TOP College (Sochi), 2024–2025. |

Каждая задача — отдельный небольшой проект: своя тема, своя файловая структура.
Всё написано с нуля на C++23, без сторонних библиотек.

## Что здесь есть

| Раздел | Тема | Примеры |
|:---|:---|:---|
| `Chapter-2` | Структуры и базовые типы данных | `task_2_1.cpp` — `struct Person` |
| `Chapter-3` | Классы: поля, конструкторы, методы | `task_3_1.cpp` … `task_3_3.cpp` |
| `Chapter-4` | Разделение кода по файлам, заголовочные файлы | `task_4_1.cpp`, `task_4_2/` — `Bed.hpp`, `Bed.cpp`, `main.cpp` |
| `Chapter-5` | Инкапсуляция, работа с состоянием объекта | `task_5_1.cpp` — `class Plate` |
| `Chapter-6` | Обработка ошибок в классах | `task_6_1.cpp`, `task_6_2.cpp` — `class Planet`, `std::runtime_error` |
| `Chapter-7` | Статические методы, указатели на функции | `task_7_1.cpp` … `task_7_3.cpp` — `class Test` |
| `Chapter-8` | Статические поля и константы класса | `task_8_1.cpp`, `task_8_2.cpp` — `class Student` |
| `Chapter-9` | Перегрузка операторов, дружественные функции, потоки ввода-вывода | `task_9_1.cpp` … `task_9_4.cpp` — `MyArray`, `Squad` |
| `Chapter-10` | Абстракция и полиморфизм: интерфейсы, `virtual`, чисто виртуальные методы, виртуальный деструктор | `task_10_1.cpp` … `task_10_7.cpp` |
| `Chapter-11/11_1` | Собственная библиотека: класс `Tools` с шаблонными функциями, перегрузками и разделением на `include/` + `src/` | `tools.hpp`, `tools.cpp` |
| `Chapter-11/11_2` | Модель предметной области: `Dice`, `Player`, владение памятью через `std::unique_ptr` | `main.cpp` |

## Использованные возможности C++

- классы и структуры, конструкторы (в том числе делегирующие) и деструкторы
- инкапсуляция, `private`-поля, геттеры и сеттеры
- `virtual` и чисто виртуальные методы, полиморфизм, абстрактные интерфейсы
- виртуальные деструкторы, `override`
- перегрузка операторов, `explicit operator int`, дружественные функции
- `std::unique_ptr` вместо сырых указателей, RAII, `std::move`
- `constexpr`, `[[nodiscard]]`, `explicit`, `static` поля и методы
- шаблоны и обобщённые алгоритмы
- исключения: `std::runtime_error`, `try`/`catch`
- работа с потоками ввода-вывода: `operator>>`, `operator<<`
- `std::print` / `std::println` из стандарта C++23
- `std::vector`, `std::string`, `std::memory`, `std::algorithm`

## Сборка

Нужен компилятор с поддержкой C++23 — GCC 14+ или Clang 17+ (MSVC 19.34+).

```bash
g++ -std=c++23 task_10_7.cpp -o task_10_7
./task_10_7
```

Задачи из `Chapter-11/11_1` разложены по папкам `include/` и `src/`:

```bash
g++ -std=c++23 -IChapter-11/11_1/include Chapter-11/11_1/src/main.cpp \
    Chapter-11/11_1/src/tools.cpp -o app
./app
```

> Часть заданий использует `std::print` / `std::println` — это C++23, а не C++20.
> На GCC 13 и старше нужен флаг `-std=c++23`; если компилятор не поддерживает
> `std::print`, замените его на `std::cout`.

## Структура

```text
College-CPP-OOP/
├── Chapter-2/           # структуры
├── Chapter-3/           # классы
├── Chapter-4/           # заголовочные файлы, main.cpp
├── Chapter-5/           # инкапсуляция
├── Chapter-6/           # обработка ошибок
├── Chapter-7/           # static-методы
├── Chapter-8/           # static-поля
├── Chapter-9/           # перегрузка операторов
├── Chapter-10/          # полиморфизм и абстракция
├── Chapter-11/
│   ├── 11_1/            # include/ + src/, своя библиотека
│   └── 11_2/            # модель с владением памятью
├── .gitignore
├── LICENSE
└── README.md
```

## Лицензия

MIT — см. [LICENSE](LICENSE). Код написан самостоятельно в рамках учебной программы.
