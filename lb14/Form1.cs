namespace lb14
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private TaxSystem taxSystem = new TaxSystem();

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Individual ind = new Individual("John Doe", 4000);
            taxSystem.AddTaxPayer(ind);
            listBoxTaxPayers.Items.Add(ind.Name);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Entrepreneur ent = new Entrepreneur("Jane Smith", 10000, 2000);
            taxSystem.AddTaxPayer(ent);
            listBoxTaxPayers.Items.Add(ent.Name);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Company comp = new Company("TechCorp", 50000, 60);
            taxSystem.AddTaxPayer(comp);
            listBoxTaxPayers.Items.Add(comp.CompanyName);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            TaxCalculatorVisitor calculator = new TaxCalculatorVisitor();
            taxSystem.ProcessVisitor(calculator);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            TaxBenefitVisitor benefits = new TaxBenefitVisitor();
            taxSystem.ProcessVisitor(benefits);
        }
    }
}
