namespace ToDoListApp.ViewModels
{
    // القيم اللي بتيجي من الرابط: ?SearchDeadline=2026-12-30&CurrentPage=2
    public class TodoFilterVM
    {
        public DateTime? SearchDeadline { get; set; }
        public int CurrentPage { get; set; } = 1;
    }
}
