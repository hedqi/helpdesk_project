using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Enums;

namespace Project.Services
{
    public sealed class SlaCalculator
    {
        public DateTimeOffset CalculateSlaDeadline(DateTimeOffset createdAt, Priority priority)
        {
            if (!Enum.IsDefined(priority))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(priority),
                    priority,
                    "Неизвестный приоритет заявки.");
            }

            return createdAt.AddHours((int)priority);
        }
    }
}
