# LogHub

Система сбора, разбора и доставки логов — сквозной проект по разделу «Паттерны программирования»
дисциплины «Технологии и методы программирования» (РТУ МИРЭА, кафедра КБ-2).

[![build](https://github.com/TwoMoons228/LogHub/actions/workflows/build.yml/badge.svg?branch=develop)](https://github.com/TwoMoons228/LogHub/actions/workflows/build.yml)

## Лабораторные работы

| Работа | Ветка | Отчёт |
|---|---|---|
| ЛР 1. Git, среда и SOLID | `feature/лр-1` | [docs/ЛР1.md](docs/ЛР1.md) |
| ЛР 2. IoC, DI-контейнер и Синглтон | `feature/лр-2` | [docs/ЛР2.md](docs/ЛР2.md) |
| ЛР 3. Импорт логов и обход графа | `feature/лр-3` | [docs/ЛР3.md](docs/ЛР3.md) |

## Вариант 1

Формат источника: plain text, `[дата] УРОВЕНЬ сообщение`.
Приёмники: консоль, файл. Особое требование варианта — ротация файлов по размеру.

## Сборка и тесты

```bash
dotnet build LogHub.sln --no-incremental -warnaserror
dotnet test LogHub.sln
```

Запуск на тестовых данных:

```bash
dotnet run --project LogHub -- config.txt
```

## Структура

```
LogHub/            приложение (net10.0)
LogHubTests/       модульные тесты (NUnit, net10.0)
data/              тестовые логи варианта 1
docs/              отчёт и диаграммы PlantUML
```
