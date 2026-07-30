# Тестовое задание — расчёт зарплат (XSLT + C#/WinForms)

Решение тестового задания из `Тестовое_реформатор.docx`.

## Структура проекта

```
TestTask/
├── xslt/
│   └── PayToEmployees.xslt      # Задание I
├── data/
│   ├── Data1.xml                # плоский список <item>
│   ├── Data2.xml                # <item>, сгруппированные по месяцам
│   └── Employees.sample.xml     # пример ожидаемого результата (из условия)
├── src/
│   ├── PayrollCore/             # библиотека с бизнес-логикой (Задание II.1-3, 5*)
│   │   ├── AmountParser.cs
│   │   ├── XsltRunner.cs
│   │   ├── EmployeeAggregator.cs
│   │   ├── PaySummaryUpdater.cs
│   │   ├── ItemAppender.cs
│   │   └── Models/
│   ├── PayrollGui/              # WinForms-приложение (Задание II.4)
│   │   ├── Program.cs
│   │   └── MainForm.cs
│   └── PayrollCore.Tests/       # xUnit-тесты
└── TestTask.sln
```

## Задание I — XSLT

`xslt/PayToEmployees.xslt` строит `Employees.xml` **из Data1.xml ИЛИ Data2.xml**.

Оба входных файла содержат одинаковые элементы `<item name="" surname=""
amount="" mount="">`, но на разной глубине вложенности (в Data1.xml — прямо
внутри `<Pay>`, в Data2.xml — внутри `<january>/<february>/<march>`).
Шаблон ищет `item` через `.//item`, что делает преобразование одинаково
рабочим для обоих форматов, и группирует записи по паре (`name`, `surname`)
методом Муенчиана (Muenchian grouping, XSLT 1.0).

Преобразование проверено запуском `System.Xml.Xsl.XslCompiledTransform`:
вывод для `Data1.xml` совпадает с приложенным примером `Employees.xml`,
а `Data1.xml` и `Data2.xml` дают одинаковый набор сотрудников.

> **Особенность исходных данных:** в `Data2.xml` у записей за февраль
> атрибут указан как `mount="january"` (опечатка в самом файле). Это не
> ошибка преобразования — XSLT добросовестно переносит то значение `mount`,
> которое указано у конкретного `item`.

## Задание II — C#/WinForms

* **II.1** — `XsltRunner.TransformToDocument` запускает XSLT через
  `System.Xml.Xsl.XslCompiledTransform`.
* **II.2** — `EmployeeAggregator.AddTotals` дописывает каждому `Employee`
  атрибут `totalAmount` — сумму всех его `salary/@amount`.
* **II.3** — `PaySummaryUpdater.UpdatePayTotal` дописывает в `Pay` файла
  `Data1.xml` атрибут `totalAmount` — сумму всех `amount`.
* **II.4** — `MainForm` (WinForms): кнопка «Запустить», таблица сотрудников
  с итогами и таблица сумм по месяцам.
* **II.5\*** (необязательно) — панель «Добавить запись» в GUI добавляет
  новый `<item>` в `Data1.xml` (`ItemAppender.AddItem`) и сразу
  пересчитывает пункты 1–4.

Суммы (`amount`) в исходных файлах записаны в разных форматах —
`"1001.1"`, `"2001"`, `"3001,10"` (запятая как десятичный разделитель).
`AmountParser` корректно разбирает оба варианта.

## Сборка и запуск

Требуется .NET 10 SDK. WinForms-приложение (`PayrollGui`) запускается
только на Windows.

```bash
dotnet build TestTask.sln
dotnet test src/PayrollCore.Tests/PayrollCore.Tests.csproj
dotnet run --project src/PayrollGui/PayrollGui.csproj
```

При старте (и по кнопке «Запустить») приложение:
1. прогоняет XSLT над выбранным файлом (по умолчанию — `Data1.xml`) и
   сохраняет результат в `Employees.xml` рядом с exe;
2. дописывает `Employee/@totalAmount`;
3. дописывает `Pay/@totalAmount` прямо в `Data1.xml` и показывает суммы
   по месяцам.

## Тесты

`PayrollCore.Tests` проверяет:
- разбор сумм в разных форматах (`AmountParserTests`);
- что XSLT-преобразование даёт одинаковый набор сотрудников из `Data1.xml`
  и `Data2.xml`;
- корректность сумм `totalAmount` для сотрудника и для `Pay`.
