/*
    Запросы для REST API (заметки).

    Эти же запросы продублированы в коде API (Zara.Api/Data/NotesRepository.cs),
    файл нужен для отчёта: показать, какие SQL-инструкции использует сервер.

    Все запросы работают через представление dbo.vw_Notes, поэтому в ответ
    попадают вычисленные поля TitleWithLogin и CreatedAtFormatted.
*/

USE BeautySalonDB;
GO

/* 1. Список всех заметок (GET /api/notes) */
SELECT NoteID,
       AccountID,
       Login,
       Title,
       Content,
       IsPinned,
       TitleWithLogin,
       CreatedAtFormatted,
       UpdatedAtFormatted,
       DaysSinceCreated
FROM dbo.vw_Notes
ORDER BY IsPinned DESC, NoteID;
GO

/* 2. Одна заметка по идентификатору (GET /api/notes/{id}) */
SELECT NoteID,
       AccountID,
       Login,
       Title,
       Content,
       IsPinned,
       TitleWithLogin,
       CreatedAtFormatted,
       UpdatedAtFormatted,
       DaysSinceCreated
FROM dbo.vw_Notes
WHERE NoteID = @id;
GO

/* 3. Добавление заметки (POST /api/notes) */
INSERT INTO dbo.Notes (AccountID, Title, Content, IsPinned)
OUTPUT INSERTED.NoteID
VALUES (@accountId, @title, @content, @isPinned);
GO

/* 4. Изменение заметки (PUT /api/notes/{id}) */
UPDATE dbo.Notes
SET Title = @title,
    Content = @content,
    IsPinned = @isPinned,
    UpdatedAt = SYSDATETIME()
WHERE NoteID = @id;
GO

/* 5. Удаление заметки (DELETE /api/notes/{id}) */
DELETE FROM dbo.Notes
WHERE NoteID = @id;
GO

/* 6. Поиск заметок по логину или тексту (GET /api/notes?search=...) */
SELECT NoteID, TitleWithLogin, CreatedAtFormatted
FROM dbo.vw_Notes
WHERE Title LIKE N'%' + @search + N'%'
   OR Content LIKE N'%' + @search + N'%'
   OR Login LIKE N'%' + @search + N'%'
ORDER BY NoteID;
GO

/* 7. Сводка для дашборда: сколько заметок у каждого пользователя */
SELECT Login,
       COUNT(*) AS NotesCount,
       SUM(CASE WHEN IsPinned = 1 THEN 1 ELSE 0 END) AS PinnedCount,
       MAX(CreatedAtFormatted) AS LastNote
FROM dbo.vw_Notes
GROUP BY Login
ORDER BY NotesCount DESC;
GO
