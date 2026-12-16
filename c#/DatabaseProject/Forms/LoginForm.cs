using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DatabaseProject.Data;

namespace DatabaseProject.Forms
{
    internal partial class LoginForm : Form
    {
        private const int Parts = 4;
        private const int Tolerance = 5;

        private readonly Random _random = new Random();
        private readonly PictureBox _piece = new PictureBox();

        private int _partWidth;
        private int _maxShift;
        private int _solution;

        public LoginForm()
        {
            InitializeComponent();
            LoadPuzzle();

            btnRefresh.Click += btnRefresh_Click;
            trackSlide.ValueChanged += trackSlide_ValueChanged;
            btnLogin.Click += btnLogin_Click;

            NewPuzzle();
        }

        private void LoadPuzzle()
        {
            string folder = Path.Combine(Application.StartupPath, "Resources");

            Image part1 = Image.FromFile(Path.Combine(folder, "puzzle_1.png"));
            Image part2 = Image.FromFile(Path.Combine(folder, "puzzle_2.png"));
            Image part3 = Image.FromFile(Path.Combine(folder, "puzzle_3.png"));
            Image part4 = Image.FromFile(Path.Combine(folder, "puzzle_4.png"));

            _partWidth = part1.Width;
            _maxShift = _partWidth;

            Bitmap background = new Bitmap(part1.Width * Parts, part1.Height);
            using (Graphics graphics = Graphics.FromImage(background))
            {
                graphics.DrawImage(part1, 0, 0);
                graphics.DrawImage(part2, part1.Width, 0);
                graphics.DrawImage(part3, part1.Width * 2, 0);
                graphics.FillRectangle(Brushes.LightGray, part1.Width * 3, 0, part1.Width, part1.Height);
            }

            picturePuzzle.Size = new Size(part1.Width * Parts + _maxShift, part1.Height);
            picturePuzzle.Image = background;

            _piece.Size = part1.Size;
            _piece.Image = part4;
            _piece.Parent = picturePuzzle;
            _piece.Location = new Point(0, 0);
        }

        private void NewPuzzle()
        {
            _solution = _random.Next(60, 96);
            trackSlide.Value = 0;
            UpdatePiece();
        }

        private void UpdatePiece()
        {
            double shift = (double)(_solution - trackSlide.Value) * _maxShift / _solution;

            _piece.Left = (int)Math.Round(_partWidth * 3 + shift);
            btnLogin.Enabled = true;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            NewPuzzle();
        }

        private void trackSlide_ValueChanged(object sender, EventArgs e)
        {
            UpdatePiece();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text.Trim().Length == 0 || txtPassword.Text.Length == 0)
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            double shift = (double)(_solution - trackSlide.Value) * _maxShift / _solution;
            if (Math.Abs(shift) > Tolerance)
            {
                LoginResult captchaResult = AccountsRepository.RegisterCaptchaFailure(txtLogin.Text);
                MessageBox.Show(captchaResult.Message);
                NewPuzzle();
                return;
            }

            LoginResult result = AccountsRepository.Authenticate(txtLogin.Text, txtPassword.Text);

            if (result.Status != LoginStatus.Success)
            {
                MessageBox.Show(result.Message);
                txtPassword.Clear();
                NewPuzzle();
                return;
            }

            Session.AccountId = result.AccountId;
            Session.Login = result.Login;
            Session.Role = result.Role;

            Hide();
            using (MenuForm menu = new MenuForm())
            {
                menu.ShowDialog();
            }

            Close();
        }
    }
}
