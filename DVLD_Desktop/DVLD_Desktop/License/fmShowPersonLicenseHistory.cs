
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.License
{
    public partial class fmShowPersonLicenseHistory : Form
    {
        private readonly int _personID;
        private int _requestVersion;

        public fmShowPersonLicenseHistory()
        {
            InitializeComponent();

            Load += fmShowPersonLicenseHistory_Load;
            btClose.Click += btClose_Click;
            ucPersonCardWithFilter1.PersonSelected += ucPersonCardWithFilter1_PersonSelected;
        }

        public fmShowPersonLicenseHistory(int personID) : this()
        {
            _personID = personID;
        }

        private void fmShowPersonLicenseHistory_Load(object? sender, EventArgs e)
        {
            ctrlDriverLicenses1.ResetData();

            if (_personID > 0)
                ucPersonCardWithFilter1.SetPersonID(_personID);
        }

        private async void ucPersonCardWithFilter1_PersonSelected(object? sender, EventArgs e)
        {
            int currentRequest = ++_requestVersion;
            int personID = ucPersonCardWithFilter1._personID;

            ctrlDriverLicenses1.ResetData();

            if (personID <= 0) return;

            UseWaitCursor = true;

            try
            {
                await ctrlDriverLicenses1.LoadDataByPersonID(personID);

                if (IsDisposed || currentRequest != _requestVersion) return;
            }
            catch (Exception ex)
            {
                if (!IsDisposed && currentRequest == _requestVersion)
                {
                    MessageBox.Show(
                        $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                        "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && currentRequest == _requestVersion)
                    UseWaitCursor = false;
            }
        }

        private void btClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
