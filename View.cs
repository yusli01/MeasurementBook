using MeasurementBook.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MeasurementBook
{
    public partial class View : Form
    {
        public static Customer customer { get; set; }
        public View()
        {
            InitializeComponent();
        }
        private void View_Load(object sender, EventArgs e)
        {
            lblCustomerName.Text = customer.FirstName + " " + customer.LastName;

            lblLength.Text = customer.Length;
            lblBurst.Text = customer.Burst;
            lblUppBurst.Text = customer.UppBurst;
            lblRUppBurst.Text = customer.RUppBurst;
            lblBurstPoint.Text = customer.BurstPoint;
            lblUndBurst.Text = customer.UndBurst;
            lblRUndBurst.Text = customer.RUndBurst;
            lblWaist.Text = customer.Waist;
            lblShoulder.Text = customer.Shoulder;
            lblHip.Text = customer.Hip;
            lblQuataLength.Text = customer.QuataLength;
            lblHalfLength.Text = customer.HalfLength;
            lblSleeve.Text = customer.Sleeve;
            lblRSleeve.Text = customer.RSleeve;
            lblNeck.Text = customer.Neck;
        }
    }
}
