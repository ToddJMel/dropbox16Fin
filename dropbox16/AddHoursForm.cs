namespace dropbox16
{
    public partial class AddHoursForm : Form
    {
        List<Employee> employees = new List<Employee>();
        public AddHoursForm()
        {
            InitializeComponent();
        }
        private void AddHoursForm_Load(object sender, EventArgs e)

        {

            // remove the controlBox on top right

            ControlBox = false;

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

                // display first employee

                if (employees.Count > 0)

                {

                    idLabel.Text = employees[0].EmployeeId;

                    nameLabel.Text = employees[0].Name;

                }

                else

                {

                    MessageBox.Show("No employees in the file.");

                    nextButton.Enabled = false;

                }

            }

            else

            {

                MessageBox.Show("Missing employee.txt");

                Close();

            }



        }

        // changed this from 1 to 0 so we start at the beginning of the list

        int count = 0; // this is a field
        private void nextButton_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(hoursTextBox.Text, out decimal hours) && hours >= 0)

            {
                /* 
                 * Code from textbook didn't handle clicking Next after the last employee so I used
                 * the MessageBox below to troubleshoot and then implemented the commented changes below
                 * 
                 * Troubleshooting MessageBox, used to check count compared to employees.Count
                 * MessageBox.Show("Employees: " + employees.Count + " Employee Count: " + count);
                 *
                 */

                // add hours worked to the array - changed count + 1 to count to not skip first element
                // also, this just updates the first element of list (one that displays initially)

                employees[count].HoursWorked = hours;

                // changed employees.Count to employees.Count -1 so it works with display next employee
                // change made below

                if (count < employees.Count - 1)

                {
                    // changed employees[count] to employees[count + 1] to display the next employee

                    idLabel.Text = employees[count + 1].EmployeeId;

                    nameLabel.Text = employees[count + 1].Name;

                    count++;

                }

                else

                {

                    MessageBox.Show("No more records.");

                    nextButton.Enabled = false;

                    idLabel.Text = string.Empty;

                    nameLabel.Text = string.Empty;

                }

            }

            else

            {

                MessageBox.Show("Hours worked must be a number.");

            }

            clearButton.PerformClick();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            hoursTextBox.Clear();

            hoursTextBox.Focus();
        }

        /*
         * I think Close & Save should save the current value in the form as well. I've added code
         * to make that happen.
         */
        private void closeAndSaveButton_Click(object sender, EventArgs e)
        {
            // saves the current employee's hours worked if it is a valid decimal >= 0 

            if (decimal.TryParse(hoursTextBox.Text, out decimal hours) && hours >= 0)
            {
                // this count < employees.Count -1 prevents changing the last employees hours if there is a number 
                // in the hours worked when Close & Save is clicked after all employees have hours entered

                if (count < employees.Count - 1)
                {
                    employees[count].HoursWorked = hours;
                }
                else
                {
                    MessageBox.Show("No more records. Saving previous entries.");
                }
                
            }
            
            // if it is not a valid decimal >= 0, gives appropriate message.
            
            else
            {
                MessageBox.Show("Hours worked must be a number. This record will not be saved, but all previous records will.");
            }
            using StreamWriter sw = File.CreateText("employee.txt");

            foreach (Employee employee in employees)

            {

                sw.WriteLine(employee);

            }

            Close();
        }
    }
}
