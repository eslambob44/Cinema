using Cinema_Client_Presentation.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Client_Presentation
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class IntFilterAttribute : Attribute
    {

    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class NoneAttribute : Attribute
    {

    }

    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class MultipleChoicesAttribute : Attribute
    {
        public string DefaultChoice;

        public MultipleChoicesAttribute(string DefaultChoice)
        {
            this.DefaultChoice = DefaultChoice;
        }
    }

    public class clsBaseForm : Form
    {
        string Role;
        protected bool HasPermission { get; private set; } = false;

        protected bool CheckForRule(string Role)
        {
            if (string.IsNullOrEmpty(Settings.Role))
            {

                return true;
            }

            string[] Roles = Role.Split(',');


            if (!Roles.Contains(Settings.Role))
            {

                HandleForbiddenAccess();
                return false;

            }
            return true;

        }
        public Action UnAuthorized;

        virtual protected void OnShownEvent(object sender, EventArgs e)
        {
            HasPermission = CheckForRule(Role);
        }

        public void HandleUnAuthorizedAccess()
        {
            MessageBox.Show("Your session has ended, Return to login screen");
            UnAuthorized?.Invoke();

        }

        public void HandleForbiddenAccess()
        {
            MessageBox.Show("You don't have permission to do this");
            this.Close();

        }


        private void InitializeForm()
        {
            this.Font = new Font("Segoe UI", 12);
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            this.BackColor = Color.White;
            //this.Icon = Icon.ExtractAssociatedIcon("D:\\programmin\\first jorney\\Cenima\\Icons\\package.ico");
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
            this.StartPosition = FormStartPosition.CenterParent;

            //Label lbl = new Label();
            //lbl.Dock = DockStyle.Bottom;
            //lbl.Font = new Font("Segoe UI", 8);
            //lbl.Text = "This product uses the TMDB API but is not endorsed or certified by TMDB.";
            //this.Controls.Add(lbl);
        }

        public clsBaseForm(string Role)
        {
            this.Role = Role;
            this.Shown += OnShownEvent;
            this.Font = new Font("Segoe UI", 12);
            InitializeForm();
        }
        public clsBaseForm()
        {
            InitializeForm();
        }
        /// <summary>
        /// apply filter to data grid view
        /// </summary>
        /// <param name="ENUM"> filter enum </param>
        /// <param name="Value"> filter value </param>
        /// <param name="dv"> data view connected to data grid view </param>
        /// <param name="ColumnName"> column name to filter on </param>
        /// <exception cref="Exception"> exception if enum is null </exception>
        public void ApplyFilter(Enum ENUM, string Value, DataView dv, string ColumnName = null)
        {

            if (ENUM == null)
            {
                throw new Exception("object is null or not enum");
                return;
            }
            if (string.IsNullOrEmpty(Value) || string.IsNullOrEmpty(ColumnName))
            {
                dv.RowFilter = "";
                return;
            }



            string Filter = _GetFilter(ENUM, Value, ColumnName);
            dv.RowFilter = Filter;


        }

        private string _GetFilter(Enum ENUM, string Value, string ColumnName)
        {
            FieldInfo Field = ENUM.GetType().GetField(ENUM.ToString());
            string Filter = null;
            if (Field.GetValue(ENUM).ToString() == "None") return "";
            if (Field.GetCustomAttribute(typeof(NoneAttribute), false) != null)
            {
                return "";
            }
            if (Field.GetCustomAttribute(typeof(IntFilterAttribute), false) != null)
            {
                Filter = $"Convert([{ColumnName}] , 'System.String') = '{Value}'";
            }
            else if (Field.GetCustomAttribute(typeof(MultipleChoicesAttribute), false) != null)
            {
                MultipleChoicesAttribute attribute =
                    (MultipleChoicesAttribute)Field.GetCustomAttribute(typeof(MultipleChoicesAttribute), false);
                string DefaultChoice = attribute.DefaultChoice;
                if (Value != DefaultChoice)
                {
                    Filter = $"[{ColumnName}] = '{Value}'";
                }
            }
            else
            {
                Filter = $"[{ColumnName}] LIKE '{Value}%'";
            }
            return Filter;
        }



    }
}
