# CU-Summary-Bot

[Русский](#русский) · [English](#english)

---

## Русский

Бот для русскоязычного раздела Википедии, который собирает статистику активности **чекъюзеров** (CheckUser) и **ревизоров** (Oversight) и публикует её на заданных вики-страницах.

### Что делает бот

При каждом запуске бот входит в Википедию через API и обновляет две страницы.

**`wiki.targetPageCU`** (чекъюзеры):
- в скрытом комментарии `<!--halfyear:Имя=N|…-->` — количество записей в журнале проверок за последние 6 полных месяцев для каждого текущего участника группы `checkuser`
- в скрытом комментарии `<!--total:Имя=N|…-->` — общее количество записей в журнале проверок с 2006 года для каждого чекъюзера из `culist`
- видимая таблица с количеством записей в журнале проверок для каждого чекъюзера из `culist` по годам с 2006 года

**`wiki.targetPageOS`** (ревизоры):
- в скрытом комментарии `<!--halfyear:Имя=N|…-->` — количество записей в журнале скрытий за последние 6 полных месяцев для каждого текущего участника группы `suppress`
- в скрытом комментарии `<!--total:Имя=N|…-->` — общее количество записей в журнале скрытий с 2008 года для каждого ревизора из `oslist`
- видимая таблица с количеством записей в журнале скрытий для каждого ревизора из `oslist` по годам с 2008 года

Списки чекъюзеров и ревизоров для годовых и общих данных заданы в `Program.cs` (поля `culist` и `oslist`). Порядок в списке определяет порядок строк в таблице. При избрании нового чекъюзера или ревизора его имя нужно добавить туда вручную.

Если вход не удался или сохранение страницы вернуло ошибку, бот завершается с исключением. Без успешного входа бот ничего не сохраняет (правки отправляются с `assert=user`), поэтому анонимная правка с IP-адреса исключена.

### Требования

- Windows с .NET Framework 4.8
- Visual Studio 2022 или .NET SDK / MSBuild для сборки
- Учётная запись в Русской Википедии с правами просмотра журнала проверок (`checkuser-log`) и журнала скрытий (`suppressionlog`), а также правом редактирования
- [Пароль бота](https://ru.wikipedia.org/wiki/Special:BotPasswords) только с необходимыми правами (вход через `action=login` работает только с паролем бота)

### Настройка

1. Скопируйте `application.properties.example` в `application.properties`.
2. Укажите в нём необходимые данные:

```properties
wiki.url=ru.wikipedia.org
wiki.username=ИмяУчастника@ИмяБота
wiki.password=пароль-бота
wiki.contact=https://ru.wikipedia.org/wiki/User:ИмяУчастника
wiki.targetPageCU=ВП:Проверка участников/Активность/Статистика
wiki.targetPageOS=ВП:Ревизоры/Статистика
```

- `wiki.url` — имя хоста вики; префикс `https://` необязателен.
- `wiki.contact` — контакт (страница участника или e-mail) для заголовка User-Agent. Бот отправляет `CU-Summary-Bot/<версия> (<wiki.contact>)`, как требуют [правила Викимедиа](https://foundation.wikimedia.org/wiki/Policy:Wikimedia_Foundation_User-Agent_Policy). Версия берётся из сборки: в релизах это номер релиза, при локальной сборке — `0.0.0-dev`.

Все параметры обязательны: если какой-то отсутствует, бот завершится с ошибкой `Missing Configuration: <ключ>`.

Файл `application.properties` содержит пароль, внесён в `.gitignore` и не должен попадать в репозиторий. При сборке он копируется в выходной каталог.

### Сборка и запуск

```powershell
dotnet build -c Release
cd bin\Release\net48
.\CU-Summary-Bot.exe
```

Бот читает `application.properties` из текущего рабочего каталога.

Полный проход по журналам (общие и годовые данные) может занять несколько минут.

### Релизы

Workflow `.github/workflows/release.yml` запускается вручную (Actions → *Build Release* → выбрать `patch` / `minor` / `major`). Он собирает проект, создаёт тег `vX.Y.Z` и публикует GitHub Release с ZIP-архивом.

---

## English

A bot for the Russian-language Wikipedia that collects activity statistics of **CheckUsers** and **Oversighters** and publishes them on the configured wiki pages.

### What the bot does

On every run the bot logs in through the API and updates two pages.

**`wiki.targetPageCU`** (CheckUsers):
- in the hidden comment `<!--halfyear:Name=N|…-->`: number of CheckUser log entries over the last 6 full months for each current member of the `checkuser` group
- in the hidden comment `<!--total:Name=N|…-->`: total number of CheckUser log entries since 2006 for each CheckUser in `culist`
- a visible table with the number of CheckUser log entries per year since 2006 for each CheckUser in `culist`

**`wiki.targetPageOS`** (Oversighters):
- in the hidden comment `<!--halfyear:Name=N|…-->`: number of suppression log entries over the last 6 full months for each current member of the `suppress` group
- in the hidden comment `<!--total:Name=N|…-->`: total number of suppression log entries since 2008 for each Oversighter in `oslist`
- a visible table with the number of suppression log entries per year since 2008 for each Oversighter in `oslist`

The lists of CheckUsers and Oversighters for the yearly and total data are defined in `Program.cs` (fields `culist` and `oslist`). The order in the list defines the row order in the table. When a new CheckUser or Oversighter is elected, their name has to be added there manually.

If the login fails or saving a page returns an error, the bot stops with an exception. Without a successful login the bot saves nothing (edits are sent with `assert=user`), so it never edits anonymously from an IP address.

### Requirements

- Windows with .NET Framework 4.8
- Visual Studio 2022 or the .NET SDK / MSBuild to build
- An account on the Russian Wikipedia with the rights to view the CheckUser log (`checkuser-log`) and the suppression log (`suppressionlog`), plus edit rights
- A [bot password](https://ru.wikipedia.org/wiki/Special:BotPasswords) with only the required rights (logging in via `action=login` only works with a bot password)

### Configuration

1. Copy `application.properties.example` to `application.properties`.
2. Fill in the required values:

```properties
wiki.url=ru.wikipedia.org
wiki.username=UserName@BotName
wiki.password=bot-password
wiki.contact=https://ru.wikipedia.org/wiki/User:UserName
wiki.targetPageCU=ВП:Проверка участников/Активность/Статистика
wiki.targetPageOS=ВП:Ревизоры/Статистика
```

- `wiki.url`: host name of the wiki; the `https://` prefix is optional.
- `wiki.contact`: contact information (user page or e-mail) for the User-Agent header. The bot sends `CU-Summary-Bot/<version> (<wiki.contact>)`, as required by the [Wikimedia User-Agent policy](https://foundation.wikimedia.org/wiki/Policy:Wikimedia_Foundation_User-Agent_Policy). The version comes from the assembly: the release number in releases, `0.0.0-dev` in local builds.

All properties are required: if one is missing, the bot stops with the error `Missing Configuration: <key>`.

`application.properties` contains the password, is listed in `.gitignore` and must not be committed to the repository. It is copied to the output directory on build.

### Build and run

```powershell
dotnet build -c Release
cd bin\Release\net48
.\CU-Summary-Bot.exe
```

The bot reads `application.properties` from the current working directory.

A full pass over the logs (total and yearly data) can take several minutes.

### Releases

The workflow `.github/workflows/release.yml` is started manually (Actions → *Build Release* → choose `patch` / `minor` / `major`). It builds the project, creates a `vX.Y.Z` tag and publishes a GitHub Release with a ZIP archive.
