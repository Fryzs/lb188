namespace lb14
{
    public partial class Form1 : Form
    {
        private readonly TaxSystem taxSystem = new TaxSystem();

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

        private void AddTaxPayer(ITaxPayer payer, string name)
        {
            taxSystem.AddTaxPayer(payer);
            listBoxTaxPayers.Items.Add(name);
        }

        private void button1_Click(object sender, EventArgs e) =>
            AddTaxPayer(new Individual("John Doe", 4000), "John Doe");

        private void button2_Click(object sender, EventArgs e) =>
            AddTaxPayer(new Entrepreneur("Jane Smith", 10000, 2000), "Jane Smith");

        private void button3_Click(object sender, EventArgs e) =>
            AddTaxPayer(new Company("TechCorp", 50000, 60), "TechCorp");

        /// <summary>
        /// Проганяє відвідувача по всіх платниках і показує результати одним
        /// вікном (раніше — окремим вікном на кожного платника).
        /// </summary>
        private void ShowVisitorResults(string title, List<string> results, IVisitor visitor)
        {
            if (taxSystem.TaxPayers.Count == 0)
            {
                MessageBox.Show(this, "Спочатку додайте платників податків.", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            taxSystem.ProcessVisitor(visitor);
            MessageBox.Show(this, string.Join(Environment.NewLine, results), title,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var calculator = new TaxCalculatorVisitor();
            ShowVisitorResults("Податки", calculator.Results, calculator);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var benefits = new TaxBenefitVisitor();
            ShowVisitorResults("Пільги", benefits.Results, benefits);
        }
    }
}
