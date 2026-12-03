Code Review: TicketFlow
База: C# 12 / .NET 10, консольное приложение, JSON-хранилище.
Гайдлайны: csharpguidelines (Dennis Doomen), Clean Code .NET (thangchung) — подгружены через context7.

Сводная оценка
Слой	Оценка	Комментарий
Domain	7/10	Простые анемичные сущности, mutable-поля
Storage	6/10	Работает, но небезопасно при сбоях / повреждении JSON
Services	7/10	Чисто, но нарушение целостности при удалении
UI	8/10	Структурно неплохо, есть мелочи
Безопасность	4/10	Хеширование паролей слабое
Общий вердикт: для учебного проекта — хорошо, можно идти на защиту. Но есть 3 критичных пункта, которые стоит хотя бы упомянуть в защите как «известные ограничения», а лучше — поправить.

Критичные проблемы (исправить до сдачи)
1. Небезопасное хеширование паролей
src/TicketFlow.App/Services/AuthService.cs:40-50


public static string HashPassword(string password)
{
    var bytes = Encoding.UTF8.GetBytes(password);
    var hash = SHA256.HashData(bytes);  // ← одиночный SHA256 без соли
    ...
}
Проблема: SHA256 — быстрый хеш, не предназначенный для паролей. Без соли уязвим к rainbow tables. В продакшене это уязвимость, в учебном — антипаттерн, на который преподаватель обратит внимание.

Минимальный фикс — Rfc2898DeriveBytes (PBKDF2):


public static string HashPassword(string password)
{
    var salt = RandomNumberGenerator.GetBytes(16);
    var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
    return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
}
Для проверки — разобрать строку и сравнить хеши через CryptographicOperations.FixedTimeEquals.

Если оставлять SHA256 — добавить хотя бы соль (Guid пользователя или отдельное поле Salt) и явно написать в 06-architecture-overview.md: «упрощение в рамках учебного проекта».

2. Потеря данных при повреждённом JSON
src/TicketFlow.App/Storage/JsonRepository.cs:70-73


catch (JsonException)
{
    return new List<T>();  // ← молча возвращаем пустой список
}
Дальше при первом же Add → Save() файл будет перезаписан пустым, все данные потеряны. Это нарушает гайдлайн "Avoid Swallowing Errors".

Фикс:


catch (JsonException ex)
{
    var backup = $"{_filePath}.corrupted-{DateTime.UtcNow:yyyyMMddHHmmss}";
    File.Copy(_filePath, backup, overwrite: true);
    throw new InvalidOperationException(
        $"Repository file '{_filePath}' is corrupted. Backup saved to '{backup}'.", ex);
}
3. Неатомарная запись файла
src/TicketFlow.App/Storage/JsonRepository.cs:47-57

File.WriteAllText — не атомарен. Если процесс упадёт между открытием и закрытием файла — повредится. Особенно опасно потому, что Save() вызывается на каждый Add/Update/Delete.

Фикс — write-through-temp-file:


public void Save()
{
    var directory = Path.GetDirectoryName(_filePath);
    if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        Directory.CreateDirectory(directory);

    var tempPath = _filePath + ".tmp";
    File.WriteAllText(tempPath, JsonSerializer.Serialize(_items, JsonOptions));
    File.Move(tempPath, _filePath, overwrite: true);  // атомарно на одном диске
}
Высокий приоритет
4. Удаление пользователя нарушает целостность
src/TicketFlow.App/Services/UserService.cs:51-64

Метод снимает AssigneeId, но не трогает CustomerId. Если удалить customer'а с заявками — Ticket.CustomerId укажет на несуществующего пользователя, экран TicketDetailScreen покажет «—», и поиск SearchByCustomer сломается.

Решения (выбрать одно):

Запретить удаление при наличии заявок: throw new InvalidOperationException(...).
Каскадно удалить заявки и комментарии.
Soft-delete: добавить IsDeleted и фильтровать.
Минимум — проверить и в UI вывести предупреждение.

5. Авторизация на уровне UI, а не Service
src/TicketFlow.App/UI/Screens/CustomerMenu.cs:82-90


var found = App.Tickets.Search(keyword)
    .Where(t => t.CustomerId == App.CurrentUser!.Id)  // ← фильтр в UI
    .ToList();
Сервис возвращает все тикеты по ключевому слову, и UI потом фильтрует. Если завтра кто-то добавит другой UI и забудет фильтр — будет утечка чужих заявок.

Фикс: перегрузка TicketService.Search(string keyword, User user) или SearchForUser(...) — авторизация принадлежит сервису.

6. Race в NextTicketNumber
src/TicketFlow.App/Storage/DataContext.cs:25-29

Max + 1 без блокировки — для текущего однопоточного консольного приложения не критично, но это потенциальная бомба. Минимум — добавить XML-комментарий: <remarks>Not thread-safe; expected to be called from single UI thread.</remarks>.

Средний приоритет
7. Имя AppContext конфликтует с System.AppContext
src/TicketFlow.App/UI/Screens/AppContext.cs:7
src/TicketFlow.App/Program.cs:5
src/TicketFlow.App/UI/MenuRouter.cs:3

В двух файлах появился using AppContext = TicketFlow.App.UI.Screens.AppContext; — это признак того, что имя выбрано неудачно. Гайдлайн: избегать имён, конфликтующих с BCL.

Переименовать в AppSession, AppServices или Application — уйдёт необходимость в alias.

8. Слабая email-валидация
src/TicketFlow.App/UI/InputValidator.cs:40-48

value.Contains('@') && value.Contains('.') && value.Length >= 5 пропустит @.aa, a.@, @a..


public static string ReadEmail(string prompt)
{
    while (true)
    {
        var value = ReadNonEmpty(prompt);
        if (System.Net.Mail.MailAddress.TryCreate(value, out _)) return value;
        ConsoleHelper.WriteError("Некорректный email.");
    }
}
9. Дублирование ShouldExit в каждом меню
src/TicketFlow.App/UI/MenuRouter.cs:46-53
src/TicketFlow.App/UI/Screens/CustomerMenu.cs:7,13
src/TicketFlow.App/UI/Screens/AgentMenu.cs:7,13
src/TicketFlow.App/UI/Screens/AdminMenu.cs:7,13

_exit/ShouldExit повторяется в трёх классах + MenuRouter пишет огромный switch на каждый тип. Нарушение OCP — добавишь четвёртое меню, придётся править MenuRouter.

Фикс — поднять ShouldExit в MenuScreen:


public abstract class MenuScreen
{
    public bool ShouldExit { get; protected set; }
    protected virtual void OnExit() { ShouldExit = true; }
    ...
}
И в MenuRouter — просто if (menu.ShouldExit) break;.

10. Mutable Domain entities
src/TicketFlow.App/Domain/Entities/Ticket.cs:8-18
src/TicketFlow.App/Domain/Entities/User.cs:8-13

Все свойства имеют публичный set; — внешний код может выставить Status = Closed без ClosedAt, или поменять CustomerId после создания. Вся валидация — в сервисах, что хрупко.

Минимум:

init; для неизменяемых после создания: CustomerId, Number.
Методы-мутаторы: ticket.AssignTo(agentId), ticket.Close() — со встроенной логикой ClosedAt = UtcNow, Touch().
Это уже сделано через Touch(), но можно довести до конца.

11. Потеря транзакционности в TicketService.Delete
src/TicketFlow.App/Services/TicketService.cs:104-111

Удаляет каждый комментарий отдельным Save(), потом тикет ещё одним Save(). Если упадёт посередине — комментарии удалены, а тикет остался. На JSON-хранилище без UoW сложно, но можно хотя бы поменять порядок (тикет первым) и использовать batch-удаление.

Низкий приоритет / косметика
12. Заглушка в меню клиента
src/TicketFlow.App/UI/Screens/CustomerMenu.cs:22


"Сменить пароль (выход не реализован)"
Странная подпись и нерабочая функция. На демо-показе спросят — лучше убрать пункт или реализовать (хотя бы 5 строк через AuthService).

13. Admin может понизить себе роль
src/TicketFlow.App/UI/Screens/AdminMenu.cs:88-97

Защита есть только от DeleteUser для самого себя, но ChangeRole позволяет admin'у понизить себя до Customer и потерять доступ. Добавить аналогичный гард.

14. README расходится с csproj
README.md:68: «C# 12 / .NET 10 (целится на LTS-совместимое API; план изначально предусматривал .NET 8)» — фраза мутная. На защите спросят: почему .NET 10, а не LTS .NET 8? Уточнить.

15. Магическое число depth < 6
src/TicketFlow.App/Program.cs:58


for (int depth = 0; depth < 6; depth++)
Заменить на const int MaxParentDirsToSearch = 6; с комментарием почему 6.

16. Таблицы без верхней/нижней границы
src/TicketFlow.App/UI/ConsoleHelper.cs:51-96

WriteTable рисует только разделитель между header и данными, но не верх/низ. Визуально «открытая» таблица. Добавить ┌─┬─┐ сверху и └─┴─┘ снизу.

17. Двойной try/catch в LoginScreen
src/TicketFlow.App/UI/Screens/LoginScreen.cs:50-60

MenuScreen.Render уже оборачивает HandleChoice в try/catch (MenuScreen.cs:36-44). Внутренний catch в DoRegister дублирует поведение. Удалить внутренний.

18. ToString("x2") без culture
src/TicketFlow.App/Services/AuthService.cs:47

Для hex это безопасно (символы 0–9, a–f), но по гайдам — ToString("x2", CultureInfo.InvariantCulture). Либо Convert.ToHexString(hash).ToLowerInvariant() — короче и стандарт.

19. Seeder со static состоянием
src/TicketFlow.App/Program.cs:76-78

LastSeedReport — static-поле, перетекающее между вызовами. Для текущей структуры терпимо, но для тестируемости лучше передавать как out/return.

20. Нет проектного .editorconfig
Без него стиль кода зависит от настроек IDE каждого разработчика. Гайдлайны рекомендуют закоммитить .editorconfig. Добавить даже минимальный (indent_style=space, indent_size=4, insert_final_newline=true).

Что хорошо
Чистая многослойная архитектура Domain → Storage → Services → UI, без перетеканий.
IRepository<T> + JsonRepository<T> — правильный generic-репозиторий.
Ticket.Touch() — выделение мутации в метод (хороший шаг к DDD).
nullable включён, обнуляемые типы используются осознанно (AssigneeId?, ClosedAt?).
Использование IReadOnlyList<T> в публичном API сервисов — соответствует гайдам.
record-подобный паттерн с init; для Id и CreatedAt — корректно.
Switch-выражения для маппинга цветов и ролей — современный C#.
EnumConverter в JSON — правильная сериализация по именам, а не цифрам.
Validation в Register/Create (ArgumentException на пустые поля) — соответствует гайду «throw, don't return status».
Search представлен через перегрузки (string, TicketStatus, Priority) — это, вероятно, специально под требование задания «3 перегрузки», и сделано чисто.
Рекомендации к защите
Что обязательно поправить (минимум 30 минут работы):

Соль для пароля (#1) — даже если оставить SHA256.
Бэкап повреждённого JSON (#2) — 5 строк кода.
Проверка зависимостей при удалении user (#4) — в UserService.Delete добавить if (есть тикеты) throw.
Убрать заглушку «Сменить пароль» (#12).
Защита от понижения себя (#13).
Что упомянуть как «известные ограничения / возможности развития» в 06-architecture-overview.md:

Однопоточная модель → отсутствие блокировок.
JSON-хранилище → отсутствие UoW/транзакций.
Mutable entities → анемичная модель.
Email-валидация упрощённая.
С этими поправками проект будет в очень хорошей форме для сдачи.