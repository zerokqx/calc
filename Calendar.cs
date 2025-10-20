namespace CalendarSpace
{
    class DateWithWeak
    {
        public DateOnly Date;
        public int DayOfWeek;
        public string DayName;

        public DateWithWeak(DateOnly date, int dayOfWeek, string dayName)
        {
            Date = date;
            DayOfWeek = dayOfWeek;
            DayName = dayName;
        }
    }

    public class Calendar
    {
        List<DateWithWeak> DateWithWeaks = new List<DateWithWeak>();

        Dictionary<string, string> daysMap = new Dictionary<string, string>()
        {
            { "Monday", "Понедельник" },
            { "Tuesday", "Вторник" },
            { "Wednesday", "Среда" },
            { "Thursday", "Четверг" },
            { "Friday", "Пятница" },
            { "Saturday", "Суббота" },
            { "Sunday", "Воскресенье" },
        };

        public Calendar()
        {
            Console.WriteLine("Введите день недели с какого начнем месяц:");
            if (byte.TryParse(Console.ReadLine(), out byte day) && day >= 1 && day <= 7)
            {
                byte maxDays = 31;
                List<DateOnly> templateDates = new List<DateOnly>();
                for (byte i = 1; i <= maxDays; i++)
                {
                    templateDates.Add(new DateOnly(DateTime.Now.Year, 5, i));
                }

                DayOfWeek startDayOfWeek = (DayOfWeek)(day % 7);

                for (int i = 0; i < templateDates.Count; i++)
                {
                    DateOnly date = templateDates[i];
                    DayOfWeek realDayOfWeek = date.DayOfWeek;

                    int offset = ((int)realDayOfWeek - (int)startDayOfWeek + 7) % 7;

                    DayOfWeek dayOfWeekForOffset = (DayOfWeek)(((int)startDayOfWeek + offset) % 7);
                    string dayName = daysMap[dayOfWeekForOffset.ToString()];

                    DateWithWeaks.Add(new DateWithWeak(date, offset, dayName));
                }
                Console.WriteLine("Проверим рабочий ли день или нет:");
                if (byte.TryParse(Console.ReadLine(), out byte inputDay) && inputDay <= maxDays)
                {
                    foreach (DateWithWeak date in DateWithWeaks)
                    {
                        if (date.Date.Day == inputDay)
                        {
                            Console.WriteLine(date.Date);
                            Console.WriteLine(date.DayName);
                            Console.WriteLine(date.DayOfWeek);
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Это не число.");
            }
        }
    }
}
