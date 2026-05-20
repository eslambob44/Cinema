using Cenima_API_Later;
using CenimaApiLayer;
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
using static CenimaApiLayer.clsUser;

namespace Cinema_Presentation_Layer.User.Controls
{
    public partial class ctrlUserInfo : clsBaseControl
    {
        public ctrlUserInfo()
        {
            InitializeComponent();
        }

        public ResponseUserDTO User {get;private set;}

        async public Task<HttpStatusCode> FindUser(short UserID)
        {
            var Response = await clsUser.GetUser(UserID);
            if (Response.ResponseCode == System.Net.HttpStatusCode.OK)
            {
                 FindUser(Response.DTO);
                return Response.ResponseCode;
            }
            else return Response.ResponseCode;
        }


        async public Task<HttpStatusCode> FindCurrentUser()
        {
            var Response = await clsUser.GetCurrentUser();
            if (Response.ResponseCode == System.Net.HttpStatusCode.OK)
            {
                 FindUser(Response.DTO);
                return Response.ResponseCode;
            }
            else return Response.ResponseCode;
        }


         private bool FindUser(ResponseUserDTO User)
        {
            if (User == null) return false;

            this.User = User;
            if (User == null)
            {
                LoadEmptyUser();
                return false;
            }
            else
            {
                LoadUser();
                return true;
            }
        }


         private void LoadUser()
        {
            UserDTO User = this.User.DTO;
           
            lblUserID.Text = User.userID.ToString();
            lblUserName.Text = User.userName.ToString();
            lblEmail.Text = User.email.ToString();
            lblIsActive.Text = User.isActive.ToString();
            lblRole.Text = this.User.Role;
           

        }


        private void LoadEmptyUser()
        {
            lblUserID.Text = "??";
            lblUserName.Text = "??";
            lblEmail.Text = "??";
            lblIsActive.Text = "??";
            lblRole.Text = "??";
        }



    }
}
