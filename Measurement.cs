using MeasurementBook.Data;
using MeasurementBook.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MeasurementBook
{
    public partial class Measurement : Form
    {
        public static Customer customer { get; set; }
        public Measurement()
        {
            InitializeComponent();
        }
        //public Measurement(Customer obj)
        //{
        //    InitializeComponent();
        //    customer = obj;
        //}

        private void Measurement_Load(object sender, EventArgs e)
        {
            lblCustomerName.Text = customer.FirstName + " " + customer.LastName;
        }

        private void btnSaveMeasurement_Click(object sender, EventArgs e)
        {
            using (var ctx = new AppDbContext())
            {
                customer.Length = txtLength.Text.Trim();
                customer.Burst = txtBurst.Text.Trim();
                customer.UppBurst = txtUppBurst.Text.Trim();
                customer.RUppBurst = txtRUppBurst.Text.Trim();
                customer.BurstPoint = txtBurstPoint.Text.Trim();
                customer.UndBurst = txtUndBurst.Text.Trim();
                customer.RUndBurst = txtRUndBurst.Text.Trim();
                customer.Waist = txtWaist.Text.Trim();
                customer.Shoulder = txtShoulder.Text.Trim();
                customer.Hip = txtHip.Text.Trim();
                customer.QuataLength = txtQuataLength.Text.Trim();
                customer.HalfLength = txtHalfLength.Text.Trim();
                customer.Sleeve = txtSleeve.Text.Trim();
                customer.RSleeve = txtRSleeve.Text.Trim();
                customer.Neck = txtNeck.Text.Trim();

                ctx.Entry(customer).State = EntityState.Modified;
                ctx.SaveChanges();
            }
            MessageBox.Show("Saved successfully!");
        }
    }
}
