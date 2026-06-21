namespace DateMonthCalculationApplication.Models
{
    public class Operation2Model
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        public List<DateOnly> OutputDate { get; set; }
    }
}
