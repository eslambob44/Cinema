using API_Layer.API_Calls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema_Client_Presentation.Movies
{
    public partial class frmConfirmBooking : clsBaseForm
    {
        private readonly long bookingID;
        public Action ConfirmationDel;
        public frmConfirmBooking(long BookingID) : base ("Customer")
        {
            InitializeComponent();
            bookingID = BookingID;
        }

        private void txtToken_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtToken.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtToken,"Enter the token first");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtToken, "");
            }
        }

        async public Task<bool> ListenToPaypalPayment(string ApprovalLink)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = ApprovalLink,
                UseShellExecute = true
            });
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:54321/");
            listener.Start();

            var context = await listener.GetContextAsync();
            string Message = "";
            bool IsApproved= false;
            string path = context.Request.Url.AbsolutePath;
            if (path == "/paypal-return")
            {
                Message = "Payment received. You can close this window.";
                IsApproved = true;

            }
            else if (path == "/paypal-cancel")
            {
                Message = "Payment Canceled. you can close this window.";
            }

            byte[] buffer = Encoding.UTF8.GetBytes(Message);

            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
            listener.Stop();
            listener.Close();
            return IsApproved;
        }

        async private void btnSendEmail_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;
            bool IsApproved = false;

            var Result = await clsMovieBooking.CreatePayment(bookingID, txtToken.Text);
            if(Result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                btnSendEmail.Enabled = false;
                txtToken.Enabled = false;

                if (Result.Result.ID != null)
                    IsApproved = await ListenToPaypalPayment(Result.Result.ApprovalLink);
                else IsApproved = true;

                    this.Focus();

                if (IsApproved)
                {
                    var CaptureResult = await clsMovieBooking.CapturePayment(bookingID);
                    if (CaptureResult.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        MessageBox.Show("Booking confirmed successfully");
                        ConfirmationDel?.Invoke();
                        this.Close();
                    }
                    else
                    {
                        IsApproved = false;
                        Result.Messages = CaptureResult.Messages; 
                    }
                }
                
            }
            if(!IsApproved)
                MessageBox.Show(string.Join("\n" , Result.Messages) , "Error" ,
                    MessageBoxButtons.OK , MessageBoxIcon.Error);
            
            
        }
    }
}
