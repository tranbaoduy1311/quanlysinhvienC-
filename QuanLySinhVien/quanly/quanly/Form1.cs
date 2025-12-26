using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Linq;
using System.Collections.Generic;

namespace quanly
{
    #region 1. ĐỐI TƯỢNG DỮ LIỆU (Models)
    public class Student
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string Lop { get; set; }
        public string GioiTinh { get; set; }
        public string Khoa { get; set; }
    }

    public class Subject
    {
        public string MaMon { get; set; }
        public string TenMon { get; set; }
        public int SoTinChi { get; set; }
        public override string ToString() => TenMon;
    }

    public class Faculty
    {
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
        public override string ToString() => TenKhoa;
    }

    public class Classroom
    {
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public string Khoa { get; set; }
        public override string ToString() => TenLop;
    }

    public class Grade
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string TenMon { get; set; }
        public double Diem { get; set; }
    }
    #endregion

    public partial class Form1 : Form
    {
        #region Biến Giao Diện & Dữ Liệu
        Panel panelSidebar, panelHeader, panelContent;
        Label lblTitle;
        Color primaryColor = Color.FromArgb(31, 30, 68);
        Color secondaryColor = Color.FromArgb(240, 242, 245);

        BindingList<Student> listSinhVien = new BindingList<Student>();
        BindingList<Subject> listMonHoc = new BindingList<Subject>();
        BindingList<Faculty> listKhoa = new BindingList<Faculty>();
        BindingList<Classroom> listLop = new BindingList<Classroom>();
        BindingList<Grade> listDiem = new BindingList<Grade>();

        DataGridView dgvMain;
        #endregion

        public Form1()
        {
            this.Size = new Size(1150, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Quản Lý Trường Học";
            this.Font = new Font("Segoe UI", 10);

            KhoiTaoDuLieuMau();
            InitializeCustomComponents();
            ShowStudentManagement();
        }

        private void KhoiTaoDuLieuMau()
        {
            listKhoa.Add(new Faculty { MaKhoa = "IT", TenKhoa = "Công nghệ thông tin" });
            listKhoa.Add(new Faculty { MaKhoa = "KT", TenKhoa = "Kinh tế" });
            listLop.Add(new Classroom { MaLop = "CNTT01", TenLop = "Lớp CNTT Khóa 1", Khoa = "Công nghệ thông tin" });
            listSinhVien.Add(new Student { MaSV = "SV01", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2003, 10, 20), Lop = "Lớp CNTT Khóa 1", GioiTinh = "Nam", Khoa = "Công nghệ thông tin" });
            listMonHoc.Add(new Subject { MaMon = "CS01", TenMon = "Lập trình C#", SoTinChi = 3 });
            listDiem.Add(new Grade { MaSV = "SV01", HoTen = "Nguyễn Văn An", TenMon = "Lập trình C#", Diem = 8.5 });
        }

        private void InitializeCustomComponents()
        {
            panelSidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = primaryColor };
            this.Controls.Add(panelSidebar);

            Label lblLogo = new Label { Text = "🏫 SCHOOL ERP", Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.White, Height = 80, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top };
            panelSidebar.Controls.Add(lblLogo);

            AddMenuButton("👤 Quản lý Sinh viên", 80, (s, e) => ShowStudentManagement());
            AddMenuButton("📚 Quản lý Môn học", 135, (s, e) => ShowSubjectManagement());
            AddMenuButton("🏢 Quản lý Khoa", 190, (s, e) => ShowFacultyManagement());
            AddMenuButton("🏫 Quản lý Lớp học", 245, (s, e) => ShowClassManagement());
            AddMenuButton("💯 Quản lý Điểm", 300, (s, e) => ShowGradeManagement());

            panelHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
            this.Controls.Add(panelHeader);
            lblTitle = new Label { Text = "QUẢN LÝ", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = primaryColor, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(25, 0, 0, 0), Dock = DockStyle.Fill };
            panelHeader.Controls.Add(lblTitle);

            panelContent = new Panel { Dock = DockStyle.Fill, BackColor = secondaryColor, Padding = new Padding(20) };
            this.Controls.Add(panelContent);
            panelContent.BringToFront();
        }

        // ================= 1. QUẢN LÝ SINH VIÊN =================
        private void ShowStudentManagement()
        {
            panelContent.Controls.Clear();
            lblTitle.Text = "DANH SÁCH SINH VIÊN";

            Panel card = CreateCard(920, 220);
            TextBox tMa = CreateInput(card, "Mã SV:", 20, 20);
            TextBox tTen = CreateInput(card, "Họ Tên:", 20, 300);
            DateTimePicker dNS = CreateDatePicker(card, "Ngày sinh:", 65, 20);
            ComboBox cbLop = CreateComboBox(card, "Lớp:", 65, 300, listLop, "TenLop");
            ComboBox cbK = CreateComboBox(card, "Khoa:", 110, 300, listKhoa, "TenKhoa");

            RadioButton rbNam = new RadioButton { Text = "Nam", Location = new Point(110, 110), Checked = true, AutoSize = true };
            RadioButton rbNu = new RadioButton { Text = "Nữ", Location = new Point(180, 110), AutoSize = true };
            card.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(20, 112), AutoSize = true });
            card.Controls.AddRange(new Control[] { rbNam, rbNu });

            Button btnAdd = CreateActionButton("➕ Thêm", Color.ForestGreen, 750, 20);
            btnAdd.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(tMa.Text)) return;
                listSinhVien.Add(new Student { MaSV = tMa.Text, HoTen = tTen.Text, NgaySinh = dNS.Value, Lop = cbLop.Text, GioiTinh = rbNam.Checked ? "Nam" : "Nữ", Khoa = cbK.Text });
            };

            Button btnEdit = CreateActionButton("📝 Sửa", Color.Orange, 750, 70);
            btnEdit.Click += (s, e) => {
                var item = listSinhVien.FirstOrDefault(x => x.MaSV == tMa.Text);
                if (item != null)
                {
                    item.HoTen = tTen.Text; item.NgaySinh = dNS.Value; item.Lop = cbLop.Text;
                    item.GioiTinh = rbNam.Checked ? "Nam" : "Nữ"; item.Khoa = cbK.Text;
                    listSinhVien.ResetBindings();
                }
            };

            Button btnDel = CreateActionButton("🗑️ Xóa", Color.Crimson, 750, 120);
            btnDel.Click += (s, e) => { if (dgvMain.CurrentRow != null) listSinhVien.RemoveAt(dgvMain.CurrentRow.Index); };

            card.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel });
            dgvMain = CreateDataGridView(20, 240, 920, 380);
            dgvMain.DataSource = listSinhVien;
            dgvMain.CellClick += (s, e) => {
                if (dgvMain.CurrentRow != null)
                {
                    var sv = (Student)dgvMain.CurrentRow.DataBoundItem;
                    tMa.Text = sv.MaSV; tTen.Text = sv.HoTen; dNS.Value = sv.NgaySinh;
                    cbLop.Text = sv.Lop; cbK.Text = sv.Khoa;
                    if (sv.GioiTinh == "Nam") rbNam.Checked = true; else rbNu.Checked = true;
                }
            };
            panelContent.Controls.Add(card); panelContent.Controls.Add(dgvMain);
        }

        // ================= 2. QUẢN LÝ MÔN HỌC =================
        private void ShowSubjectManagement()
        {
            panelContent.Controls.Clear();
            lblTitle.Text = "DANH SÁCH MÔN HỌC";
            Panel card = CreateCard(920, 180);
            TextBox tMa = CreateInput(card, "Mã Môn:", 25, 20);
            TextBox tTen = CreateInput(card, "Tên Môn:", 25, 320);
            NumericUpDown nTC = new NumericUpDown { Location = new Point(120, 78), Width = 180, Minimum = 1, Maximum = 10 };
            card.Controls.Add(new Label { Text = "Số Tín Chỉ:", Location = new Point(20, 80), AutoSize = true });
            card.Controls.Add(nTC);

            Button btnAdd = CreateActionButton("➕ Thêm", Color.SteelBlue, 750, 20);
            btnAdd.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(tMa.Text)) return;
                listMonHoc.Add(new Subject { MaMon = tMa.Text, TenMon = tTen.Text, SoTinChi = (int)nTC.Value });
            };

            Button btnEdit = CreateActionButton("📝 Sửa", Color.Orange, 750, 70);
            btnEdit.Click += (s, e) => {
                var item = listMonHoc.FirstOrDefault(x => x.MaMon == tMa.Text);
                if (item != null) { item.TenMon = tTen.Text; item.SoTinChi = (int)nTC.Value; listMonHoc.ResetBindings(); }
            };

            Button btnDel = CreateActionButton("🗑️ Xóa", Color.Crimson, 750, 120);
            btnDel.Click += (s, e) => { if (dgvMain.CurrentRow != null) listMonHoc.RemoveAt(dgvMain.CurrentRow.Index); };

            card.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel });
            dgvMain = CreateDataGridView(20, 200, 920, 420);
            dgvMain.DataSource = listMonHoc;
            dgvMain.CellClick += (s, e) => {
                if (dgvMain.CurrentRow != null)
                {
                    var mh = (Subject)dgvMain.CurrentRow.DataBoundItem;
                    tMa.Text = mh.MaMon; tTen.Text = mh.TenMon; nTC.Value = mh.SoTinChi;
                }
            };
            panelContent.Controls.Add(card); panelContent.Controls.Add(dgvMain);
        }

        // ================= 3. QUẢN LÝ KHOA =================
        private void ShowFacultyManagement()
        {
            panelContent.Controls.Clear();
            lblTitle.Text = "DANH SÁCH KHOA";
            Panel card = CreateCard(920, 150);
            TextBox tMa = CreateInput(card, "Mã Khoa:", 30, 20);
            TextBox tTen = CreateInput(card, "Tên Khoa:", 30, 320);

            Button btnAdd = CreateActionButton("➕ Thêm", Color.Teal, 750, 20);
            btnAdd.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(tMa.Text)) return;
                listKhoa.Add(new Faculty { MaKhoa = tMa.Text, TenKhoa = tTen.Text });
            };

            Button btnEdit = CreateActionButton("📝 Sửa", Color.Orange, 750, 65);
            btnEdit.Click += (s, e) => {
                var item = listKhoa.FirstOrDefault(x => x.MaKhoa == tMa.Text);
                if (item != null) { item.TenKhoa = tTen.Text; listKhoa.ResetBindings(); }
            };

            Button btnDel = CreateActionButton("🗑️ Xóa", Color.Crimson, 750, 110);
            btnDel.Click += (s, e) => { if (dgvMain.CurrentRow != null) listKhoa.RemoveAt(dgvMain.CurrentRow.Index); };

            card.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel });
            dgvMain = CreateDataGridView(20, 170, 920, 450);
            dgvMain.DataSource = listKhoa;
            dgvMain.CellClick += (s, e) => {
                if (dgvMain.CurrentRow != null)
                {
                    var k = (Faculty)dgvMain.CurrentRow.DataBoundItem;
                    tMa.Text = k.MaKhoa; tTen.Text = k.TenKhoa;
                }
            };
            panelContent.Controls.Add(card); panelContent.Controls.Add(dgvMain);
        }

        // ================= 4. QUẢN LÝ LỚP HỌC =================
        private void ShowClassManagement()
        {
            panelContent.Controls.Clear();
            lblTitle.Text = "QUẢN LÝ LỚP HỌC";
            Panel card = CreateCard(920, 150);
            TextBox tMa = CreateInput(card, "Mã Lớp:", 30, 20);
            TextBox tTen = CreateInput(card, "Tên Lớp:", 30, 320);
            ComboBox cbK = CreateComboBox(card, "Khoa:", 80, 20, listKhoa, "TenKhoa");

            Button btnAdd = CreateActionButton("➕ Thêm", Color.Indigo, 750, 20);
            btnAdd.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(tMa.Text)) return;
                listLop.Add(new Classroom { MaLop = tMa.Text, TenLop = tTen.Text, Khoa = cbK.Text });
            };

            Button btnEdit = CreateActionButton("📝 Sửa", Color.Orange, 750, 65);
            btnEdit.Click += (s, e) => {
                var item = listLop.FirstOrDefault(x => x.MaLop == tMa.Text);
                if (item != null) { item.TenLop = tTen.Text; item.Khoa = cbK.Text; listLop.ResetBindings(); }
            };

            Button btnDel = CreateActionButton("🗑️ Xóa", Color.Crimson, 750, 110);
            btnDel.Click += (s, e) => { if (dgvMain.CurrentRow != null) listLop.RemoveAt(dgvMain.CurrentRow.Index); };

            card.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDel });
            dgvMain = CreateDataGridView(20, 170, 920, 450);
            dgvMain.DataSource = listLop;
            dgvMain.CellClick += (s, e) => {
                if (dgvMain.CurrentRow != null)
                {
                    var l = (Classroom)dgvMain.CurrentRow.DataBoundItem;
                    tMa.Text = l.MaLop; tTen.Text = l.TenLop; cbK.Text = l.Khoa;
                }
            };
            panelContent.Controls.Add(card); panelContent.Controls.Add(dgvMain);
        }

        // ================= 5. QUẢN LÝ ĐIỂM =================
        private void ShowGradeManagement()
        {
            panelContent.Controls.Clear();
            lblTitle.Text = "QUẢN LÝ ĐIỂM SINH VIÊN";
            Panel card = CreateCard(920, 180);
            ComboBox cbSV = CreateComboBox(card, "Sinh viên:", 25, 20, listSinhVien, "HoTen");
            ComboBox cbMon = CreateComboBox(card, "Môn học:", 25, 330, listMonHoc, "TenMon");
            NumericUpDown nDiem = new NumericUpDown { Location = new Point(110, 75), Width = 180, DecimalPlaces = 1, Minimum = 0, Maximum = 10, Increment = 0.5m };
            card.Controls.Add(new Label { Text = "Điểm số:", Location = new Point(20, 78), AutoSize = true });
            card.Controls.Add(nDiem);

            Button btnAdd = CreateActionButton("💾 Lưu", Color.DarkSlateBlue, 750, 20);
            btnAdd.Click += (s, e) => {
                if (cbSV.SelectedItem == null || cbMon.SelectedItem == null) return;
                var sv = (Student)cbSV.SelectedItem;
                var mon = (Subject)cbMon.SelectedItem;
                var existing = listDiem.FirstOrDefault(x => x.MaSV == sv.MaSV && x.TenMon == mon.TenMon);
                if (existing != null) { existing.Diem = (double)nDiem.Value; listDiem.ResetBindings(); }
                else { listDiem.Add(new Grade { MaSV = sv.MaSV, HoTen = sv.HoTen, TenMon = mon.TenMon, Diem = (double)nDiem.Value }); }
            };

            Button btnDel = CreateActionButton("🗑️ Xóa", Color.Crimson, 750, 70);
            btnDel.Click += (s, e) => { if (dgvMain.CurrentRow != null) listDiem.RemoveAt(dgvMain.CurrentRow.Index); };

            card.Controls.AddRange(new Control[] { btnAdd, btnDel });
            dgvMain = CreateDataGridView(20, 200, 920, 420);
            dgvMain.DataSource = listDiem;
            dgvMain.CellClick += (s, e) => {
                if (dgvMain.CurrentRow != null)
                {
                    var g = (Grade)dgvMain.CurrentRow.DataBoundItem;
                    cbSV.Text = g.HoTen; cbMon.Text = g.TenMon; nDiem.Value = (decimal)g.Diem;
                }
            };
            panelContent.Controls.Add(card); panelContent.Controls.Add(dgvMain);
        }

        // ================= HÀM HỖ TRỢ UI =================
        private Panel CreateCard(int w, int h)
        {
            Panel p = new Panel { BackColor = Color.White, Location = new Point(20, 10), Size = new Size(w, h) };
            p.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, p.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);
            return p;
        }

        private TextBox CreateInput(Control p, string lbl, int t, int l)
        {
            p.Controls.Add(new Label { Text = lbl, Location = new Point(l, t + 5), AutoSize = true, ForeColor = Color.DimGray });
            TextBox txt = new TextBox { Location = new Point(l + 90, t), Width = 180, BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(txt); return txt;
        }

        private ComboBox CreateComboBox(Control p, string lbl, int t, int l, object dataSource, string displayMember)
        {
            p.Controls.Add(new Label { Text = lbl, Location = new Point(l, t + 5), AutoSize = true, ForeColor = Color.DimGray });
            ComboBox cb = new ComboBox { Location = new Point(l + 90, t), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = dataSource, DisplayMember = displayMember };
            p.Controls.Add(cb); return cb;
        }

        private DateTimePicker CreateDatePicker(Control p, string lbl, int t, int l)
        {
            p.Controls.Add(new Label { Text = lbl, Location = new Point(l, t + 5), AutoSize = true, ForeColor = Color.DimGray });
            DateTimePicker dtp = new DateTimePicker { Location = new Point(l + 90, t), Width = 180, Format = DateTimePickerFormat.Short };
            p.Controls.Add(dtp); return dtp;
        }

        private Button CreateActionButton(string txt, Color c, int l, int t)
        {
            return new Button { Text = txt, Size = new Size(130, 40), Location = new Point(l, t), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
        }

        private DataGridView CreateDataGridView(int x, int y, int w, int h)
        {
            var dgv = new DataGridView { Location = new Point(x, y), Size = new Size(w, h), BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, ReadOnly = true, RowHeadersVisible = false, RowTemplate = { Height = 35 } };
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = primaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            return dgv;
        }

        private void AddMenuButton(string text, int top, EventHandler onClick)
        {
            Button btn = new Button { Text = "  " + text, TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Size = new Size(230, 50), Location = new Point(0, top), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(45, 45, 100);
            btn.MouseLeave += (s, e) => btn.BackColor = primaryColor;
            btn.Click += onClick;
            panelSidebar.Controls.Add(btn);
        }
    }
}