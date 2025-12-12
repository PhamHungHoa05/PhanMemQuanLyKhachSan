using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhanMemQuanLyKhachSan.All_User_Control
{
    public partial class UC_CustomerDetails : UserControl
    {
        function fn = new function();
        String query;

        // Khai báo đối tượng PrintDocument
        private PrintDocument printDoc = new PrintDocument();

        // Biến để lưu trữ dữ liệu của hóa đơn cần in (từ dòng được chọn)
        private DataRow invoiceData;

        // Biến để quản lý vị trí y khi vẽ nội dung
        private int yPos;

        public UC_CustomerDetails()
        {
            InitializeComponent();

            guna2Button1.Visible = false;

            printDoc.PrintPage += new PrintPageEventHandler(this.PrintDocument_PrintPage);
        }

        private void txtSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            guna2Button1.Visible = false;
            if (txtSearchBy.SelectedIndex == 0)
            {
                query = "select customer.cid, customer.cname, customer.mobile, customer.nationality, customer.gender, customer.dob, customer.idproof, customer.address, customer.checkin, rooms.roomNo, rooms.roomType, rooms.bed, rooms.price from customer inner join rooms on customer.roomid = rooms.roomid";
                getRecord(query);
            } 
            else if (txtSearchBy.SelectedIndex == 1)
            {
                query = "select customer.cid, customer.cname, customer.mobile, customer.nationality, customer.gender, customer.dob, customer.idproof, customer.address, customer.checkin, rooms.roomNo, rooms.roomType, rooms.bed, rooms.price from customer inner join rooms on customer.roomid = rooms.roomid where checkout is null";
                getRecord(query);
            }
            else if (txtSearchBy.SelectedIndex == 2)
            {
                query = "select customer.cid, customer.cname, customer.mobile, customer.nationality, customer.gender, customer.dob, customer.idproof, customer.address, customer.checkin, rooms.roomNo, rooms.roomType, rooms.bed, rooms.price from customer inner join rooms on customer.roomid = rooms.roomid where checkout is not null";
                getRecord(query);
                guna2Button1.Visible = true;
            }
        }
        private void getRecord(String query)
        {
            DataSet ds = fn.getData(query);
            guna2DataGridView1.DataSource = ds.Tables[0];
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                // 1. Lấy dòng được chọn và ID Khách hàng
                DataGridViewRow selectedRow = guna2DataGridView1.SelectedRows[0];

                // Giả sử cột 'cid' là cột đầu tiên (chỉ mục 0)
                // Lấy giá trị ID của khách hàng từ dòng được chọn
                object customerIDObject = selectedRow.Cells[0].Value;

                // 2. Ép kiểu DataSource về DataTable
                DataTable dt = (DataTable)guna2DataGridView1.DataSource;

                // **SỬA LỖI Ở ĐÂY: Dùng LINQ để tìm DataRow chính xác bằng ID**
                try
                {
                    int customerID = Convert.ToInt32(customerIDObject);

                    // Tìm DataRow gốc dựa trên ID khách hàng. 
                    // Cần có using System.Linq; ở đầu file.
                    invoiceData = dt.AsEnumerable()
                                    .FirstOrDefault(row => row.Field<int>("cid") == customerID);

                    if (invoiceData == null)
                    {
                        MessageBox.Show("No matching invoice data found.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while searching for customer ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. Khởi tạo và hiển thị hộp thoại in
                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDoc;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDoc.Print();
                }
            }
            else
            {
                MessageBox.Show("Please select a customer who has checked out to print the invoice.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            // Định nghĩa Font và Cọ vẽ
            Font fontHeader = new Font("Arial", 18, FontStyle.Bold);
            Font fontTitle = new Font("Arial", 12, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 10, FontStyle.Regular);
            SolidBrush blackBrush = new SolidBrush(Color.Black);

            // Vị trí cố định
            int xLeft = 50;
            int xMiddle = 300; // Cột giữa để chia đôi thông tin
            int xValueOffset = 150; // Khoảng cách từ Title đến Value
            yPos = 50;

            // Kích thước trang
            int pageWidth = e.PageBounds.Width;

            // ----------------------------------------------------
            // PHẦN 1: TIÊU ĐỀ HÓA ĐƠN
            // ----------------------------------------------------
            string headerText = "HOTEL BILL";
            SizeF stringSize = g.MeasureString(headerText, fontHeader);
            float centerPos = (pageWidth - stringSize.Width) / 2;
            g.DrawString(headerText, fontHeader, blackBrush, centerPos, yPos);

            yPos += (int)stringSize.Height + 20;

            // Đường kẻ phân cách
            g.DrawLine(Pens.Black, xLeft, yPos, pageWidth - xLeft, yPos);
            yPos += 15;

            // ----------------------------------------------------
            // PHẦN 2: THÔNG TIN KHÁCH HÀNG (Cột Trái)
            // ----------------------------------------------------
            if (invoiceData != null)
            {
                // 1. CID (Mã khách hàng)
                g.DrawString("CID:", fontTitle, blackBrush, xLeft, yPos);
                g.DrawString(invoiceData["cid"].ToString(), fontNormal, blackBrush, xLeft + xValueOffset, yPos);
                yPos += 20;

                // 2. Họ Tên
                g.DrawString("Name:", fontTitle, blackBrush, xLeft, yPos);
                g.DrawString(invoiceData["cname"].ToString(), fontNormal, blackBrush, xLeft + xValueOffset, yPos);
                yPos += 20;

                // 3. Ngày sinh (DOB)
                g.DrawString("Date of birth:", fontTitle, blackBrush, xLeft, yPos);
                g.DrawString(invoiceData["dob"].ToString(), fontNormal, blackBrush, xLeft + xValueOffset, yPos);
                yPos += 20;

                // 4. Giới tính
                g.DrawString("Gender", fontTitle, blackBrush, xLeft, yPos);
                g.DrawString(invoiceData["gender"].ToString(), fontNormal, blackBrush, xLeft + xValueOffset, yPos);
                yPos += 20;

                // 5. SĐT
                g.DrawString("Mobile:", fontTitle, blackBrush, xLeft, yPos);
                g.DrawString(invoiceData["mobile"].ToString(), fontNormal, blackBrush, xLeft + xValueOffset, yPos);
                yPos += 30; // Khoảng cách lớn hơn trước phần phòng

                // ----------------------------------------------------
                // PHẦN 3: THÔNG TIN PHÒNG & CHECK IN (Cột Phải)
                // ----------------------------------------------------
                int tempYPos = yPos - 110; // Đặt Y về vị trí bắt đầu của cột 2

                // 1. Số phòng
                g.DrawString("Room:", fontTitle, blackBrush, xMiddle, tempYPos);
                g.DrawString(invoiceData["roomNo"].ToString(), fontNormal, blackBrush, xMiddle + xValueOffset, tempYPos);
                tempYPos += 20;

                // 2. Loại phòng & Giường
                string roomDetails = $"{invoiceData["roomType"].ToString()} / {invoiceData["bed"].ToString()}";
                g.DrawString("Detail:", fontTitle, blackBrush, xMiddle, tempYPos);
                g.DrawString(roomDetails, fontNormal, blackBrush, xMiddle + xValueOffset, tempYPos);
                tempYPos += 20;

                // 3. Giấy tờ tùy thân (ID Proof)
                g.DrawString("ID:", fontTitle, blackBrush, xMiddle, tempYPos);
                g.DrawString(invoiceData["idproof"].ToString(), fontNormal, blackBrush, xMiddle + xValueOffset, tempYPos);
                tempYPos += 20;

                // 4. Ngày Check In (Đã sửa lỗi ép kiểu)
                g.DrawString("Check In:", fontTitle, blackBrush, xMiddle, tempYPos);

                object checkInValue = invoiceData["checkin"];
                string checkInDisplay = "N/A";

                if (checkInValue != DBNull.Value)
                {
                    DateTime checkIn = Convert.ToDateTime(checkInValue);
                    checkInDisplay = checkIn.ToShortDateString();
                }
                g.DrawString(checkInDisplay, fontNormal, blackBrush, xMiddle + xValueOffset, tempYPos);
                tempYPos += 20;

                // 5. Địa chỉ
                g.DrawString("Address:", fontTitle, blackBrush, xMiddle, tempYPos);
                g.DrawString(invoiceData["address"].ToString(), fontNormal, blackBrush, xMiddle + xValueOffset, tempYPos);
                tempYPos += 20;


                // ----------------------------------------------------
                // PHẦN 4: TỔNG TIỀN (Phần Dưới)
                // ----------------------------------------------------
                // Đặt yPos xuống dưới cả hai cột
                yPos = Math.Max(yPos, tempYPos);
                yPos += 20;

                g.DrawLine(Pens.Black, xLeft, yPos, pageWidth - xLeft, yPos);
                yPos += 15;

                // Giá phòng
                string price = invoiceData["price"].ToString();
                int totalXPos = pageWidth - 200;

                g.DrawString("Total amount:", fontTitle, blackBrush, totalXPos, yPos);
                g.DrawString(price + " VNĐ", fontHeader, blackBrush, totalXPos + 10, yPos + 25);
                yPos += 70;
            }

            // ----------------------------------------------------
            // PHẦN 5: CHỮ KÝ
            // ----------------------------------------------------
            g.DrawString("Thank you very much (^-^)!!!", fontNormal, blackBrush, centerPos, yPos);

            e.HasMorePages = false;
        }
    }
}
