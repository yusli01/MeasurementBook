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
    public partial class Form1 : Form
    {
        public static Customer model = new Customer();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            model = new Customer();
            GetInput();
            Save();
            Clear();
            PopulateGrid();
            MessageBox.Show("Saved Successfully");
        }
        private void GetInput()
        {
            model.FirstName = txtFirstName.Text.Trim();
            model.LastName = txtLastName.Text.Trim();
            model.PhoneNumber = txtPhoneNumber.Text.Trim();
            model.Address = txtAddress.Text.Trim();
        }
        private void Save()
        {
            using (var ctx = new AppDbContext())
            {
                if (model.Id == 0)
                {
                    ctx.Customers.Add(model);
                }
                else
                {
                    ctx.Entry(model).State = EntityState.Modified;
                }
                ctx.SaveChanges();
            }
        }
        private void Clear()
        {
            txtFirstName.Text = txtLastName.Text = txtPhoneNumber.Text = txtAddress.Text = "";
        }
        private void PopulateGrid()
        {
            dgvCustomer.AutoGenerateColumns = false;
            using (var ctx = new AppDbContext())
            {
                dgvCustomer.DataSource = ctx.Customers.ToList<Customer>();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            GetInput();
            Save();
            Clear();
            PopulateGrid();
            MessageBox.Show("Updated.");
        }

        private void dgvCustomer_DoubleClick(object sender, EventArgs e)
        {
            if (dgvCustomer.CurrentRow.Index != -1)
            {
                model.Id = Convert.ToInt32(dgvCustomer.CurrentRow.Cells["Id"].Value);

                using (var ctx = new AppDbContext())
                {
                    model = ctx.Customers.Where(x => x.Id == model.Id).FirstOrDefault();
                    txtFirstName.Text = model.FirstName;
                    txtLastName.Text = model.LastName;
                    txtPhoneNumber.Text = model.PhoneNumber;
                    txtAddress.Text = model.Address;
                }
                btnDelete.Enabled = true;
                btnTakeMeasurement.Enabled = true;
                btnShowMeasurement.Enabled = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Clear();
            PopulateGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete user datails?", "Delete Confirmation",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Delete();
                Clear();
                PopulateGrid();
                MessageBox.Show("Deleted.");
            }
        }
        private void Delete()
        {
            using (var ctx = new AppDbContext())
            {
                var entry = ctx.Entry(model);
                if (entry.State == EntityState.Detached)
                    ctx.Customers.Attach(model);
                ctx.Customers.Remove(model);
                ctx.SaveChanges();
            }
        }

        private void btnTakeMeasurement_Click(object sender, EventArgs e)
        {
            model.Id = Convert.ToInt32(dgvCustomer.CurrentRow.Cells["Id"].Value);

            using(var ctx = new AppDbContext())
            {
                model = ctx.Customers.Where(x => x.Id == model.Id).FirstOrDefault();
            }
            Measurement.customer = model;
            Measurement ms = new Measurement();
            ms.Show();
        }

        private void btnShowMeasurement_Click(object sender, EventArgs e)
        {
            model.Id = Convert.ToInt32(dgvCustomer.CurrentRow.Cells["Id"].Value);

            using (var ctx = new AppDbContext())
            {
                model = ctx.Customers.Where(x => x.Id == model.Id).FirstOrDefault();
            }
            View.customer = model;
            View vw = new View();
            vw.Show();
        }
    }
}
