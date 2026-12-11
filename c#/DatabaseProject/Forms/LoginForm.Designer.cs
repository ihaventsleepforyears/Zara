namespace DatabaseProject.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblCaptcha = new System.Windows.Forms.Label();
            this.picturePuzzle = new System.Windows.Forms.PictureBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSlider = new System.Windows.Forms.Label();
            this.trackSlide = new System.Windows.Forms.TrackBar();
            this.btnLogin = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picturePuzzle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackSlide)).BeginInit();
            this.SuspendLayout();
            //
            // lblLogin
            //
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(20, 20);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(38, 13);
            this.lblLogin.TabIndex = 0;
            this.lblLogin.Text = "Логин";
            //
            // txtLogin
            //
            this.txtLogin.Location = new System.Drawing.Point(20, 38);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(340, 20);
            this.txtLogin.TabIndex = 1;
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 72);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(45, 13);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "Пароль";
            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(20, 90);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(340, 20);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // lblCaptcha
            //
            this.lblCaptcha.AutoSize = true;
            this.lblCaptcha.Location = new System.Drawing.Point(20, 124);
            this.lblCaptcha.Name = "lblCaptcha";
            this.lblCaptcha.Size = new System.Drawing.Size(113, 13);
            this.lblCaptcha.TabIndex = 4;
            this.lblCaptcha.Text = "Соберите картинку";
            //
            // picturePuzzle
            //
            this.picturePuzzle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picturePuzzle.Location = new System.Drawing.Point(20, 142);
            this.picturePuzzle.Name = "picturePuzzle";
            this.picturePuzzle.Size = new System.Drawing.Size(320, 228);
            this.picturePuzzle.TabIndex = 5;
            this.picturePuzzle.TabStop = false;
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(20, 378);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(320, 26);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Перемешать";
            this.btnRefresh.UseVisualStyleBackColor = true;
            //
            // lblSlider
            //
            this.lblSlider.AutoSize = true;
            this.lblSlider.Location = new System.Drawing.Point(20, 412);
            this.lblSlider.Name = "lblSlider";
            this.lblSlider.Size = new System.Drawing.Size(166, 13);
            this.lblSlider.TabIndex = 7;
            this.lblSlider.Text = "Потяните ползунок вправо";
            //
            // trackSlide
            //
            this.trackSlide.Location = new System.Drawing.Point(20, 430);
            this.trackSlide.Maximum = 100;
            this.trackSlide.Name = "trackSlide";
            this.trackSlide.Size = new System.Drawing.Size(340, 45);
            this.trackSlide.TabIndex = 8;
            this.trackSlide.TickFrequency = 10;
            //
            // btnLogin
            //
            this.btnLogin.Location = new System.Drawing.Point(20, 484);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(340, 32);
            this.btnLogin.TabIndex = 9;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = true;
            //
            // LoginForm
            //
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 532);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.trackSlide);
            this.Controls.Add(this.lblSlider);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.picturePuzzle);
            this.Controls.Add(this.lblCaptcha);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Авторизация";
            ((System.ComponentModel.ISupportInitialize)(this.picturePuzzle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackSlide)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblCaptcha;
        private System.Windows.Forms.PictureBox picturePuzzle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSlider;
        private System.Windows.Forms.TrackBar trackSlide;
        private System.Windows.Forms.Button btnLogin;
    }
}
