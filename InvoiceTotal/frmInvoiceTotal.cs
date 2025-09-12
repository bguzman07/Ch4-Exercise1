namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        int numberOfInvoices = 0;
        decimal totalOfInvoices = 0m;
        decimal avgOfInvoices = 0m;

        decimal largestInvoice = 0m;
        decimal smallestInvoice = Decimal.MaxValue;


        private void btnCalculate_Click(object sender, EventArgs e)
        {
            
            decimal subtotal = Decimal.Parse(txtEnterSubtotal.Text);
            decimal discountPct = .25m;
            decimal discountAmt = subtotal * discountPct;
            decimal invoiceTotal = subtotal - discountAmt;

            discountAmt = Math.Round(discountAmt, 2);
            invoiceTotal = Math.Round(invoiceTotal, 2);

            numberOfInvoices++;
            totalOfInvoices += invoiceTotal;
            avgOfInvoices = totalOfInvoices / numberOfInvoices;

            largestInvoice = Math.Max(largestInvoice, invoiceTotal);
            smallestInvoice = Math.Min(smallestInvoice, invoiceTotal);



            txtSubtotal.Text = subtotal.ToString("c");

            txtDiscountPct.Text = discountPct.ToString("p1");
            txtDiscountAmt.Text = discountAmt.ToString("c");
            txtTotal.Text = invoiceTotal.ToString("c");

            txtInvoiceNum.Text = numberOfInvoices.ToString();
            txtInvoiceTotal.Text = totalOfInvoices.ToString("c");
            txtInvoiceAvg.Text = avgOfInvoices.ToString("c");

            txtLgInvoice.Text = largestInvoice.ToString("c");
            txtSmInvoice.Text = smallestInvoice.ToString("c");

            txtEnterSubtotal.Text = "";
            txtEnterSubtotal.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtEnterSubtotal.Text = "";
            txtSubtotal.Text = "";
            txtDiscountPct.Text = "";
            txtDiscountAmt.Text = "";
            txtTotal.Text = "";
            txtInvoiceNum.Text = "";
            txtInvoiceTotal.Text = "";
            txtInvoiceAvg.Text = "";
            txtLgInvoice.Text = "";
            txtSmInvoice.Text = "";

            numberOfInvoices = 0;
            totalOfInvoices = 0m;
            avgOfInvoices = 0m;

            largestInvoice = 0;
            smallestInvoice = Decimal.MaxValue;

            txtEnterSubtotal.Focus();
        }
    }
}