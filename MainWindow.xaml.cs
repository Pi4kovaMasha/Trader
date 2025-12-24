using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Trader.class_;

namespace Trader
{
    public partial class MainWindow : Window
    {
        private User _currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;

            var allManuf = Connect.context.Product.Select(x => x.ProductManufacturer).Distinct().ToList();
            allManuf.Insert(0, "Все производители");
            ComboFilter.ItemsSource = allManuf;
            ComboFilter.SelectedIndex = 0;
            ComboSort.SelectedIndex = 0;

            if (_currentUser != null)
            {
                this.Title = $"Пользователь: {_currentUser.UserSurname} {_currentUser.UserName} ({_currentUser.Role.RoleName})";

                if (_currentUser.RoleID == 1)
                {
                    BtnAdd.Visibility = Visibility.Visible;
                    BtnDelete.Visibility = Visibility.Visible;
                    BtnEdit.Visibility = Visibility.Visible;
                    BtnOrders.Visibility = Visibility.Visible;
                }

                else if (_currentUser.RoleID == 2)
                {
                    BtnOrders.Visibility = Visibility.Visible;
                }

                else
                {
                    PanelSort.Visibility = Visibility.Collapsed;
                    PanelFilter.Visibility = Visibility.Collapsed;
                    TbxSearch.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                this.Title = "Гость";
                PanelSort.Visibility = Visibility.Collapsed;
                PanelFilter.Visibility = Visibility.Collapsed;
                TbxSearch.Visibility = Visibility.Collapsed;
            }

            UpdateData();
        }

        public void UpdateData()
        {
            var currentData = Connect.context.Product.ToList();

            if (!string.IsNullOrEmpty(TbxSearch.Text))
            {
                currentData = currentData.Where(x => x.ProductName.ToLower().Contains(TbxSearch.Text.ToLower())).ToList();
            }

            if (ComboFilter.SelectedIndex > 0)
            {
                string selectedManuf = ComboFilter.SelectedItem.ToString();
                currentData = currentData.Where(x => x.ProductManufacturer == selectedManuf).ToList();
            }

            if (ComboSort.SelectedIndex == 1)
                currentData = currentData.OrderBy(x => x.ProductCost).ToList();
            if (ComboSort.SelectedIndex == 2)
                currentData = currentData.OrderByDescending(x => x.ProductCost).ToList();

            LViewProduct.ItemsSource = currentData;
            TxtCount.Text = $"Выведено товаров: {currentData.Count} из {Connect.context.Product.Count()}";
        }

        private void TbxSearch_TextChanged(object sender, TextChangedEventArgs e) => UpdateData();
        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateData();
        private void ComboFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateData();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddEditProduct win = new AddEditProduct(null);
            win.ShowDialog();
            UpdateData();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = LViewProduct.SelectedItem as Product;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар для редактирования!");
                return;
            }

            AddEditProduct win = new AddEditProduct(selected);
            win.ShowDialog();
            UpdateData();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = LViewProduct.SelectedItem as Product;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар для удаления!");
                return;
            }

            if (MessageBox.Show("Вы точно хотите удалить этот товар?", "Внимание", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    Connect.context.Product.Remove(selected);
                    Connect.context.SaveChanges();
                    MessageBox.Show("Удалено!");
                    UpdateData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления (возможно товар есть в заказах): " + ex.Message);
                }
            }
        }
        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            Trader.class_.OrdersWindow win = new Trader.class_.OrdersWindow();
            win.Show();
        }
    }
    
}