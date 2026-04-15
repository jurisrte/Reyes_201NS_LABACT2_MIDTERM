using System.Windows.Forms;
using System.Drawing;

namespace HospitalManagementSystem
{
    partial class PatientForm
    {
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtAddress;
        private TextBox txtDiagnosis;
        private Button btnSave;

        private Label lbl1;
        private Label lbl2;
        private Label lbl3;
        private Label lbl4;

        private void InitializeComponent()
        {
            txtName = new TextBox();
            txtAge = new TextBox();
            txtAddress = new TextBox();
            txtDiagnosis = new TextBox();
            btnSave = new Button();

            lbl1 = new Label();
            lbl2 = new Label();
            lbl3 = new Label();
            lbl4 = new Label();

            lbl1.Text = "Name";
            lbl2.Text = "Age";
            lbl3.Text = "Address";
            lbl4.Text = "Diagnosis";

            lbl1.Location = new System.Drawing.Point(20, 20);
            txtName.Location = new System.Drawing.Point(120, 20);

            lbl2.Location = new System.Drawing.Point(20, 60);
            txtAge.Location = new System.Drawing.Point(120, 60);

            lbl3.Location = new System.Drawing.Point(20, 100);
            txtAddress.Location = new System.Drawing.Point(120, 100);

            lbl4.Location = new System.Drawing.Point(20, 140);
            txtDiagnosis.Location = new System.Drawing.Point(120, 140);

            btnSave.Text = "Save";
            btnSave.Location = new System.Drawing.Point(120, 180);
            btnSave.Click += btnSave_Click;

            Controls.Add(lbl1);
            Controls.Add(lbl2);
            Controls.Add(lbl3);
            Controls.Add(lbl4);

            Controls.Add(txtName);
            Controls.Add(txtAge);
            Controls.Add(txtAddress);
            Controls.Add(txtDiagnosis);
            Controls.Add(btnSave);

            Text = "Patient Form";
            ClientSize = new System.Drawing.Size(350, 260);
        }
    }
}