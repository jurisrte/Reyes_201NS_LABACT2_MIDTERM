using System.Windows.Forms;
using System.Drawing;

namespace HospitalManagementSystem
{
    partial class DoctorForm
    {
        private TextBox txtName;
        private TextBox txtSpecialization;
        private Button btnSave;

        private Label lbl1;
        private Label lbl2;

        private void InitializeComponent()
        {
            txtName = new TextBox();
            txtSpecialization = new TextBox();
            btnSave = new Button();

            lbl1 = new Label();
            lbl2 = new Label();

            lbl1.Text = "Doctor Name";
            lbl2.Text = "Specialization";

            lbl1.Location = new System.Drawing.Point(20, 20);
            txtName.Location = new System.Drawing.Point(140, 20);

            lbl2.Location = new System.Drawing.Point(20, 60);
            txtSpecialization.Location = new System.Drawing.Point(140, 60);

            btnSave.Text = "Save";
            btnSave.Location = new System.Drawing.Point(140, 100);
            btnSave.Click += btnSave_Click;

            Controls.Add(lbl1);
            Controls.Add(lbl2);
            Controls.Add(txtName);
            Controls.Add(txtSpecialization);
            Controls.Add(btnSave);

            Text = "Doctor Form";
            ClientSize = new System.Drawing.Size(350, 200);
        }
    }
}