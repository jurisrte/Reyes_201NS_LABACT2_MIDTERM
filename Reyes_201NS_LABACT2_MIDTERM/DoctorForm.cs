using System;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class DoctorForm : Form
    {
        public DoctorForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Doctor name is required");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSpecialization.Text))
            {
                MessageBox.Show("Specialization is required");
                return;
            }

            MessageBox.Show("Doctor saved successfully");
        }
    }
}