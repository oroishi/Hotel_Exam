using Hotel_Exam.Data;
using Hotel_Exam.Models;
using Hotel_Exam.BusinessLogic;

namespace Hotel_Exam
{
    public partial class BookingForm : Form
    {
        private Booking _booking;
        private DatabaseManager _dbManager;
        private bool _isEditMode;
        private PriceCalculator _priceCalculator;

        private ComboBox cmbRoom;
        private DateTimePicker dtpCheckIn;
        private DateTimePicker dtpCheckOut;
        private TextBox txtGuestName;
        private Label lblTotalCost;
        private CheckBox chkEarlyCheckIn;
        private CheckBox chkLateCheckOut;
        private Button btnCalculate;
        private Button btnSave;
        private Button btnCancel;
        private Label lblRoom;
        private Label lblCheckIn;
        private Label lblCheckOut;
        private Label lblGuestName;

        public BookingForm(DatabaseManager dbManager, Booking booking = null)
        {
            InitializeComponent();
            _dbManager = dbManager;
            _booking = booking;
            _isEditMode = booking != null;
            _priceCalculator = new PriceCalculator();

            LoadRooms();

            if (_isEditMode)
            {
                this.Text = "Редактирование бронирования";
                var room = _dbManager.GetAllRooms().FirstOrDefault(r => r.RoomId == _booking.RoomId);
                cmbRoom.SelectedItem = room;
                dtpCheckIn.Value = _booking.CheckInDate;
                dtpCheckOut.Value = _booking.CheckOutDate;
                txtGuestName.Text = _booking.GuestName;
            }
            else
            {
                this.Text = "Добавление бронирования";
                dtpCheckIn.Value = DateTime.Now;
                dtpCheckOut.Value = DateTime.Now.AddDays(1);
            }
        }

        private void InitializeComponent()
        {
            this.cmbRoom = new ComboBox();
            this.dtpCheckIn = new DateTimePicker();
            this.dtpCheckOut = new DateTimePicker();
            this.txtGuestName = new TextBox();
            this.lblTotalCost = new Label();
            this.chkEarlyCheckIn = new CheckBox();
            this.chkLateCheckOut = new CheckBox();
            this.btnCalculate = new Button();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblRoom = new Label();
            this.lblCheckIn = new Label();
            this.lblCheckOut = new Label();
            this.lblGuestName = new Label();
            this.SuspendLayout();

            this.lblRoom.AutoSize = true;
            this.lblRoom.Location = new System.Drawing.Point(20, 20);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(42, 15);
            this.lblRoom.TabIndex = 0;
            this.lblRoom.Text = "Номер:";

            this.cmbRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRoom.FormattingEnabled = true;
            this.cmbRoom.Location = new System.Drawing.Point(140, 17);
            this.cmbRoom.Name = "cmbRoom";
            this.cmbRoom.Size = new System.Drawing.Size(250, 23);
            this.cmbRoom.TabIndex = 1;
            this.cmbRoom.DisplayMember = "Number";

            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Location = new System.Drawing.Point(20, 60);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Size = new System.Drawing.Size(78, 15);
            this.lblGuestName.TabIndex = 2;
            this.lblGuestName.Text = "Имя гостя:";

            this.txtGuestName.Location = new System.Drawing.Point(140, 57);
            this.txtGuestName.Name = "txtGuestName";
            this.txtGuestName.Size = new System.Drawing.Size(250, 23);
            this.txtGuestName.TabIndex = 3;

            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Location = new System.Drawing.Point(20, 100);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(64, 15);
            this.lblCheckIn.TabIndex = 4;
            this.lblCheckIn.Text = "Заезд:";

            this.dtpCheckIn.Location = new System.Drawing.Point(140, 97);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(250, 23);
            this.dtpCheckIn.TabIndex = 5;

            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Location = new System.Drawing.Point(20, 140);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(74, 15);
            this.lblCheckOut.TabIndex = 6;
            this.lblCheckOut.Text = "Выезд:";

            this.dtpCheckOut.Location = new System.Drawing.Point(140, 137);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(250, 23);
            this.dtpCheckOut.TabIndex = 7;

            this.chkEarlyCheckIn.AutoSize = true;
            this.chkEarlyCheckIn.Location = new System.Drawing.Point(140, 177);
            this.chkEarlyCheckIn.Name = "chkEarlyCheckIn";
            this.chkEarlyCheckIn.Size = new System.Drawing.Size(150, 19);
            this.chkEarlyCheckIn.TabIndex = 8;
            this.chkEarlyCheckIn.Text = "Ранний заезд (+500?)";
            this.chkEarlyCheckIn.UseVisualStyleBackColor = true;

            this.chkLateCheckOut.AutoSize = true;
            this.chkLateCheckOut.Location = new System.Drawing.Point(140, 202);
            this.chkLateCheckOut.Name = "chkLateCheckOut";
            this.chkLateCheckOut.Size = new System.Drawing.Size(160, 19);
            this.chkLateCheckOut.TabIndex = 9;
            this.chkLateCheckOut.Text = "Поздний выезд (+700?)";
            this.chkLateCheckOut.UseVisualStyleBackColor = true;

            this.btnCalculate.Location = new System.Drawing.Point(140, 235);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(150, 30);
            this.btnCalculate.TabIndex = 10;
            this.btnCalculate.Text = "Рассчитать стоимость";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new EventHandler(this.btnCalculate_Click);

            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalCost.Location = new System.Drawing.Point(140, 275);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(100, 21);
            this.lblTotalCost.TabIndex = 11;
            this.lblTotalCost.Text = "Итого: 0.00?";

            this.btnSave.Location = new System.Drawing.Point(140, 320);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);

            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(270, 320);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 35);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 380);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblTotalCost);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.chkLateCheckOut);
            this.Controls.Add(this.chkEarlyCheckIn);
            this.Controls.Add(this.dtpCheckOut);
            this.Controls.Add(this.lblCheckOut);
            this.Controls.Add(this.dtpCheckIn);
            this.Controls.Add(this.lblCheckIn);
            this.Controls.Add(this.txtGuestName);
            this.Controls.Add(this.lblGuestName);
            this.Controls.Add(this.cmbRoom);
            this.Controls.Add(this.lblRoom);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BookingForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Бронирование";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadRooms()
        {
            var rooms = _dbManager.GetAllRooms();
            cmbRoom.DataSource = rooms;
            cmbRoom.DisplayMember = "Number";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRoom.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите номер", "Ошибка валидации", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRoom = (Room)cmbRoom.SelectedItem;
                decimal totalCost = _priceCalculator.CalculateStayCost(
                    dtpCheckIn.Value, dtpCheckOut.Value, selectedRoom.Price);

                if (chkEarlyCheckIn.Checked)
                {
                    totalCost += _priceCalculator.EarlyCheckInFee();
                }

                if (chkLateCheckOut.Checked)
                {
                    totalCost += _priceCalculator.LateCheckOutFee();
                }

                lblTotalCost.Text = $"Итого: {totalCost:N2}?";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета стоимости: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbRoom.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите номер", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtGuestName.Text))
            {
                MessageBox.Show("Пожалуйста, введите имя гостя", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpCheckOut.Value <= dtpCheckIn.Value)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRoom = (Room)cmbRoom.SelectedItem;

                if (_isEditMode)
                {
                    _booking.RoomId = selectedRoom.RoomId;
                    _booking.CheckInDate = dtpCheckIn.Value;
                    _booking.CheckOutDate = dtpCheckOut.Value;
                    _booking.GuestName = txtGuestName.Text;
                    _dbManager.UpdateBooking(_booking);
                    MessageBox.Show("Бронирование успешно обновлено", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var booking = new Booking
                    {
                        RoomId = selectedRoom.RoomId,
                        CheckInDate = dtpCheckIn.Value,
                        CheckOutDate = dtpCheckOut.Value,
                        GuestName = txtGuestName.Text
                    };
                    _dbManager.AddBooking(booking);
                    MessageBox.Show("Бронирование успешно добавлено", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения бронирования: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
