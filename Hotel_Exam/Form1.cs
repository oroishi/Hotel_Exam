using Hotel_Exam.Data;
using Hotel_Exam.Models;
using Hotel_Exam.Interfaces;
using Hotel_Exam.BusinessLogic;

namespace Hotel_Exam
{
    public partial class Form1 : Form
    {
        private DatabaseManager _dbManager;
        private IOccupancyAnalyzer _occupancyAnalyzer;

        public Form1()
        {
            InitializeComponent();
            _dbManager = new DatabaseManager();
            _occupancyAnalyzer = new OccupancyAnalyzer();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadRooms();
            LoadBookings();
            cmbCategoryFilter.SelectedIndex = 0;
            dtpCheckIn.Value = DateTime.Now;
            dtpCheckOut.Value = DateTime.Now.AddDays(1);
            
            dtpCheckIn.ValueChanged += (s, e) => UpdateOccupancy();
            dtpCheckOut.ValueChanged += (s, e) => UpdateOccupancy();
        }

        private void LoadRooms()
        {
            try
            {
                var rooms = _dbManager.GetAllRooms();
                dgvRooms.DataSource = rooms;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки номеров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBookings()
        {
            try
            {
                var bookings = _dbManager.GetAllBookings();
                dgvBookings.DataSource = bookings;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки бронирований: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOccupancy()
        {
            try
            {
                var bookings = _dbManager.GetAllBookings();
                var allRooms = _dbManager.GetAllRooms();

                double occupancy = _occupancyAnalyzer.OccupancyPercent(
                    bookings, 
                    allRooms.Count, 
                    dtpCheckIn.Value, 
                    dtpCheckOut.Value
                );

                lblOccupancy.Text = $"Занятость: {occupancy:F2}%";
            }
            catch (Exception ex)
            {
                lblOccupancy.Text = "Занятость: Ошибка";
            }
        }

        private void btnSearchRoom_Click(object sender, EventArgs e)
        {
            try
            {
                var rooms = _dbManager.SearchRooms(txtSearchRoom.Text);
                dgvRooms.DataSource = rooms;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска номеров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFilterCategory_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedCategory = cmbCategoryFilter.SelectedItem.ToString();
                if (selectedCategory == "Все")
                {
                    LoadRooms();
                }
                else
                {
                    var rooms = _dbManager.FilterRoomsByCategory(selectedCategory);
                    dgvRooms.DataSource = rooms;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации номеров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            var form = new RoomForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadRooms();
                UpdateOccupancy();
            }
        }

        private void btnEditRoom_Click(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count > 0)
            {
                var room = (Room)dgvRooms.SelectedRows[0].DataBoundItem;
                var form = new RoomForm(room);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadRooms();
                    UpdateOccupancy();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите номер для редактирования", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteRoom_Click(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count > 0)
            {
                var room = (Room)dgvRooms.SelectedRows[0].DataBoundItem;
                var result = MessageBox.Show($"Вы уверены, что хотите удалить номер {room.Number}?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _dbManager.DeleteRoom(room.RoomId);
                        LoadRooms();
                        UpdateOccupancy();
                        MessageBox.Show("Номер успешно удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления номера: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите номер для удаления", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearchBooking_Click(object sender, EventArgs e)
        {
            try
            {
                var bookings = _dbManager.SearchBookings(txtSearchGuest.Text);
                dgvBookings.DataSource = bookings;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска бронирований: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddBooking_Click(object sender, EventArgs e)
        {
            var form = new BookingForm(_dbManager);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadBookings();
                UpdateOccupancy();
            }
        }

        private void btnEditBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count > 0)
            {
                var booking = (Booking)dgvBookings.SelectedRows[0].DataBoundItem;
                var form = new BookingForm(_dbManager, booking);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadBookings();
                    UpdateOccupancy();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите бронирование для редактирования", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count > 0)
            {
                var booking = (Booking)dgvBookings.SelectedRows[0].DataBoundItem;
                var result = MessageBox.Show($"Вы уверены, что хотите удалить бронирование для {booking.GuestName}?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _dbManager.DeleteBooking(booking.BookingId);
                        LoadBookings();
                        UpdateOccupancy();
                        MessageBox.Show("Бронирование успешно удалено", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления бронирования: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите бронирование для удаления", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCheckAvailability_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpCheckOut.Value <= dtpCheckIn.Value)
                {
                    MessageBox.Show("Дата выезда должна быть позже даты заезда", "Ошибка валидации",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var availableRooms = _dbManager.GetAvailableRooms(dtpCheckIn.Value, dtpCheckOut.Value);
                dgvAvailableRooms.DataSource = availableRooms;
                
                UpdateOccupancy();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки доступности: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
