namespace Hotel_Exam
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabRooms = new System.Windows.Forms.TabPage();
            this.btnDeleteRoom = new System.Windows.Forms.Button();
            this.btnEditRoom = new System.Windows.Forms.Button();
            this.btnAddRoom = new System.Windows.Forms.Button();
            this.txtSearchRoom = new System.Windows.Forms.TextBox();
            this.btnSearchRoom = new System.Windows.Forms.Button();
            this.cmbCategoryFilter = new System.Windows.Forms.ComboBox();
            this.btnFilterCategory = new System.Windows.Forms.Button();
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.tabBookings = new System.Windows.Forms.TabPage();
            this.btnDeleteBooking = new System.Windows.Forms.Button();
            this.btnEditBooking = new System.Windows.Forms.Button();
            this.btnAddBooking = new System.Windows.Forms.Button();
            this.txtSearchGuest = new System.Windows.Forms.TextBox();
            this.btnSearchBooking = new System.Windows.Forms.Button();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.tabAvailability = new System.Windows.Forms.TabPage();
            this.lblOccupancy = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.btnCheckAvailability = new System.Windows.Forms.Button();
            this.dgvAvailableRooms = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.tabBookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.tabAvailability.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableRooms)).BeginInit();
            this.SuspendLayout();

            this.tabControl1.Controls.Add(this.tabRooms);
            this.tabControl1.Controls.Add(this.tabBookings);
            this.tabControl1.Controls.Add(this.tabAvailability);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(960, 600);
            this.tabControl1.TabIndex = 0;

            this.tabRooms.Controls.Add(this.dgvRooms);
            this.tabRooms.Controls.Add(this.btnFilterCategory);
            this.tabRooms.Controls.Add(this.cmbCategoryFilter);
            this.tabRooms.Controls.Add(this.btnSearchRoom);
            this.tabRooms.Controls.Add(this.txtSearchRoom);
            this.tabRooms.Controls.Add(this.btnAddRoom);
            this.tabRooms.Controls.Add(this.btnEditRoom);
            this.tabRooms.Controls.Add(this.btnDeleteRoom);
            this.tabRooms.Location = new System.Drawing.Point(4, 24);
            this.tabRooms.Name = "tabRooms";
            this.tabRooms.Padding = new System.Windows.Forms.Padding(3);
            this.tabRooms.Size = new System.Drawing.Size(952, 572);
            this.tabRooms.TabIndex = 0;
            this.tabRooms.Text = "Номера";
            this.tabRooms.UseVisualStyleBackColor = true;

            this.dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRooms.Location = new System.Drawing.Point(6, 70);
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.Size = new System.Drawing.Size(940, 450);
            this.dgvRooms.TabIndex = 0;
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.txtSearchRoom.Location = new System.Drawing.Point(6, 15);
            this.txtSearchRoom.Name = "txtSearchRoom";
            this.txtSearchRoom.Size = new System.Drawing.Size(200, 23);
            this.txtSearchRoom.TabIndex = 1;

            this.btnSearchRoom.Location = new System.Drawing.Point(212, 15);
            this.btnSearchRoom.Name = "btnSearchRoom";
            this.btnSearchRoom.Size = new System.Drawing.Size(75, 23);
            this.btnSearchRoom.TabIndex = 2;
            this.btnSearchRoom.Text = "Поиск";
            this.btnSearchRoom.UseVisualStyleBackColor = true;
            this.btnSearchRoom.Click += new System.EventHandler(this.btnSearchRoom_Click);

            this.cmbCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoryFilter.FormattingEnabled = true;
            this.cmbCategoryFilter.Items.AddRange(new object[] { "Все", "Стандарт", "Делюкс", "Люкс", "Президентский" });
            this.cmbCategoryFilter.Location = new System.Drawing.Point(293, 15);
            this.cmbCategoryFilter.Name = "cmbCategoryFilter";
            this.cmbCategoryFilter.Size = new System.Drawing.Size(121, 23);
            this.cmbCategoryFilter.TabIndex = 3;

            this.btnFilterCategory.Location = new System.Drawing.Point(420, 15);
            this.btnFilterCategory.Name = "btnFilterCategory";
            this.btnFilterCategory.Size = new System.Drawing.Size(75, 23);
            this.btnFilterCategory.TabIndex = 4;
            this.btnFilterCategory.Text = "Фильтр";
            this.btnFilterCategory.UseVisualStyleBackColor = true;
            this.btnFilterCategory.Click += new System.EventHandler(this.btnFilterCategory_Click);

            this.btnAddRoom.Location = new System.Drawing.Point(6, 530);
            this.btnAddRoom.Name = "btnAddRoom";
            this.btnAddRoom.Size = new System.Drawing.Size(100, 30);
            this.btnAddRoom.TabIndex = 5;
            this.btnAddRoom.Text = "Добавить";
            this.btnAddRoom.UseVisualStyleBackColor = true;
            this.btnAddRoom.Click += new System.EventHandler(this.btnAddRoom_Click);

            this.btnEditRoom.Location = new System.Drawing.Point(112, 530);
            this.btnEditRoom.Name = "btnEditRoom";
            this.btnEditRoom.Size = new System.Drawing.Size(100, 30);
            this.btnEditRoom.TabIndex = 6;
            this.btnEditRoom.Text = "Изменить";
            this.btnEditRoom.UseVisualStyleBackColor = true;
            this.btnEditRoom.Click += new System.EventHandler(this.btnEditRoom_Click);

            this.btnDeleteRoom.Location = new System.Drawing.Point(218, 530);
            this.btnDeleteRoom.Name = "btnDeleteRoom";
            this.btnDeleteRoom.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteRoom.TabIndex = 7;
            this.btnDeleteRoom.Text = "Удалить";
            this.btnDeleteRoom.UseVisualStyleBackColor = true;
            this.btnDeleteRoom.Click += new System.EventHandler(this.btnDeleteRoom_Click);

            this.tabBookings.Controls.Add(this.dgvBookings);
            this.tabBookings.Controls.Add(this.btnSearchBooking);
            this.tabBookings.Controls.Add(this.txtSearchGuest);
            this.tabBookings.Controls.Add(this.btnAddBooking);
            this.tabBookings.Controls.Add(this.btnEditBooking);
            this.tabBookings.Controls.Add(this.btnDeleteBooking);
            this.tabBookings.Location = new System.Drawing.Point(4, 24);
            this.tabBookings.Name = "tabBookings";
            this.tabBookings.Padding = new System.Windows.Forms.Padding(3);
            this.tabBookings.Size = new System.Drawing.Size(952, 572);
            this.tabBookings.TabIndex = 1;
            this.tabBookings.Text = "Бронирования";
            this.tabBookings.UseVisualStyleBackColor = true;

            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.Location = new System.Drawing.Point(6, 70);
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.Size = new System.Drawing.Size(940, 450);
            this.dgvBookings.TabIndex = 0;
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.txtSearchGuest.Location = new System.Drawing.Point(6, 15);
            this.txtSearchGuest.Name = "txtSearchGuest";
            this.txtSearchGuest.Size = new System.Drawing.Size(200, 23);
            this.txtSearchGuest.TabIndex = 1;

            this.btnSearchBooking.Location = new System.Drawing.Point(212, 15);
            this.btnSearchBooking.Name = "btnSearchBooking";
            this.btnSearchBooking.Size = new System.Drawing.Size(100, 23);
            this.btnSearchBooking.TabIndex = 2;
            this.btnSearchBooking.Text = "Поиск гостя";
            this.btnSearchBooking.UseVisualStyleBackColor = true;
            this.btnSearchBooking.Click += new System.EventHandler(this.btnSearchBooking_Click);

            this.btnAddBooking.Location = new System.Drawing.Point(6, 530);
            this.btnAddBooking.Name = "btnAddBooking";
            this.btnAddBooking.Size = new System.Drawing.Size(110, 30);
            this.btnAddBooking.TabIndex = 3;
            this.btnAddBooking.Text = "Добавить";
            this.btnAddBooking.UseVisualStyleBackColor = true;
            this.btnAddBooking.Click += new System.EventHandler(this.btnAddBooking_Click);

            this.btnEditBooking.Location = new System.Drawing.Point(122, 530);
            this.btnEditBooking.Name = "btnEditBooking";
            this.btnEditBooking.Size = new System.Drawing.Size(110, 30);
            this.btnEditBooking.TabIndex = 4;
            this.btnEditBooking.Text = "Изменить";
            this.btnEditBooking.UseVisualStyleBackColor = true;
            this.btnEditBooking.Click += new System.EventHandler(this.btnEditBooking_Click);

            this.btnDeleteBooking.Location = new System.Drawing.Point(238, 530);
            this.btnDeleteBooking.Name = "btnDeleteBooking";
            this.btnDeleteBooking.Size = new System.Drawing.Size(110, 30);
            this.btnDeleteBooking.TabIndex = 5;
            this.btnDeleteBooking.Text = "Удалить";
            this.btnDeleteBooking.UseVisualStyleBackColor = true;
            this.btnDeleteBooking.Click += new System.EventHandler(this.btnDeleteBooking_Click);

            this.tabAvailability.Controls.Add(this.lblOccupancy);
            this.tabAvailability.Controls.Add(this.label2);
            this.tabAvailability.Controls.Add(this.label1);
            this.tabAvailability.Controls.Add(this.dgvAvailableRooms);
            this.tabAvailability.Controls.Add(this.btnCheckAvailability);
            this.tabAvailability.Controls.Add(this.dtpCheckOut);
            this.tabAvailability.Controls.Add(this.dtpCheckIn);
            this.tabAvailability.Location = new System.Drawing.Point(4, 24);
            this.tabAvailability.Name = "tabAvailability";
            this.tabAvailability.Size = new System.Drawing.Size(952, 572);
            this.tabAvailability.TabIndex = 2;
            this.tabAvailability.Text = "Свободные номера";
            this.tabAvailability.UseVisualStyleBackColor = true;

            this.lblOccupancy.AutoSize = true;
            this.lblOccupancy.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOccupancy.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblOccupancy.Location = new System.Drawing.Point(750, 15);
            this.lblOccupancy.Name = "lblOccupancy";
            this.lblOccupancy.Size = new System.Drawing.Size(196, 20);
            this.lblOccupancy.TabIndex = 6;
            this.lblOccupancy.Text = "Занятость: 0.00%";

            this.dtpCheckIn.Location = new System.Drawing.Point(80, 15);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(200, 23);
            this.dtpCheckIn.TabIndex = 0;

            this.dtpCheckOut.Location = new System.Drawing.Point(380, 15);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(200, 23);
            this.dtpCheckOut.TabIndex = 1;

            this.btnCheckAvailability.Location = new System.Drawing.Point(586, 15);
            this.btnCheckAvailability.Name = "btnCheckAvailability";
            this.btnCheckAvailability.Size = new System.Drawing.Size(150, 23);
            this.btnCheckAvailability.TabIndex = 2;
            this.btnCheckAvailability.Text = "Проверить";
            this.btnCheckAvailability.UseVisualStyleBackColor = true;
            this.btnCheckAvailability.Click += new System.EventHandler(this.btnCheckAvailability_Click);

            this.dgvAvailableRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAvailableRooms.Location = new System.Drawing.Point(6, 50);
            this.dgvAvailableRooms.Name = "dgvAvailableRooms";
            this.dgvAvailableRooms.Size = new System.Drawing.Size(940, 510);
            this.dgvAvailableRooms.TabIndex = 3;
            this.dgvAvailableRooms.ReadOnly = true;
            this.dgvAvailableRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "Заезд:";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(300, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 15);
            this.label2.TabIndex = 5;
            this.label2.Text = "Выезд:";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 624);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Система управления гостиницей";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabRooms.ResumeLayout(false);
            this.tabRooms.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            this.tabBookings.ResumeLayout(false);
            this.tabBookings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.tabAvailability.ResumeLayout(false);
            this.tabAvailability.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableRooms)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabRooms;
        private TabPage tabBookings;
        private TabPage tabAvailability;
        private DataGridView dgvRooms;
        private DataGridView dgvBookings;
        private DataGridView dgvAvailableRooms;
        private TextBox txtSearchRoom;
        private Button btnSearchRoom;
        private ComboBox cmbCategoryFilter;
        private Button btnFilterCategory;
        private Button btnAddRoom;
        private Button btnEditRoom;
        private Button btnDeleteRoom;
        private TextBox txtSearchGuest;
        private Button btnSearchBooking;
        private Button btnAddBooking;
        private Button btnEditBooking;
        private Button btnDeleteBooking;
        private DateTimePicker dtpCheckIn;
        private DateTimePicker dtpCheckOut;
        private Button btnCheckAvailability;
        private Label label1;
        private Label label2;
        private Label lblOccupancy;
    }
}
