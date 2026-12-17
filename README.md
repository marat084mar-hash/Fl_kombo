# Autostart Lab

Учебный репозиторий: как работают механизмы автозапуска Windows и как их увидеть.

## Состав

- `AutostartDemo.cs` — добавление/удаление/просмотр записи в Run-ключе (демо: `notepad.exe`).
- `tasks-demo.ps1` — создание/просмотр/удаление задачи через `schtasks`.
- `Detect-Autostart.ps1` — сводка по всем стандартным точкам автозапуска.

## Запуск

### Демо Run-ключа

```bash
csc AutostartDemo.cs
AutostartDemo.exe add
AutostartDemo.exe list
AutostartDemo.exe remove
