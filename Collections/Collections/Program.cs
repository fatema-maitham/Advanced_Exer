using System.Globalization;
using System.Reflection.Metadata;

namespace Collections
{
    public class Program
    {
        static void Main(string[] args)
        {
            //////////////////////////////////////////////
            // Lists
            //////////////////////////////////////////////
            //List<string> names = new List<string>();

            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            //var cities= new List<string> { "Manama", "Sitra", "Diraz"};

            List<Employee> employees = new List<Employee>();
            Employee emp1 = new Employee(1, "Ali", "Mohamed", 1000);
            Employee emp2 = new Employee(2, "Sara", "Ahmed", 200);
            Employee emp3 = new Employee(3, "Murtada", "Jasim", 1500);


            Employee emp4 = new Employee(4, "Noor", "Hasan", 1000);
            Employee emp5 = new Employee(5, "Baqer", "Ali", 1700);
            Employee emp6 = new Employee(6, "Sayed Mahdi", "Sayed Hassan", 1900);

            //employees.Add(emp1);
            //employees.Add(emp2);

            //employees.Insert(0, emp3);
            employees.AddRange(new[] { emp1, emp2, emp3, emp4, emp5, emp6 });
            //foreach (Employee emp in employees)
            //{
            //    //emp.DisplayInfo();
            //}

            //Employee first = employees[0];
            ////Console.WriteLine(first.ID);

            //Employee second = employees.ElementAt(1);
            ////Console.WriteLine(second.ID);

            //int count = employees.Count;
            ////Console.WriteLine(count);

            //bool hasAli = employees.Contains(emp1);
            ////Console.WriteLine(hasAli);


            //employees.Remove(emp1);
            //employees.RemoveAt(0);

            //employees.RemoveAll(e => e.Salary < 500);
            ////Console.WriteLine("After removing:");
            //foreach (Employee emp in employees)
            //{
            //    //emp.DisplayInfo();
            //}


            //////////////////////////////////////////////
            // Dictionary<TKey, TValue>
            //////////////////////////////////////////////
            Dictionary<int, Employee> employeesDict = new Dictionary<int, Employee>();
            //Employee emp1 = new Employee(1, "Ahmed", "Ali", 1000);
            //Employee emp2 = new Employee(2, "Zahra", "Ali", 1200);

            employeesDict.Add(1, emp1);
            employeesDict.Add(2, emp2);


            employeesDict[3] = new Employee(3, "Hussain", "Mohamed", 1500);

            //foreach (KeyValuePair<int, Employee> kvp in employeesDict)
            //{
            //    Console.WriteLine($"Key: {kvp.Key}, Name: {kvp.Value.FirstName} {kvp.Value.LastName}");
            //    kvp.Value.DisplayInfo();
            //}


            foreach (var kvp in employeesDict)
            {
                //Console.WriteLine($"Key: {kvp.Key}, Name: {kvp.Value.FirstName} {kvp.Value.LastName}");
            }
            //////////////////////////////////////////////
            // Queue<T> – FIFO (First In, First Out)
            //////////////////////////////////////////////
            Queue<string> printJobs = new Queue<string>();
            printJobs.Enqueue("Document1.pdf"); // Add item to the end of the queue
            printJobs.Enqueue("Report.docx");
            printJobs.Enqueue("Image.png");

            string nextJob = printJobs.Dequeue();
            //Console.WriteLine(nextJob);

            string upcoming = printJobs.Peek();
            //Console.WriteLine(upcoming);

            int waiting = printJobs.Count;
            //Console.WriteLine(waiting);
            //////////////////////////////////////////////
            // Stack<T> – LIFO (Last In, First Out)
            //////////////////////////////////////////////
            Stack<string> undoHistory = new Stack<string>();
            undoHistory.Push("Typed 'Hello'");
            undoHistory.Push("Deleted word");
            undoHistory.Push("Changed font");

            string lastAction = undoHistory.Pop();
            String nextAction = undoHistory.Peek();

            int actionsAvailable = undoHistory.Count;

            //Console.WriteLine($"Stack: Last Action = {lastAction}, Next Action = {nextAction}, Actions Available = {actionsAvailable}");
            List<Employee> highEarners = new List<Employee>();
            foreach (var employee in employees)
            {
                if (employee.Salary > 1000)
                    highEarners.Add(employee);
            }
            Console.WriteLine("High Earners:");
            foreach (var emp in highEarners)
            {
                emp.DisplayInfo();
            }

            Console.WriteLine("\nLINQ High Earners:");
            var highEarnersLINQ = employees.Where(e => e.Salary > 1000).ToList();
            Console.WriteLine("High Earners (LINQ):");
            foreach (var emp in highEarnersLINQ)
            {
                emp.DisplayInfo();
            }

            Console.WriteLine("\nOrdering...");
            var sorted = employees.OrderBy(e => e.Salary);
            foreach (var emp in sorted)
            {
                emp.DisplayInfo();
            }


            Console.WriteLine("\nOrdering desc...");
            var dsorted = employees.OrderByDescending(e => e.Salary);
            foreach (var emp in dsorted)
            {
                emp.DisplayInfo();
            }


            Console.WriteLine("\nOrdering multi...");
            var sortm = employees.OrderBy(e => e.ID).ThenBy(e => e.FirstName);
            foreach (var emp in sortm)
            {
                emp.DisplayInfo();
            }


            Console.WriteLine("\nSelect");
            var names = employees.Select(e => (e.FirstName, e.LastName));

            var summary = employees.Select(e => new
            {
                FullName = e.FirstName + " " + e.LastName,
                AnnualSalary = e.Salary * 12
            });

            foreach (var item in summary)
            {
                Console.WriteLine($"Name: {item.FullName}: {item.AnnualSalary}");
            }
            Console.WriteLine("\nChaining...");
            var res = employees
                .Where(e => e.Salary > 1000)
                .OrderByDescending(e => e.Salary)
                .Select(e => (e.FirstName, e.LastName))
                .ToList();

            foreach (var item in res)
            {
                Console.WriteLine($"Name: {item.FirstName} {item.LastName}");
            }


            Console.WriteLine("\nAggregation methods...");
            int total = employees.Count();
            int highestEarners = employees.Count(e => e.Salary > 1000);

            double totalSalary = employees.Sum(e => e.Salary);
            double avgSalary = employees.Average(e => e.Salary);
            double maxSalary = employees.Max(e => e.Salary);
            double minSalary = employees.Min(e => e.Salary);

            Console.WriteLine($"Total employees: {total}");
            Console.WriteLine($"Employees with salary > 1000: {highestEarners}");
            Console.WriteLine($"Total salary: {totalSalary}");
            Console.WriteLine($"Average salary: {Math.Round(avgSalary, 2)}");
            Console.WriteLine($"Maximum salary: {maxSalary}");
            Console.WriteLine($"Minimum salary: {minSalary}");

            Console.WriteLine("\nElement & Boolean methods...");
            // Element Method retrieve a single item from a collection
            var first = employees.First();
            Console.WriteLine(first.FirstName);

            var firstHighEarner = employees.First(e => e.Salary > 1000);
            Console.WriteLine(firstHighEarner.FirstName);

            var highestEarnerName = employees
                .Where(e => e.Salary > 1000)
                .OrderByDescending(e => e.Salary)
                .Select(e => e.FirstName)
                .First();
            Console.WriteLine(highestEarnerName + " has the highest salary.");

            foreach (var e in employees)
            {
                Console.WriteLine($"{e.ID}: {e.FirstName} {e.LastName}");
            }

            var found = employees.FirstOrDefault(e => e.ID == 3);
            Console.WriteLine(found.FirstName);

            //Boolean methods
            bool hasHighEarns = employees.Any(e => e.Salary > 1000);
            bool allAbove500 = employees.All(e => e.Salary > 500);
            bool allAbove1500 = employees.All(e => e.Salary > 1500);

            Console.WriteLine($"Any high earners? {hasHighEarns}");
            Console.WriteLine($"All above 500? {allAbove500}");
            Console.WriteLine($"All above 1500? {allAbove1500}");

            Console.WriteLine("\nDeferred Execution..."); // Not executed when you write it and only runs when the results are needed or called
            var query = employees.Where(e => e.Salary > 1000);
            Console.WriteLine("Employees with salary > 1000:");

            foreach (var e in query)
            {
                Console.WriteLine(e.FirstName);
            }

            var list = query.ToList(); // Force execution and store results in a list
            var array = query.ToArray(); // Force execution and store results in an array

            int count = query.Count(); // query executes here to calculate count}

            var frozenList = query.ToList(); // query executed now, results fixed
            employees.Add(new Employee(10, "Maryam", "Saaed", 3000));
            Console.WriteLine(frozenList.Count); // does NOT include Maryam

            Console.WriteLine("\nLINQ with Dictionary..");
            Dictionary<int, Employee> empDict = new Dictionary<int, Employee>
            {
                { 1, new Employee(1, "Ali", "Mohamed", 1000) },
                { 2, new Employee(2, "Sayed Mohsen", "Sayed Mohammed", 2900) },
                { 3, new Employee(3, "Ali Akbar", "Hussian", 1500) },
                { 4, new Employee(4, "Noor", "Hasan", 1000) },
                { 5, new Employee(5, "Baqer", "Ali", 1700) },
            };

            var ids = empDict.Keys.ToList();
            var allEmployees = empDict.Values.ToList();

            foreach (var id in ids)
            {
                Console.WriteLine(id);
            }

            var hE = empDict.Where(kvp => kvp.Value.Salary > 900).Select(kvp => kvp.Value);
            foreach (var emp in hE)
            {
                emp.DisplayInfo();
            }

        }
    }
}