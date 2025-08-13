namespace dropbox16
{
    public partial class AddEmployeeForm : Form
    {
        /* 
         * I don't like the lack of Employee ID verification. Textbook code allows for multiple
         * employees with the same EmployeeID. I've added a check.
         */

        /*
         * this list, like AddHoursForm will check existing file and populate list with that. It will
         * also let each employee added be directly added to this list to check EmployeeID is not duplicated.
        */
        List<Employee> employees = new List<Employee>();
        public AddEmployeeForm()
        {
            InitializeComponent();
        }
        // method to check for employeeID - default condition true
        private bool EmployeeIdExists()
        {
            foreach (Employee emp in employees)
            {
                if (emp.EmployeeId.Equals(idTextBox.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;  // found duplicate
                }
            }
            return false;  // no duplicates found
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            using StreamWriter sw = File.AppendText("employee.txt");

            if (!(string.IsNullOrWhiteSpace(idTextBox.Text) ||

            string.IsNullOrWhiteSpace(nameTextBox.Text) ||

            string.IsNullOrWhiteSpace(payRateTextBox.Text)))

            {

                if (decimal.TryParse(payRateTextBox.Text,

                out decimal payRate) && payRate >= 0)

                {
                    // only execute if the EmployeeID entered in idTextBox does not exist

                    if (!(EmployeeIdExists()))
                    {
                        // make an object from the data entry form
                        // Trim whitespace from idTextBox (helps with stricter checking for EmployeeIdExists method)

                        Employee employee = new Employee

                        (idTextBox.Text.Trim(), nameTextBox.Text, payRate);

                        // save the employee to the list

                        employees.Add(employee);

                        // save the employee record to the file

                        sw.WriteLine(employee);

                        // clear the textboxes

                        clearButton.PerformClick();
                    }
                    
                    // if the employeeID is already used display message, clear id box and set focus to id box

                    else
                    {
                        MessageBox.Show("EmployeeID already exists.");
                        idTextBox.Clear();
                        idTextBox.Focus();

                    }
                }
               
                // if the pay rate is not a number, clear payrate box and set focus to pay rate box

                else

                {

                    MessageBox.Show("Pay rate must be a number.");
                    payRateTextBox.Clear();
                    payRateTextBox.Focus();

                }

            }

            else

            {

                MessageBox.Show("All fields are required.");

            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            idTextBox.Clear();

            nameTextBox.Clear();

            payRateTextBox.Clear();

            idTextBox.Focus();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        // add the form load event here to check for existing employee.txt file to populate list of employees
        // for EmployeeID checking
        private void AddEmployeeForm_Load(object sender, EventArgs e)
        {
            if (File.Exists("employee.txt"))

            {

                using StreamReader sr =

                new StreamReader("employee.txt");

                string employeeId;

                while ((employeeId = sr.ReadLine()) != null)

                {

                    Employee employee = new Employee(employeeId,

                    sr.ReadLine(),

                    decimal.Parse(sr.ReadLine()),

                    decimal.Parse(sr.ReadLine()));

                    employees.Add(employee);

                }
            }
        }
    }
}
