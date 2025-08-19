using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTreckerRestApi
{
    public class Models
    {
    }

    public class User
    {
        public int IDuser { get; set; }
        public long TelegramID { get; set; }
        public string ShortName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhotoURL { get; set; }
        public DateTime RegistrationDate { get; set; }
        public DateTime UpdateDate { get; set; }
    }

    public class Project
    {
        public int IDproject { get; set; }
        public string NameProject { get; set; }
        public string? DescriptionProject { get; set; }
        public DateTime DateCreateProject { get; set; }
        public DateTime DateUpdateProject { get; set; }

        public List<Task> Tasks { get; set; } = new List<Task>();
    }

    public class Status
    {
        public int IDstatus { get; set; }

        [Column("namestatuc")] // Указываем точное имя столбца из БД
        public string NameStatus { get; set; }

        public string? ColorCode { get; set; }
        public bool IsSystem { get; set; }

        public List<Task> Tasks { get; set; } = new List<Task>();
    }
    public class Task
    {
        public int IDtask { get; set; }
        public int StatusID { get; set; }
        public Status Status { get; set; }
        public int ProjectID { get; set; }
        public Project Project { get; set; }
        public string NameTask { get; set; }
        public string? DescriptionTask { get; set; }
        public DateTime? DateBeginTask { get; set; }
        public DateTime? DateEndTask { get; set; }
        public DateTime DateCreateTask { get; set; }
        public DateTime? DateUpdateTask { get; set; }
    }
}
