using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ScheduleApp
{
    partial class MainForm
    {
        private IContainer components = null;

        private Label lblDay;
        private ComboBox cmbDay;
        private Label lblTimeSlot;
        private ComboBox cmbTimeSlot;
        private Label lblCourseName;
        private TextBox txtCourseName;
        private Label lblTeacherName;
        private TextBox txtTeacherName;
        private Button btnAdd;
        private Button btnExportExcel;
        private Button btnExportPdf;
        private DataGridView dgvSchedule;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblDay = new Label();
            this.cmbDay = new ComboBox();
            this.lblTimeSlot = new Label();
            this.cmbTimeSlot = new ComboBox();
            this.lblCourseName = new Label();
            this.txtCourseName = new TextBox();
            this.lblTeacherName = new Label();
            this.txtTeacherName = new TextBox();
            this.btnAdd = new Button();
            this.btnExportExcel = new Button();
            this.btnExportPdf = new Button();
            this.dgvSchedule = new DataGridView();

            ((ISupportInitialize)(this.dgvSchedule)).BeginInit();
            this.SuspendLayout();

            // lblDay
            this.lblDay.AutoSize = true;
            this.lblDay.Location = new Point(20, 20);
            this.lblDay.Name = "lblDay";
            this.lblDay.Size = new Size(30, 15);
            this.lblDay.Text = "วัน:";

            // cmbDay
            this.cmbDay.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDay.FormattingEnabled = true;
            this.cmbDay.Items.AddRange(new object[] { "จันทร์", "อังคาร", "พุธ", "พฤหัสบดี", "ศุกร์" });
            this.cmbDay.Location = new Point(80, 17);
            this.cmbDay.Name = "cmbDay";
            this.cmbDay.Size = new Size(150, 23);

            // lblTimeSlot
            this.lblTimeSlot.AutoSize = true;
            this.lblTimeSlot.Location = new Point(250, 20);
            this.lblTimeSlot.Name = "lblTimeSlot";
            this.lblTimeSlot.Size = new Size(60, 15);
            this.lblTimeSlot.Text = "เวลา/คาบ:";

            // cmbTimeSlot
            this.cmbTimeSlot.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTimeSlot.FormattingEnabled = true;
            this.cmbTimeSlot.Items.AddRange(new object[] {
                "08.30-09.30 (คาบ 1)",
                "09.30-10.30 (คาบ 2)",
                "10.30-11.30 (คาบ 3)",
                "12.30-13.30 (คาบ 4)",
                "13.30-14.30 (คาบ 5)",
                "14.30-15.30 (คาบ 6)"
            });
            this.cmbTimeSlot.Location = new Point(320, 17);
            this.cmbTimeSlot.Name = "cmbTimeSlot";
            this.cmbTimeSlot.Size = new Size(150, 23);

            // lblCourseName
            this.lblCourseName.AutoSize = true;
            this.lblCourseName.Location = new Point(20, 60);
            this.lblCourseName.Name = "lblCourseName";
            this.lblCourseName.Size = new Size(50, 15);
            this.lblCourseName.Text = "รายวิชา:";

            // txtCourseName
            this.txtCourseName.Location = new Point(80, 57);
            this.txtCourseName.Name = "txtCourseName";
            this.txtCourseName.Size = new Size(150, 23);

            // lblTeacherName
            this.lblTeacherName.AutoSize = true;
            this.lblTeacherName.Location = new Point(250, 60);
            this.lblTeacherName.Name = "lblTeacherName";
            this.lblTeacherName.Size = new Size(45, 15);
            this.lblTeacherName.Text = "ชื่อครู:";

            // txtTeacherName
            this.txtTeacherName.Location = new Point(320, 57);
            this.txtTeacherName.Name = "txtTeacherName";
            this.txtTeacherName.Size = new Size(150, 23);

            // btnAdd
            this.btnAdd.Location = new Point(500, 16);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(75, 64);
            this.btnAdd.Text = "เพิ่มข้อมูล";
            this.btnAdd.UseVisualStyleBackColor = true;

            // btnExportExcel
            this.btnExportExcel.Location = new Point(20, 400);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new Size(120, 30);
            this.btnExportExcel.Text = "Export to Excel";
            this.btnExportExcel.UseVisualStyleBackColor = true;

            // btnExportPdf
            this.btnExportPdf.Location = new Point(160, 400);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new Size(120, 30);
            this.btnExportPdf.Text = "Export to PDF";
            this.btnExportPdf.UseVisualStyleBackColor = true;

            // dgvSchedule
            this.dgvSchedule.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSchedule.Location = new Point(20, 100);
            this.dgvSchedule.Name = "dgvSchedule";
            this.dgvSchedule.ReadOnly = true;
            this.dgvSchedule.RowTemplate.Height = 25;
            this.dgvSchedule.Size = new Size(555, 280);

            // MainForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(600, 450);
            this.Controls.Add(this.dgvSchedule);
            this.Controls.Add(this.btnExportPdf);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtTeacherName);
            this.Controls.Add(this.lblTeacherName);
            this.Controls.Add(this.txtCourseName);
            this.Controls.Add(this.lblCourseName);
            this.Controls.Add(this.cmbTimeSlot);
            this.Controls.Add(this.lblTimeSlot);
            this.Controls.Add(this.cmbDay);
            this.Controls.Add(this.lblDay);
            this.Name = "MainForm";
            this.Text = "โปรแกรมจัดตารางเรียน";

            ((ISupportInitialize)(this.dgvSchedule)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
