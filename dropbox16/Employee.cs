namespace dropbox16
{
    internal class Employee
    {
        // fields

        private string employeeId;

        private string name;

        private decimal payRate;

        private decimal hoursWorked;

        // overloaded constructors

        public Employee(string employeeId, string name, decimal payRate)

        {

            EmployeeId = employeeId;

            Name = name;

            PayRate = payRate;

        }

        public Employee(string employeeId, string name,

        decimal payRate, decimal hoursWorked)

        {

            EmployeeId = employeeId;

            Name = name;

            PayRate = payRate;

            HoursWorked = hoursWorked;

        }

        // properties

        public string EmployeeId

        {

            get { return employeeId; }

            set { employeeId = value; }

        }

        public string Name

        {

            get { return name; }

            set { name = value; }

        }

        public decimal PayRate

        {

            get { return payRate; }

            set { payRate = value; }

        }

        public decimal HoursWorked

        {

            get { return hoursWorked; }

            set { hoursWorked = value; }

        }

        // method

        public decimal PayAmount()

        {

            decimal amount;

            amount = PayRate * HoursWorked;

            return amount;

        }

        // ToString

        public override string ToString()

        {

            string str;

            str = $"{EmployeeId}\n{Name}\n{PayRate}\n{HoursWorked}";

            return str;

        }
    }
}
