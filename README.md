# Система записи и учёта прохождения онлайн-курсов

Учебный проект на микросервисной архитектуре (ASP.NET Core, PostgreSQL, Docker Compose).
Администратор создаёт преподавателей, преподаватели ведут курсы и оценивают работы,
студенты записываются на курсы, сдают задания и получают удостоверения.

## Старт

```bash
cp .env.example .env              
docker compose up -d 
docker compose ps                
```

Остановка: `docker compose down` (данные баз сохраняются) или `docker compose down -v` (данные удаляются).

Администратор создаётся при первом запуске: `admin@example.com`, пароль из `ADMIN_PASSWORD` в `.env`
(по умолчанию `Admin12345!`). Начальные данные Сервиса курса: два тестовых курса.

### Режим разработки

Базы в контейнерах, сервисы запускаются из IDE:

```bash
docker compose up -d user-db course-db submission-db notification-db certification-db
```

Настройки для запуска из IDE лежат в `appsettings.Development.json` каждого сервиса.
Сервисы из IDE и из контейнеров одновременно запускать нельзя: заняты одни и те же порты.

## Сервисы

| Сервис | Порт | База данных | Отвечает за |
|---|---|---|---|
| UserService | 5113 | userdb | Регистрация, вход, выдача токенов, создание преподавателей, профиль |
| CourseService | 5112 | coursedb | Курсы, материалы, задания, записи на курс, прогресс, завершение курса |
| SubmissionService | 5114 | submissiondb | Сдача работ студентами, оценки и комментарии |
| NotificationService | 5115 | notificationdb | Уведомления пользователям |
| CertificationService | 5116 | certificatedb | Удостоверения о прохождении курса |

## Как сервисы взаимодействуют

Все связи синхронные (HTTP), связанность предметная: сервис обращается к соседу только за данными,
которыми тот владеет, и не хранит чужие данные «в транзит». Токен пользователя пересылается дальше по цепочке,
каждый сервис сам проверяет подпись и роль.

| Откуда | Куда | Зачем | Если сосед недоступен |
|---|---|---|---|
| Курс | Пользователь | Проверить, что назначаемый преподаватель существует и имеет роль преподавателя | 503, курс не создаётся |
| Сдача работ | Курс | Задания курса: студент записан, срок сдачи не вышел | 503, работа не принимается |
| Сдача работ | Курс | Узнать преподавателя курса (права на оценку) | 503, оценка не сохраняется |
| Сдача работ | Курс | Передать выставленную оценку | оценка сохранена, сбой пишется в лог |
| Сдача работ | Уведомления | Обратная связь студенту | оценка сохранена, сбой пишется в лог |
| Курс | Сертификация | Завершение курса: выдать удостоверение | курс завершён, сбой пишется в лог |
| Курс | Уведомления | Завершение курса: уведомить студента | курс завершён, сбой пишется в лог |
| Сертификация | Пользователь | Имя студента для удостоверения | 503, удостоверение не выдаётся |


## Роли и доступ

| Роль | Как появляется | Основные возможности |
|---|---|---|
| Student | Самостоятельная регистрация | Каталог, запись на курс, материалы своих курсов, сдача работ, прогресс, удостоверения |
| Teacher | Создаётся администратором | Свои курсы, материалы, задания, список студентов, просмотр сдач, оценка |
| Admin | Создаётся при первом запуске | Всё то же для любых курсов, создание преподавателей, назначение преподавателя на курс |

## API

Аутентификация: заголовок `Authorization: Bearer <токен>`. Токен выдаёт `POST /api/users/login`, живёт 60 минут.

**UserService:** `POST /api/users/register`, `POST /api/users/login`, `POST /api/users/teachers` (Admin),
`GET /api/users/me`, `PUT /api/users/me` (редактирование профиля), `GET /api/users/{id}`

**CourseService**
- Курсы: `GET /api/courses?topic=&text=` (каталог, открыт всем), `GET /api/courses/{id}`, `POST /api/courses`,
  `PUT /api/courses/{id}`, `DELETE /api/courses/{id}`, `POST /api/courses/{id}/copy`,
  `POST /api/courses/{id}/close` (завершение по дате), `POST /api/courses/close-expired` (Admin)
- Содержимое: `POST /api/courses/{id}/materials`, `POST /api/courses/{id}/assignments`,
  `GET /api/courses/{id}/assignments`, `GET /api/courses/{id}/content` (материалы, только записанным студентам),
  `GET /api/courses/{id}/students`
- Записи: `POST /api/enrollments`, `GET /api/enrollments` (мой прогресс), `GET /api/enrollments/{id}`,
  `POST /api/enrollments/{id}/start|complete|fail|evaluate`
- Статистика: `GET /api/statistics` (Admin)
- Служебный: `POST /api/results` (сюда SubmissionService сообщает об оценке)

**SubmissionService:** `POST /api/submissions`, `GET /api/submissions/mine`, `GET /api/submissions/{id}`,
`GET /api/submissions?courseId=&assignmentId=`, `POST /api/submissions/{id}/grade`

**NotificationService:** `POST /api/notifications`, `GET /api/notifications?unreadOnly=`,
`GET /api/notifications/{id}`, `POST /api/notifications/{id}/read`

**CertificationService:** `POST /api/certificates`, `GET /api/certificates`, `GET /api/certificates/{id}`,
`GET /api/certificates/{id}/download`

## Реализованные паттерны проектирования (CourseService)

| Паттерн | Тип | Где в коде | Как проверить |
|---|---|---|---|
| Prototype | порождающий | `IPrototype`, метод `Clone()` у курса, заданий и материалов | `POST /api/courses/{id}/copy` |
| Factory Method | порождающий | `MaterialFactory` и фабрики видео, фото, ссылки, `MaterialFactoryProvider` | `POST /api/courses/{id}/materials` |
| Decorator | структурный | `LoggingCourseRepository` оборачивает репозиторий курсов | любой запрос к курсам, строки в логе |
| Proxy | структурный | `CourseContentAccessProxy` пускает к материалам только записанных | `GET /api/courses/{id}/content` |
| Facade | структурный | `CourseCompletionFacade` скрывает расчёт оценки и завершение записи | `POST /api/enrollments/{id}/evaluate` |
| Strategy | поведенческий | `Grading/`: `IGradeStrategy`, среднее и среднее без худшей | `evaluate` с разными стратегиями |
| Chain of Responsibility | поведенческий | `EnrollmentHandler` и три проверки записи | `POST /api/enrollments` |
| State | поведенческий | `IEnrollmentState` и четыре состояния записи | `start`, `complete`, `fail` |

## Тесты

Фреймворк NUnit. Покрыты два сервиса: `CourseService.Tests` и `UserService.Tests`
(положительные сценарии, пустые данные, граничные значения, исключения).

```bash
dotnet test                                   # все тесты решения
```

## Конфигурация

Настройки приходят через переменные окружения (`docker-compose.yml`). Двойное подчёркивание означает вложенность
(`Jwt__Key` соответствует `Jwt:Key`). У всех сервисов обязаны совпадать `Jwt__Key`, `Jwt__Issuer` и `Jwt__Audience`.

| Переменная | Назначение |
|---|---|
| `JWT_KEY` | Ключ подписи токенов (не короче 32 символов), задаётся в `.env` |
| `ADMIN_PASSWORD` | Пароль администратора, создаваемого при первом запуске |
| `Services__*` | Адреса соседних сервисов (внутри сети Docker: `http://<имя-сервиса>:8080/`) |

