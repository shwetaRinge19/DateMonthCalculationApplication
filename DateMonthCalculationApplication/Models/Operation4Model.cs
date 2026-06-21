namespace DateMonthCalculationApplication.Models
{
    public class Operation4Model
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        public List<MonthMondays> OutputData { get; set; }
    }

    public class MonthMondays
    {
        public string MonthName { get; set; }
        public DateOnly FirstMonday { get; set; }
        public DateOnly LastMonday { get; set; }
    }
}
