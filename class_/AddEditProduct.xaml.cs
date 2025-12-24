using System;
using System.Linq;
using System.Windows;

namespace Trader.class_
{
    public partial class AddEditProduct : Window
    {
        private Product _currentProduct = new Product();
        private bool _isNew = false;

        public AddEditProduct(Product selectedProduct)
        {
            InitializeComponent();

            if (selectedProduct != null)
                _currentProduct = selectedProduct;
            else
            {
                _isNew = true;
                _currentProduct = new Product();
            }

            DataContext = _currentProduct;

            TbxArticle.Text = _currentProduct.ProductArticleNumber;
            TbxName.Text = _currentProduct.ProductName;
            CmbCategory.Text = _currentProduct.ProductCategory;
            TbxManuf.Text = _currentProduct.ProductManufacturer;
            TbxCost.Text = _currentProduct.ProductCost.ToString();
            TbxDiscount.Text = _currentProduct.ProductDiscountAmount.ToString();
            TbxCount.Text = _currentProduct.ProductQuantityInStock.ToString();
            TbxImage.Text = _currentProduct.ProductPhoto;

            CmbCategory.ItemsSource = Connect.context.Product.Select(x => x.ProductCategory).Distinct().ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _currentProduct.ProductArticleNumber = TbxArticle.Text;
                _currentProduct.ProductName = TbxName.Text;
                _currentProduct.ProductCategory = CmbCategory.Text;
                _currentProduct.ProductManufacturer = TbxManuf.Text;
                _currentProduct.ProductCost = decimal.Parse(TbxCost.Text);
                _currentProduct.ProductDiscountAmount = byte.Parse(TbxDiscount.Text);
                _currentProduct.ProductQuantityInStock = int.Parse(TbxCount.Text);
                _currentProduct.ProductPhoto = TbxImage.Text;
                _currentProduct.ProductUnit = "шт.";
                _currentProduct.ProductMaxDiscount = 0;
                _currentProduct.ProductSupplier = "Поставщик";

                if (_isNew)
                {
                    if (Connect.context.Product.Any(x => x.ProductArticleNumber == _currentProduct.ProductArticleNumber))
                    {
                        MessageBox.Show("Товар с таким артикулом уже есть!");
                        return;
                    }
                    Connect.context.Product.Add(_currentProduct);
                }

                Connect.context.SaveChanges();
                MessageBox.Show("Сохранено!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}