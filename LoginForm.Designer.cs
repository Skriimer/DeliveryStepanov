using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DeliveryStepanov
{
    partial class LoginForm
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.redBar = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.introLabel = new System.Windows.Forms.Label();
            this.loginLabel = new System.Windows.Forms.Label();
            this.loginText = new System.Windows.Forms.TextBox();
            this.passLabel = new System.Windows.Forms.Label();
            this.passText = new System.Windows.Forms.TextBox();
            this.errorLabel = new System.Windows.Forms.Label();
            this.enterButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // redBar
            // 
            this.redBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(34)))), ((int)(((byte)(48)))));
            this.redBar.Location = new System.Drawing.Point(0, 0);
            this.redBar.Name = "redBar";
            this.redBar.Size = new System.Drawing.Size(400, 7);
            this.redBar.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoEllipsis = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(34)))), ((int)(((byte)(48)))));
            this.titleLabel.Location = new System.Drawing.Point(28, 24);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(344, 49);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "Доставка еды";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // introLabel
            // 
            this.introLabel.AutoEllipsis = true;
            this.introLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(76)))), ((int)(((byte)(80)))));
            this.introLabel.Location = new System.Drawing.Point(29, 79);
            this.introLabel.Name = "introLabel";
            this.introLabel.Size = new System.Drawing.Size(340, 26);
            this.introLabel.TabIndex = 2;
            this.introLabel.Text = "Вход для сотрудников";
            this.introLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // loginLabel
            // 
            this.loginLabel.AutoEllipsis = true;
            this.loginLabel.Location = new System.Drawing.Point(29, 124);
            this.loginLabel.Name = "loginLabel";
            this.loginLabel.Size = new System.Drawing.Size(340, 22);
            this.loginLabel.TabIndex = 3;
            this.loginLabel.Text = "Логин";
            this.loginLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // loginText
            // 
            this.loginText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.loginText.Location = new System.Drawing.Point(29, 149);
            this.loginText.MaxLength = 40;
            this.loginText.Name = "loginText";
            this.loginText.Size = new System.Drawing.Size(342, 30);
            this.loginText.TabIndex = 4;
            // 
            // passLabel
            // 
            this.passLabel.AutoEllipsis = true;
            this.passLabel.Location = new System.Drawing.Point(29, 184);
            this.passLabel.Name = "passLabel";
            this.passLabel.Size = new System.Drawing.Size(340, 22);
            this.passLabel.TabIndex = 5;
            this.passLabel.Text = "Пароль";
            this.passLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // passText
            // 
            this.passText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.passText.Location = new System.Drawing.Point(29, 210);
            this.passText.MaxLength = 128;
            this.passText.Name = "passText";
            this.passText.Size = new System.Drawing.Size(342, 30);
            this.passText.TabIndex = 6;
            this.passText.UseSystemPasswordChar = true;
            // 
            // errorLabel
            // 
            this.errorLabel.AutoEllipsis = true;
            this.errorLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(76)))), ((int)(((byte)(80)))));
            this.errorLabel.Location = new System.Drawing.Point(29, 247);
            this.errorLabel.Name = "errorLabel";
            this.errorLabel.Size = new System.Drawing.Size(344, 45);
            this.errorLabel.TabIndex = 7;
            this.errorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // enterButton
            // 
            this.enterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(34)))), ((int)(((byte)(48)))));
            this.enterButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(34)))), ((int)(((byte)(48)))));
            this.enterButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.enterButton.ForeColor = System.Drawing.Color.White;
            this.enterButton.Location = new System.Drawing.Point(29, 306);
            this.enterButton.Name = "enterButton";
            this.enterButton.Size = new System.Drawing.Size(342, 39);
            this.enterButton.TabIndex = 8;
            this.enterButton.Text = "Войти";
            this.enterButton.UseVisualStyleBackColor = false;
            this.enterButton.Click += new System.EventHandler(this.enterButton_Click);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.enterButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(400, 374);
            this.Controls.Add(this.redBar);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.introLabel);
            this.Controls.Add(this.loginLabel);
            this.Controls.Add(this.loginText);
            this.Controls.Add(this.passLabel);
            this.Controls.Add(this.passText);
            this.Controls.Add(this.errorLabel);
            this.Controls.Add(this.enterButton);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(26)))), ((int)(((byte)(31)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Доставка еды — вход";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Panel redBar;
        private Label titleLabel;
        private Label introLabel;
        private Label loginLabel;
        private TextBox loginText;
        private Label passLabel;
        private TextBox passText;
        private Label errorLabel;
        private Button enterButton;
    }
}
