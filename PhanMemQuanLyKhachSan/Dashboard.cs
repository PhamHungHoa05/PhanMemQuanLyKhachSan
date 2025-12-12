using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhanMemQuanLyKhachSan
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dashboard_Load(object sender, EventArgs e)
        {
            uC_AddRoom2.Visible = false;
            uC_CustomerRes1.Visible = false;
            uC_CheckOut1.Visible = false;
            uC_CustomerDetails1.Visible = false;
            uC_Employee1.Visible = false;
            btnAddroom.PerformClick();
        }

        private void btnCustomerRes_Click(object sender, EventArgs e)
        {
            PanelMoving.Left = btnCustomerRes.Left + 115;
            uC_CustomerRes1.Visible = true;
            uC_CustomerRes1.BringToFront();
        }

        private void btnAddroom_Click(object sender, EventArgs e)
        {
            PanelMoving.Left = btnAddroom.Left + 90;
            uC_AddRoom2.Visible = true;
            uC_AddRoom2.BringToFront();
        }



        private void uC_AddRoom1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            PanelMoving.Left = btnCheckout.Left + 90;
            uC_CheckOut1.Visible = true;
            uC_CheckOut1.BringToFront() ;
        }

        private void btnCustomerdetail_Click(object sender, EventArgs e)
        {
            PanelMoving.Left = btnCustomerdetail.Left + 110;
            uC_CustomerDetails1.Visible = true;
            uC_CustomerDetails1.BringToFront();
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            PanelMoving.Left = btnEmployee.Left + 100;
            uC_Employee1.Visible = true;
            uC_Employee1.BringToFront();
        }

        private void uC_Employee1_Load(object sender, EventArgs e)
        {

        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            // Tìm đối tượng Form cha (Form/Dashboard) đang chứa UserControl này
            Form parentForm = this.FindForm();

            // Kiểm tra xem Form cha có tồn tại không
            if (parentForm != null)
            {
                // Đặt trạng thái của Form cha thành thu nhỏ (Minimized)
                parentForm.WindowState = FormWindowState.Minimized;
            }
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to logout?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                Form1 form = new Form1();
                this.Hide();
                form.Show();
            }
            else
            {
            }
}
    }
}