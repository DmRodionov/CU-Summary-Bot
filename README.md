# CU-Summary-Bot

[Русский](#русский) · [English](#english)

---

## Русский

Бот для русскоязычного раздела Википедии, который собирает статистику активности **чекъюзеров** (CheckUser) и **ревизоров** (Oversight) и публикует её на заданных вики-страницах.

### Что делает бот

При каждом запуске бот последовательно собирает и публикует следующие данные:
- суммарное количество записей в журнале проверок для каждого чекъюзера по годам с 2006 года. Результат публикуется на `wiki.targetPage`
- суммарное количество записей в журнале проверок для каждого чекъюзера за последние 6 месяцев. Результат публикуется на `wiki.targetPageMonthly`
- суммарное количество записей в журнале проверок для каждого чекъюзера с 2006 года. Результат публикуется на `wiki.targetPageTotal`
- суммарное количество записей в журнале скрытий для каждого ревизора по годам с 2008 года. Результат публикуется на `wiki.targetPageOS`
- суммарное количество записей в журнале скрытий для каждого ревизора за последние 6 месяцев. Результат публикуется на `wiki.targetPageOSMonthly`
- суммарное количество записей в журнале скрытий для каждого ревизора с 2008 года. Результат публикуется на `wiki.targetPageOSTotal`

Списки чекъюзеров и ревизоров для годовых и общих таблиц заданы в `Program.cs` (поля `culist` и `oslist`). Порядок в списке определяет порядок строк в таблице. При избрании нового чекъюзера или ревизора его имя нужно добавить туда вручную.

### Требования

- Windows с .NET Framework 4.8
- Visual Studio 2022 или .NET SDK / MSBuild для сборки
- Учётная запись в Русской Википедии с правами просмотра журнала проверок (`checkuser-log`) и журнала скрытий (`suppressionlog`), а также правом редактирования
- Рекомендуется [пароль бота](https://ru.wikipedia.org/wiki/Special:BotPasswords) только с необходимыми правами вместо основного пароля

### Настройка

1. Скопируйте `application.properties.example` в `application.properties`.
2. Укажите в нём необходимые данные:

```properties
wiki.url=https://ru.wikipedia.org
wiki.username=ИмяУчастника@ИмяБота
wiki.password=пароль-бота
wiki.targetPage=ВП:Проверка участников/Активность/Статистика
wiki.targetPageMonthly=u:BotDR/CU stats
wiki.targetPageOS=ВП:Ревизоры/Статистика
wiki.targetPageOSMonthly=u:BotDR/OS stats
wiki.targetPageTotal=u:BotDR/CU total
wiki.targetPageOSTotal=u:BotDR/OS total
```

Все параметры обязательны: если какой-то отсутствует, бот завершится с ошибкой `Missing Configuration: <ключ>`.

Файл `application.properties` содержит пароль, внесён в `.gitignore` и не должен попадать в репозиторий. При сборке он копируется в выходной каталог.

### Сборка и запуск

```powershell
dotnet build -c Release
cd bin\Release\net48
.\CU-Summary-Bot.exe
```

Бот читает `application.properties` из текущего рабочего каталога.

Полный проход по журналам (`CUtotal`, `OStotal`, годовые таблицы) может занять несколько минут.

### Релизы

Workflow `.github/workflows/release.yml` запускается вручную (Actions → *Build Release* → выбрать `patch` / `minor` / `major`). Он собирает проект, создаёт тег `vX.Y.Z` и публикует GitHub Release с ZIP-архивом.

### Лицензия

Библиотека DotNetWikiBot © Iaroslav Vassiliev распространяется на условиях GNU GPL 2.0.

---

## English

A bot for the Russian-language Wikipedia that collects activity statistics of **CheckUsers** and **Oversighters** and publishes them on the configured wiki pages.

### What the bot does

On every run the bot collects and publishes the following data, in this order:
- total number of CheckUser log entries for each CheckUser per year since 2006. The result is published on `wiki.targetPage`
- total number of CheckUser log entries for each CheckUser over the last 6 months. The result is published on `wiki.targetPageMonthly`
- total number of CheckUser log entries for each CheckUser since 2006. The result is published on `wiki.targetPageTotal`
- total number of suppression log entries for each Oversighter per year since 2008. The result is published on `wiki.targetPageOS`
- total number of suppression log entries for each Oversighter over the last 6 months. The result is published on `wiki.targetPageOSMonthly`
- total number of suppression log entries for each Oversighter since 2008. The result is published on `wiki.targetPageOSTotal`

The lists of CheckUsers and Oversighters for the yearly and total tables are defined in `Program.cs` (fields `culist` and `oslist`). The order in the list defines the row order in the table. When a new CheckUser or Oversighter is elected, their name has to be added there manually.

### Requirements

- Windows with .NET Framework 4.8
- Visual Studio 2022 or the .NET SDK / MSBuild to build
- An account on the Russian Wikipedia with the rights to view the CheckUser log (`checkuser-log`) and the suppression log (`suppressionlog`), plus edit rights
- A [bot password](https://ru.wikipedia.org/wiki/Special:BotPasswords) with only the required rights is recommended instead of the main password

### Configuration

1. Copy `application.properties.example` to `application.properties`.
2. Fill in the required values:

```properties
wiki.url=https://ru.wikipedia.org
wiki.username=UserName@BotName
wiki.password=bot-password
wiki.targetPage=ВП:Проверка участников/Активность/Статистика
wiki.targetPageMonthly=u:BotDR/CU stats
wiki.targetPageOS=ВП:Ревизоры/Статистика
wiki.targetPageOSMonthly=u:BotDR/OS stats
wiki.targetPageTotal=u:BotDR/CU total
wiki.targetPageOSTotal=u:BotDR/OS total
```

All properties are required: if one is missing, the bot stops with the error `Missing Configuration: <key>`.

`application.properties` contains the password, is listed in `.gitignore` and must not be committed to the repository. It is copied to the output directory on build.

### Build and run

```powershell
dotnet build -c Release
cd bin\Release\net48
.\CU-Summary-Bot.exe
```

The bot reads `application.properties` from the current working directory.

A full pass over the logs (`CUtotal`, `OStotal`, the yearly tables) can take several minutes.

### Releases

The workflow `.github/workflows/release.yml` is started manually (Actions → *Build Release* → choose `patch` / `minor` / `major`). It builds the project, creates a `vX.Y.Z` tag and publishes a GitHub Release with a ZIP archive.

### License

The DotNetWikiBot library © Iaroslav Vassiliev is distributed under the GNU GPL 2.0.
