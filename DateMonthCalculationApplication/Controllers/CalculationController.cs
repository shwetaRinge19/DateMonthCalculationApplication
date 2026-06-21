using DateMonthCalculationApplication.Entity;
using DateMonthCalculationApplication.Models;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DateMonthCalculationApplication.Controllers
{
    public class CalculationController : Controller
    {
        private readonly DateMonthCalculationDbContext _context;

        public CalculationController(DateMonthCalculationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        //Get Next 10 Thursdays from the date
        public IActionResult Operation1()
        {

            return View();
        }
        [HttpPost]
        //Get Next 10 Thursdays from the date
        public async Task<IActionResult> Operation1(DateOnly date)
        {
            Operation1Model operation1Model = new Operation1Model();

            var thursdays = new List<DateOnly>();
            var currentdate = date;
            while(thursdays.Count <10)
            {
                if(currentdate.DayOfWeek == DayOfWeek.Thursday)
                {
                    thursdays.Add(currentdate);
                }
                currentdate = currentdate.AddDays(1);
            }

            // Convert List<DateOnly> to comma-separated string
            string outputDatesString = string.Join(", ", thursdays.Select(d => d.ToString("dd-MM-yyyy")));

            // Save to DB
            var record = new CalculationResult
            {
                Operation = 1,
                InputData = date.ToString("dd-MM-yyyy"),
                OutputData = outputDatesString
            };

            _context.CalculationResults.Add(record);
            await _context.SaveChangesAsync();

            operation1Model.InputDate = date;
            operation1Model.OutputDate = thursdays;
            return View(operation1Model);
        }

        [HttpGet]
        public IActionResult Operation2()
        {
            return View();
        }

        [HttpPost]
        //Get Weekends from the date range
        public async Task<IActionResult> Operation2(DateOnly startDate , DateOnly endDate)
        {
            Operation2Model operation2Model = new Operation2Model();

            var weekends = new List<DateOnly>();
            var Startdate = startDate;
            var Enddate = endDate;
            var currentdate = startDate;
            while (currentdate <= endDate)
            {
                if (currentdate.DayOfWeek == DayOfWeek.Saturday || currentdate.DayOfWeek == DayOfWeek.Sunday)
                {
                    weekends.Add(currentdate);
                }
                currentdate = currentdate.AddDays(1);
            }

            // Convert List<DateOnly> to comma-separated string
            string inputDatesString = $"{startDate:dd-MM-yyy} - {endDate:dd-MM-yyy}";
            string outputDatesString = string.Join(", ", weekends.Select(d => d.ToString("dd-MM-yyyy")));

            // Save to DB
            var record = new CalculationResult
            {
                Operation = 2,
                InputData = inputDatesString,
                OutputData = outputDatesString
            };

            _context.CalculationResults.Add(record);
            await _context.SaveChangesAsync();

            operation2Model.StartDate = startDate;
            operation2Model.EndDate = endDate;
            operation2Model.OutputDate = weekends;
            return View(operation2Model);
        }

        [HttpGet]
        public IActionResult Operation3()
        {
            return View();
        }

        //Get First and last day from the month
        public async Task<IActionResult> Operation3(string month)
        {
            Operation3Model operation3Model = new Operation3Model();

            var parts = month.Split('-');
            int year = int.Parse(parts[0]);
            int monthno = int.Parse(parts[1]);

            // Get start and end dates of the month
            DateOnly startDate = new DateOnly(year, monthno, 1);
            DateOnly endDate = startDate.AddMonths(1).AddDays(-1);

            string StartDay = startDate.DayOfWeek.ToString();
            string EndDay = endDate.DayOfWeek.ToString();

            DateOnly date = new DateOnly(year, monthno, 1);

            // Get full month name with year
            string formatted = date.ToString("MMMM yyyy");

            // Convert List<DateOnly> to comma-separated string
            string inputDatesString = formatted;
            string outputDatesString = $"First day : {StartDay} & Last day : {EndDay}";

            // Save to DB
            var record = new CalculationResult
            {
                Operation = 3,
                InputData = inputDatesString,
                OutputData = outputDatesString
            };

            _context.CalculationResults.Add(record);
            await _context.SaveChangesAsync();

            operation3Model.Month = inputDatesString;
            operation3Model.OutputDays = outputDatesString;
            return View(operation3Model);
        }

        [HttpGet]
        public IActionResult Operation4()
        {
            return View();
        }

        [HttpPost]
        //Get First and last Monday of Month from the Date
        public async Task<IActionResult> Operation4(DateOnly startDate, DateOnly endDate)
        {
            Operation4Model operation4Model = new Operation4Model
            {
                StartDate = startDate,
                EndDate = endDate,
                OutputData = new List<MonthMondays>()
            };

            // Start from the first day of the startDate's month                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         ,2
            
            DateOnly currentMonth = new DateOnly(startDate.Year, startDate.Month, 1);

            while (currentMonth <= endDate)
            {
                // First and last day of the current month
                var monthStart = currentMonth;
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);

                // Find first Monday
                DateOnly firstMonday = monthStart;
                while (firstMonday.DayOfWeek != DayOfWeek.Monday)
                {
                    firstMonday = firstMonday.AddDays(1);
                }

                // Find last Monday
                DateOnly lastMonday = monthEnd;
                while (lastMonday.DayOfWeek != DayOfWeek.Monday)
                {
                    lastMonday = lastMonday.AddDays(-1);
                }

                operation4Model.OutputData.Add(new MonthMondays
                {
                    MonthName = monthStart.ToString("MMMM yyyy"),
                    FirstMonday = firstMonday,
                    LastMonday = lastMonday
                });

                // Move to the first day of the next month
                currentMonth = currentMonth.AddMonths(1);
            }

            // Convert input/output to string for DB
            string inputDatesString = $"{startDate:dd-MM-yyyy} - {endDate:dd-MM-yyyy}";
            string outputDatesString = string.Join("; ", operation4Model.OutputData.Select(m =>
                $"{m.MonthName}: {m.FirstMonday:dd-MM-yyyy} - {m.LastMonday:dd-MM-yyyy}"));

            // Save to DB
            var record = new CalculationResult
            {
                Operation = 4,
                InputData = inputDatesString,
                OutputData = outputDatesString
            };

            _context.CalculationResults.Add(record);
            await _context.SaveChangesAsync();

            return View(operation4Model);
        }

    }
}
