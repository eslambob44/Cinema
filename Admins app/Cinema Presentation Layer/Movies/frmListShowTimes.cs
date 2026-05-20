using Cenima_API_Later;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Presentation_Layer.Movies
{
    public partial class frmListShowTimes : clsBaseForm
    {
        public frmListShowTimes(Action UnAuthorized):base("Admin,Staff")
        {
            InitializeComponent();
            this.UnAuthorized = UnAuthorized;
        }


        class ListResponse
        {
            public string MovieName { get; set; }
            public DateTime Start {  get; set; }
            public DateTime End { get; set; }
            
        }

        DataTable _dtMovies;


        async Task _LoadDGV()
        {
            var Response = await clsMovie.ListShowTimes();

            if (Response.response == System.Net.HttpStatusCode.Unauthorized)
                HandleUnAuthorizedAccess();
            else if (Response.response == System.Net.HttpStatusCode.Forbidden)
                HandleForbiddenAccess();

            else if (Response.response != System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("Error happend!");
                return;
            }

            List<ListResponse> Data = Response.ShowTimes.Select(x => new ListResponse()
            {
                Start = x.ShowTime.Start
            ,
                End = x.ShowTime.End
            ,
                MovieName = x.MovieName

            }).ToList();



            _dtMovies = Utility.clsDataTable.ConvertListToDataTable(Data);

            dgvUsers.DataSource = _dtMovies.DefaultView;







        }

        async private void frmListShowTimes_Load(object sender, EventArgs e)
        {
            await _LoadDGV();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
