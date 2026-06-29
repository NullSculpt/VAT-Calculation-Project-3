namespace VAT_Calculation__Project__3_
{
    public partial class Form : System.Windows.Forms.Form
    {
        public Form()
        {
            InitializeComponent();
        }

        private void calculateBtn_Click(object sender, EventArgs e)
        {
            try
            {

              
                // 1. Using decimal for financial accuracy
                decimal amount = decimal.Parse(amountTxtBox.Text);
                decimal vatRate = decimal.Parse(VatTxtBox.Text);

                if (amount < 0 || vatRate < 0)
                {
                    MessageBox.Show("Values cannot be negative.");
                    return;
                }

                decimal vatAmount = 0;
                decimal resultPrice = 0;
                string labelText = "";
                string dateStr = DateTime.Now.ToString("dd/MM/yyyy");

                if (!vatCheck.Checked)
                {
                    // Checkbox NOT checked: Amount is base price. Calculate VAT and find TOTAL price.
                    vatAmount = amount * (vatRate / 100);
                    resultPrice = amount + vatAmount;
                    labelText = "Total Price (VAT Inc.): ";
                }
                else
                {
                    // Checkbox IS checked: Amount includes VAT. Remove VAT to find NET price.
                    resultPrice = amount / (1 + (vatRate / 100));
                    vatAmount = amount - resultPrice; // Total minus net gives the precise VAT amount
                    labelText = "Net Price (VAT Excl.): ";
                }

                // 2. Clean single-line output including the requested VAT Amount
                listBox1.Items.Add($"{labelText}{resultPrice:F2} | VAT Amount: {vatAmount:F2} | Date: {dateStr}");
            }
            catch
            {
                MessageBox.Show("Invalid Numbers or Null Area", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
