using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Presentation_Layer.User
{
    public partial class frmUserInfo : clsBaseForm
    {

        short? UserID = null;
        public frmUserInfo(short UserID)
        {
            this.UserID = UserID;
            InitializeComponent();
        }
        public frmUserInfo()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        async private void frmUserInfo_Load(object sender, EventArgs e)
        {
            HttpStatusCode response;
            if (UserID.HasValue)
            {
                response = await ctrlUserInfo1.FindUser(UserID.Value);
            }else response=await ctrlUserInfo1.FindCurrentUser();

            if(response == HttpStatusCode.Unauthorized)
            {
                this.HandleUnAuthorizedAccess();
            }else if(response== HttpStatusCode.Forbidden)
            {
                this.HandleForbiddenAccess();
            }
            else if (response == HttpStatusCode.NotFound)
            {
                MessageBox.Show("Cannot find user");
                this.Close();
            }

        }
    }
}
