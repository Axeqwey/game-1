# IndieGame Workspace

Базовый каркас для инди-игры на C#.

## Структура

- `src/IndieGame.Game` - точка входа и runtime-часть игры.
- `src/IndieGame.Core` - доменная логика и общие модели.
- `tests/IndieGame.Core.Tests` - unit-тесты core-логики.
- `assets/` - графика, аудио, шейдеры и другие игровые ресурсы.
- `docs/` - геймдизайн и техническая документация.
- `tools/` - вспомогательные утилиты, скрипты и генераторы.

## Команды

```bash
dotnet build IndieGame.sln
dotnet test IndieGame.sln
dotnet run --project src/IndieGame.Game
```
