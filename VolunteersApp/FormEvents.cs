using Microsoft.EntityFrameworkCore;
using VolunteersApp.Models;

namespace VolunteersApp
{
    public partial class FormEvents : Form
    {
        public User CurrentUser { get; private set; }
        public bool IsGuest { get; private set; }
        public FormEvents(User user, bool guest)
        {
            InitializeComponent();

            CurrentUser = user;
            IsGuest = guest;
            lbUsername.Text = IsGuest ? "Гость" : CurrentUser.Fio;


            var colInfo = new DataGridViewTextBoxColumn();
            colInfo.Name = "colInfo";
            colInfo.FillWeight = 70;

            var colProcent = new DataGridViewTextBoxColumn();
            colProcent.Name = "colProcent";
            colProcent.FillWeight = 30;
            colProcent.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgvEvents.Columns.AddRange(
                colInfo,colProcent
            );

            LoadEvents();

         

        }

        private void LoadEvents()
        {
           using(var db = new DbVolunteersContext())
            {
                var events = db.Events
                    .Include(i => i.Category)
                    .Include(i => i.Place)
                    .Include(i => i.User)
                    .Include(i => i.EventStatus)
                    .Include(i => i.VolunteerRegistrations)
                        .ThenInclude(r => r.RegistrationStatus)
                    .ToList();

                dgvEvents.SuspendLayout();
                dgvEvents.Rows.Clear();

                foreach(var eventt in events)
                {
                    int rowIndex = dgvEvents.Rows.Add();
                    var row = dgvEvents.Rows[rowIndex];

                    row.Cells["colInfo"].Value = FormatEventInfo(eventt);
                    row.Cells["colProcent"].Value = $"{(eventt.VolunteerRegistrations.Count(c => c.RegistrationStatus.RegistrStatusName == "Подтверждено")/ (double)eventt.VolunteersNeed)*100:0}%";

                    ApplyRowStyles(row, eventt);

                    dgvEvents.ResumeLayout();
                    dgvEvents.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
                }
            }
        }

        private void ApplyRowStyles(DataGridViewRow row, Event eventt)
        {
            if(eventt.VolunteerRegistrations
                .Count(c => c.RegistrationStatus.RegistrStatusName == "Подтверждено") < 3 && eventt.EventStatus.EventStatusName == "Запланировано")
            {
                row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFE5B4");
            }
            if(eventt.EventStatus.EventStatusName == "Завершено")
            {
                row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#E0E0E0");
            }
            if (eventt.EventStatus.EventStatusName == "Отменено")
            {
                row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFB6C1");
            }
        }

        private string FormatEventInfo(Event eventt)
        {
            int confirmedCount = eventt.VolunteerRegistrations
                .Count(c => c.RegistrationStatus.RegistrStatusName == "Подтверждено");

            int freePlace = eventt.VolunteersNeed - confirmedCount;
            return $"{eventt.EventName} | {eventt.Category.CategoryName}" + Environment.NewLine +
                $"Дата проведения: {eventt.DateEvent}" + Environment.NewLine +
                $"Место проведения: {eventt.Place.PlaceName}" + Environment.NewLine +
                $"Нужно волонтеров: {eventt.VolunteersNeed}" + Environment.NewLine +
                $"Координатор: {eventt.User.Fio}" + Environment.NewLine +
                $"Статус мероприятия: {eventt.EventStatus.EventStatusName}" + Environment.NewLine +
                $"Кол-во подтвержденных мест: {freePlace}";

        }
        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
