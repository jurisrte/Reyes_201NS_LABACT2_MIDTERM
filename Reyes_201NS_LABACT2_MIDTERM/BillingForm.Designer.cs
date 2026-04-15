using System.Windows.Forms;

namespace HospitalManagementSystem
{
    partial class BillingForm
    {
        private TextBox txtPatient;
        private TextBox txtAmount;
        private ComboBox cmbStatus;
        private Button btnSave;

        private Label lbl1;
        private Label lbl2;
        private Label lbl3;

        private void InitializeComponent()
        {
            txtPatient = new TextBox();
            txtAmount = new TextBox();
            cmbStatus = new ComboBox();
            btnSave = new Button();

            lbl1 = new Label();
            lbl2 = new Label();
            lbl3 = new Label();

            SuspendLayout();

            lbl1.Text = "Patient Name";
            lbl2.Text = "Amount";
            lbl3.Text = "Payment Status";

            lbl1.Location = new System.Drawing.Point(20, 20);
            txtPatient.Location = new System.Drawing.Point(150, 20);
            txtPatient.Width = 200;

            lbl2.Location = new System.Drawing.Point(20, 60);
            txtAmount.Location = new System.Drawing.Point(150, 60);
            txtAmount.Width = 200;

            lbl3.Location = new System.Drawing.Point(20, 100);
            cmbStatus.Location = new System.Drawing.Point(150, 100);
            cmbStatus.Width = 200;

            cmbStatus.Items.Add("Paid");
            cmbStatus.Items.Add("Unpaid");

            btnSave.Text = "Save";
            btnSave.Location = new System.Drawing.Point(150, 150);
            btnSave.Width = 100;

            btnSave.Click += BtnSave_Click;

            Controls.Add(lbl1);
            Controls.Add(lbl2);
            Controls.Add(lbl3);

            Controls.Add(txtPatient);
            Controls.Add(txtAmount);
            Controls.Add(cmbStatus);
            Controls.Add(btnSave);

            Text = "Billing Form";
            ClientSize = new System.Drawing.Size(420, 230);

            ResumeLayout(false);
        }

        private void BtnSave_Click(object sender, System.EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatient.Text))
            {
                MessageBox.Show("Patient name is required.");
                return;
            }

            if (!float.TryParse(txtAmount.Text, out float amount))
            {
                MessageBox.Show("Invalid amount. Please enter a valid number.");
                txtAmount.Focus();
                return;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select payment status.");
                return;
            }

            MessageBox.Show(
                "Billing Saved\n\n" +
                "Patient: " + txtPatient.Text + "\n" +
                "Amount: " + amount.ToString("0.00") + "\n" +
                "Status: " + cmbStatus.Text
            );
        }
    }
}