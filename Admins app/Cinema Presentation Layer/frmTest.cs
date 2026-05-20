using Cenima_API_Later;
using CenimaApiLayer;
using Cinema_Presentation_Layer.Movies.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using TMDbLib.Client;
using TMDbLib.Objects.General;
using TMDbLib.Objects.Search;
using static Cenima_API_Later.clsRole;
using static CenimaApiLayer.clsUser;


namespace Cinema_Presentation_Layer
{
    public partial class frmTest : clsBaseForm
    {
        public frmTest()
        {
            InitializeComponent();
        }


        int Page = 1;
        int TotalPages = 0;

        private async void frmTest_Load(object sender, EventArgs e)
        {
            await ctrlMovieBasedDiscountInfo1.Find(2);
            await ctrlGenraBasedDiscountInfo1.Find(5);
            await ctrlShowTimeBasedDiscountInfo1.Find(1017);
            await ctrlBaseDiscountInfo1.Find(1);
        }
    }


}

