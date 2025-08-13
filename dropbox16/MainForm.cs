namespace dropbox16
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void addEmployeeButton_Click(object sender, EventArgs e)
        {
            AddEmployeeForm addEmployeeForm = new AddEmployeeForm();

            addEmployeeForm.ShowDialog();
        }

        private void addHoursWorkedButton_Click(object sender, EventArgs e)
        {
            AddHoursForm addHoursForm = new AddHoursForm();

            addHoursForm.ShowDialog();
        }

        private void displayAllButton_Click(object sender, EventArgs e)
        {
            DisplayAllForm displayAllForm = new DisplayAllForm();

            displayAllForm.ShowDialog();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
