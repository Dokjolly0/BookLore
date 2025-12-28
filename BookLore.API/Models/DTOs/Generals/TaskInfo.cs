using BookLore.API.Enums;

namespace BookLore.API.Models.DTOs.Generals
{
    public class TaskInfo
    {
        public TaskType TaskType { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public bool Parallel { get; set; }

        public bool Async { get; set; }

        public bool CronSupported { get; set; }

        public CronConfig? CronConfig { get; set; }

        public string? Metadata { get; set; }

        // Equivalente di: public static TaskInfo fromTaskType(TaskType taskType)
        public static TaskInfo FromTaskType(TaskType taskType)
        {
            return new TaskInfo
            {
                TaskType = taskType,
                Name = taskType.GetName(),
                Description = taskType.GetDescription(),
                Parallel = taskType.IsParallel(),
                Async = taskType.IsAsync(),
                CronSupported = taskType.IsCronSupported()
            };
        }
    }
}
