using Reyes_201NS_LABACT2_MIDTERM;
using System;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();

            newPatientToolStripMenuItem.Click += (s, e) => OpenChild<PatientForm>();
            newDoctorToolStripMenuItem.Click += (s, e) => OpenChild<DoctorForm>();
            newBillingToolStripMenuItem.Click += (s, e) => OpenChild<BillingForm>();
            exitToolStripMenuItem.Click += (s, e) => Application.Exit();

            cascadeToolStripMenuItem.Click += (s, e) => LayoutMdi(MdiLayout.Cascade);
            tileHorizontalToolStripMenuItem.Click += (s, e) => LayoutMdi(MdiLayout.TileHorizontal);
            tileVerticalToolStripMenuItem.Click += (s, e) => LayoutMdi(MdiLayout.TileVertical);

            btnPatient.Click += (s, e) => OpenChild<PatientForm>();
            btnDoctor.Click += (s, e) => OpenChild<DoctorForm>();
            btnBilling.Click += (s, e) => OpenChild<BillingForm>();
            btnArrange.Click += (s, e) => LayoutMdi(MdiLayout.Cascade);
        }

        private void OpenChild<T>() where T : Form, new()
        {
            var existingForm = this.MdiChildren.OfType<T>().FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.BringToFront();
                existingForm.Focus();
                return;
            }

            T form = new T();
            form.MdiParent = this;
            form.Show();
        }

        private void HospitalDashboard_Load(object sender, EventArgs e)
        {
        }
    }
}