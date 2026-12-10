
using DVLD_Desktop_Net8.User_Control;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.People.Control
{
    public partial class ucPersonCardWithFilter : UserControl
    {
        public int _personID = -1;

        public event EventHandler? PersonSelected;

        public ucPersonCardWithFilter()
        {
            InitializeComponent();
        }

        public async void SetPersonID(int personID)
        {
            await LoadPersonAsync(personID, true);
        }

        private async Task LoadPersonAsync(int personID, bool disableFilter)
        {
            _personID = -1;

            if (personID <= 0)
            {
                PersonSelected?.Invoke(this, EventArgs.Empty);
                return;
            }

            await ucShowDetails2.LoadPersonDataByPersonID(personID);
            _personID = ucShowDetails2._PersonID;

            if (_personID > 0 && disableFilter)
                groupBoxFilter.Enabled = false;

            PersonSelected?.Invoke(this, EventArgs.Empty);
        }

        private void btAddNewPerson_Click(object sender, EventArgs e)
        {
            using var form = new fmAddNewPerson();
            form.ShowDialog(this);
        }

        private async void btFindPerson_Click(object sender, EventArgs e)
        {
            string filterValue = txtFilterValue.Text.Trim();
            _personID = -1;

            if (string.IsNullOrWhiteSpace(filterValue))
            {
                MessageBox.Show("Please enter a value to search.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btFindPerson.Enabled = false;
            UseWaitCursor = true;

            try
            {
                if (cbFilterBy.SelectedIndex == 0)
                {
                    await ucShowDetails2.LoadPersonDataByNationalNo(filterValue);
                    _personID = ucShowDetails2._PersonID;
                }
                else if (cbFilterBy.SelectedIndex == 1)
                {
                    if (!int.TryParse(filterValue, out int personID) || personID <= 0)
                    {
                        MessageBox.Show("Please enter a valid Person ID.", "Invalid Person ID",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    await ucShowDetails2.LoadPersonDataByPersonID(personID);
                    _personID = ucShowDetails2._PersonID;
                }

                PersonSelected?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btFindPerson.Enabled = true;
                    UseWaitCursor = false;
                }
            }
        }

        private async void ucPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;

            if (_personID > 0)
                await LoadPersonAsync(_personID, false);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Clear();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Person ID" && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void ucShowDetails2_Load(object sender, EventArgs e)
        {
        }

        private void ucShowDetails1_Load(object sender, EventArgs e)
        {
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
