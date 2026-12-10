using DVLD_Desktop_Net8.Services;
using System.Linq;
using DVLD_Desktop_Net8.Application;
using DVLD_Desktop_Net8.Applications.International_License;
using DVLD_Desktop_Net8.Applications.Renew_Local_License;
using DVLD_Desktop_Net8.Applications.ReplaceLostOrDamagedLicense;
using DVLD_Desktop_Net8.Applications.Rlease_Detained_License;
using DVLD_Desktop_Net8.Drivers;
using DVLD_Desktop_Net8.Local_Driving_License_Application;
using DVLD_Desktop_Net8.Test_Type;
using DVLD_Desktop_Net8.User;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8
{
    public partial class fmMain : Form
    {
        private readonly int _userID;

        public fmMain()
        {
            InitializeComponent();

            BaseApiService.SessionExpired += OnSessionExpired;
            driversToolStripMenuItem.Click += driversToolStripMenuItem_Click;
            internationalLicenseToolStripMenuItem.Click += internationalLicenseToolStripMenuItem_Click;
            internationalLicenseApplicationsToolStripMenuItem.Click += internationalLicenseApplicationsToolStripMenuItem_Click;
            renewDrivingLicenseToolStripMenuItem.Click += renewDrivingLicenseToolStripMenuItem_Click;
            replacementForLostOrDamagedLicenseToolStripMenuItem.Click += replacementForLostOrDamagedLicenseToolStripMenuItem_Click;
            detainLicensesToolStripMenuItem.Click += detainLicensesToolStripMenuItem_Click;
            releaseDetainedDrivingLicenseToolStripMenuItem.Click += releaseDetainedDrivingLicenseToolStripMenuItem_Click;
            retakeTestToolStripMenuItem.Click += retakeTestToolStripMenuItem_Click;
        }

        public fmMain(int userID) : this()
        {
            _userID = userID;
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new fmPeopleList();
            form.ShowDialog(this);
        }

        private void usersToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            using var form = new fmUsersList();
            form.ShowDialog(this);
        }

        private void driversToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new fmListDrivers();
            form.ShowDialog(this);
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new fmShowUserDetails(_userID);
            form.ShowDialog(this);
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new fmChangePassword(_userID);
            form.ShowDialog(this);
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SignOut();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new fmManageApplicationTypesList();
            form.ShowDialog(this);
        }

        private void manageTestTypesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            using var form = new fmTestTypeList();
            form.ShowDialog(this);
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new fmAddLocalDrivingLicenseApplication();
            form.ShowDialog(this);
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new fmListLocalDrivingLicesnseApplications();
            form.ShowDialog(this);
        }

        private void retakeTestToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new fmListLocalDrivingLicesnseApplications();
            form.ShowDialog(this);
        }

        private void internationalLicenseToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new fmNewInternationalLicenseApplication();
            form.ShowDialog(this);
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new fmListInternationalLicesnseApplications();
            form.ShowDialog(this);
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new fmRenewLocalDrivingLicenseApplication();
            form.ShowDialog(this);
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new fmReplaceLostOrDamagedLicenseApplication();
            form.ShowDialog(this);
        }

        private void detainLicensesToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new fmListDetainedLicenses();
            form.ShowDialog(this);
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using var form = new fmReleaseDetainedLicenseApplication();
            form.ShowDialog(this);
        }


        private void OnSessionExpired()
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            try
            {
                BeginInvoke((MethodInvoker)(() =>
                {
                    if (IsDisposed)
                    {
                        return;
                    }

                    MessageBox.Show(
                        "Your session has expired. Please sign in again.",
                        "Session Expired",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    SignOut();
                }));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void SignOut()
        {
            BaseApiService.ClearToken();

            CurrentUser.ClearCurrentUser();

            var loginForm = System.Windows.Forms.Application.OpenForms
                .OfType<fmLogin>()
                .FirstOrDefault();

            if (loginForm == null)
            {
                loginForm = new fmLogin();
            }

            loginForm.Show();
            loginForm.Activate();

            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            BaseApiService.SessionExpired -= OnSessionExpired;

            base.OnFormClosed(e);
        }

        private void accountSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

     

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void accountSetngsToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
        }

        private void menuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void applToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void fmMain_Load(object sender, EventArgs e)
        {
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void detainLicensesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
