using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Enums
{
    public enum Status
    {
        New,
        InProgress,
        Resolved,
        Closed,
        Cancelled
    }

    public static class StatusNames
    {
        public const string New = "Новая";
        public const string InProgress = "В работе";
        public const string Resolved = "На согласовании";
        public const string Closed = "Выполнено";
        public const string Cancelled = "Отклонена";

        public static string ToDatabaseName(Status status)
        {
            return status switch
            {
                Status.New => New,
                Status.InProgress => InProgress,
                Status.Resolved => Resolved,
                Status.Closed => Closed,
                Status.Cancelled => Cancelled,

                _ => throw new ArgumentOutOfRangeException(nameof(status))
            };
        }
        public static Status FromDatabaseName(string name)
        {
            return name switch
            {
                New => Status.New,
                InProgress => Status.InProgress,
                Resolved => Status.Resolved,
                Closed => Status.Closed,
                Cancelled => Status.Cancelled,

                _ => throw new ArgumentException(
                    $"Неизвестный статус: {name}")
            };
        }
    }
}
