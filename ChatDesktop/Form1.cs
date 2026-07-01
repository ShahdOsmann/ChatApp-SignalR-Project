using ChatDesktop.Services;

namespace ChatDesktop
{
    public partial class Form1 : Form
    {
        private readonly ApiService _apiService;

        public Form1()
        {
            InitializeComponent();

            _apiService = new ApiService();
        }


        private async void btnLogin_Click_1(object sender, EventArgs e)
        {
 
            lblStatus.ForeColor = Color.Black;
            lblStatus.Text = "Logging in...";

            try
            {
                var result = await _apiService.LoginAsync(
                    txtEmail.Text.Trim(),
                    txtPassword.Text);

                if (result != null && result.Success)
                {
                    AppSession.Token = result.Token;
                    AppSession.Email = result.Email;
                    AppSession.UserId = result.UserId;

                    lblStatus.ForeColor = Color.Green;
                    lblStatus.Text = $"Welcome {result.Email}!";

                    ChatForm chatForm = new ChatForm(result.Email, result.UserId);
                    chatForm.Show();
                    this.Hide();
                }
                else
                {
                    lblStatus.ForeColor = Color.Red;
                    lblStatus.Text = "Invalid email or password.";
                }
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = ex.Message;
            }
        }
    }
}