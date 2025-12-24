using System;
using System.Linq;
using System.Windows;
using System.Collections.Generic;

namespace Trader.class_
{
    public partial class OrdersWindow : Window
    {
        public OrdersWindow()
        {
            InitializeComponent();

            var orders = Connect.context.Order.ToList();
            DGridOrders.ItemsSource = orders;

            List<string> statuses = new List<string> { "Новый", "Завершен" };
            var col = DGridOrders.Columns.FirstOrDefault(x => x.Header.ToString() == "Статус") as System.Windows.Controls.DataGridComboBoxColumn;
            if (col != null) col.ItemsSource = statuses;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Connect.context.SaveChanges();
                MessageBox.Show("Изменения сохранены!");

                DGridOrders.ItemsSource = null;
                DGridOrders.ItemsSource = Connect.context.Order.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedOrder = DGridOrders.SelectedItem as Order;
            if (selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }

            if (MessageBox.Show("Удалить заказ и все его товары?", "Внимание", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    var productsToDelete = Connect.context.OrderProduct.Where(x => x.OrderID == selectedOrder.OrderID).ToList();
                    Connect.context.OrderProduct.RemoveRange(productsToDelete);

                    Connect.context.Order.Remove(selectedOrder);
                    Connect.context.SaveChanges();

                    MessageBox.Show("Удалено!");
                    DGridOrders.ItemsSource = Connect.context.Order.ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}