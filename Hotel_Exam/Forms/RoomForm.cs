using Hotel_Exam.Data;
using Hotel_Exam.Models;

namespace Hotel_Exam
{
    public partial class RoomForm : Form
    {
        private Room _room;
        private DatabaseManager _dbManager;
        private bool _isEditMode;

        private TextBox txtNumber;
        private ComboBox cmbCategory;
        private NumericUpDown numPrice;
        private Button btnSave;
        private Button btnCancel;
        private Label lblNumber;
        private Label lblCategory;
        private Label lblPrice;

        public RoomForm(Room room = null)
        {
            InitializeComponent();
            _dbManager = new DatabaseManager();
            _room = room;
            _isEditMode = room != null;

            if (_isEditMode)
            {
                this.Text = "Редактирование номера";
                txtNumber.Text = _room.Number;
                cmbCategory.SelectedItem = _room.Category;
                numPrice.Value = _room.Price;
            }
            else
            {
                this.Text = "Добавление номера";
            }
        }

        private void InitializeComponent()
        {
            this.txtNumber = new TextBox();
            this.cmbCategory = new ComboBox();
            this.numPrice = new NumericUpDown();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblNumber = new Label();
            this.lblCategory = new Label();
            this.lblPrice = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.SuspendLayout();

            this.lblNumber.AutoSize = true;
            this.lblNumber.Location = new System.Drawing.Point(20, 20);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(90, 15);
            this.lblNumber.TabIndex = 0;
            this.lblNumber.Text = "Номер:";

            this.txtNumber.Location = new System.Drawing.Point(120, 17);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(200, 23);
            this.txtNumber.TabIndex = 1;

            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(20, 60);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(58, 15);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Категория:";

            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Items.AddRange(new object[] { "Стандарт", "Делюкс", "Люкс", "Президентский" });
            this.cmbCategory.Location = new System.Drawing.Point(120, 57);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(200, 23);
            this.cmbCategory.TabIndex = 3;
            this.cmbCategory.SelectedIndex = 0;

            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(20, 100);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(83, 15);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "Цена в сутки:";

            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Location = new System.Drawing.Point(120, 97);
            this.numPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPrice.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(200, 23);
            this.numPrice.TabIndex = 5;
            this.numPrice.Value = new decimal(new int[] { 1000, 0, 0, 0 });

            this.btnSave.Location = new System.Drawing.Point(120, 140);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);

            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(230, 140);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 190);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.numPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.txtNumber);
            this.Controls.Add(this.lblNumber);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RoomForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Номер";
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                MessageBox.Show("Пожалуйста, введите номер комнаты", "Ошибка валидации", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_isEditMode)
                {
                    _room.Number = txtNumber.Text;
                    _room.Category = cmbCategory.SelectedItem.ToString();
                    _room.Price = numPrice.Value;
                    _dbManager.UpdateRoom(_room);
                    MessageBox.Show("Номер успешно обновлен", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var room = new Room
                    {
                        Number = txtNumber.Text,
                        Category = cmbCategory.SelectedItem.ToString(),
                        Price = numPrice.Value
                    };
                    _dbManager.AddRoom(room);
                    MessageBox.Show("Номер успешно добавлен", "Успех", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения номера: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
