# ToDoListApp (ASP.NET Core MVC, .NET 11)

## التشغيل
1. افتح `ToDoListApp.sln` في Visual Studio 2026.
2. راجع `DefaultConnection` في `appsettings.json` (دلوقتي على `Server=.`، والداتا بيز اسمها `ToDoList`).
3. من Package Manager Console:
   ```
   Add-Migration Initial
   Update-Database
   ```
4. شغّل بـ F5.

## الملفات المهمة
| الملف | فيه إيه |
|---|---|
| `Models/TodoItem.cs` | المهمة |
| `ViewModels/TodoFilterVM.cs` | تاريخ البحث ورقم الصفحة |
| `Controllers/TodoItemController.cs` | العرض والإضافة والتعديل والمسح والملفات |
| `Views/TodoItem/` | Index و Create و Edit |
| `wwwroot/files/` | الملفات المرفوعة |
| `wwwroot/css/todo.css` | الألوان والشكل |
