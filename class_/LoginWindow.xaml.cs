using System;
using System.Linq;
using System.Windows;

namespace Trader.class_
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbxLogin.Text) || string.IsNullOrEmpty(TbxPass.Password))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            var userObj = Connect.context.User.FirstOrDefault(x =>
                x.UserLogin == TbxLogin.Text && x.UserPassword == TbxPass.Password);

            if (userObj == null)
            {
                MessageBox.Show("Ошибка авторизации");
            }
            else
            {
                Trader.MainWindow mw = new Trader.MainWindow(userObj);
                mw.Show();
                this.Close();
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            Trader.MainWindow mw = new Trader.MainWindow(null);
            mw.Show();
            this.Close();
        }
    }
}