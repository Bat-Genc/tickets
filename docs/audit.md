# Одит на дефектите (Част 1)

## Дефекти, поправени в `cinemaTickets_fixed.zip` (Етап 3)

1. **`/Movies` гърми** — липсва регистрация на `IMoviesService`/`MoviesService` в DI контейнера.
2. **Триене на продуцент трие актьор** — `ProducersService.Delete` каскадно засяга `Actor_Movie` заради споделен Id.
3. **Търсенето не работи по част от дума** — `Filter` не превежда `Contains` в SQL `LIKE`.
4. **`MovieService` → `MoviesService`** — преименуване/нов клас с `Include`-и за `Cinema`, `Producer`, `Actors_Movies.Actor`.
5. **Липсва antiforgery** — `[ValidateAntiForgeryToken]` липсва по POST действията; добавен е глобален `AutoValidateAntiforgeryTokenAttribute`.
6. **Липсва `NotFound` view** — `/Actors/Details/9999` дава грешка вместо 404 страница.
7. **Редакцията не записва веднага** — липсва `SaveChanges`/`Update` в сървиса.
8. **`float-end` / `textarea`** — бутоните не са подравнени, Bio е едноредово поле.
9. **`EnsureCreated()` вместо `Migrate()`** — seed-ът създава схема вместо да прилага миграции.
10. **Твърдо кодиран `CinemaId = 3` и външни картинки** — seed данните чупят при липса на външен ресурс.

## Какво остава след Етап 3

- Замяна на `EnsureCreated()` с `Migrate()`, махане на твърдо кодираните `CinemaId = 3` и външните картинки от seed данните.
- Валидации на `Movie` (`[Required]`, `EndDate > StartDate`).
- ViewModels, общ базов клас за Actor и Producer, регистриране на Identity и `UseAuthentication()`.
- Тестов проект и стъпка `Test` в CI (Част 5).
- Чистене на дублираната папка `wwwroot/wwwroot` и надграждане на Bootstrap.
