using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace MAURICIO
{
    public partial class MainWindow : Window
    {
        ObservableCollection<Product> customerList = new ObservableCollection<Product>();
        Product selectedCustomer = null;

        public MainWindow()
        {
            InitializeComponent();
            dataGrid.ItemsSource = customerList;
        }

        // ✅ SAVE (ADD / UPDATE)
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtCustomer.Text))
            {
                MessageBox.Show("Enter Customer Name");
                return;
            }

            if (comboBoxBrand.SelectedItem == null)
            {
                MessageBox.Show("Select Brand");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Enter valid numeric price");
                return;
            }

            string brand = (comboBoxBrand.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (selectedCustomer == null)
            {
                // ➕ ADD
                customerList.Add(new Product
                {
                    CustomerName = txtCustomer.Text,
                    Address = txtAddress.Text,
                    Brand = brand,
                    Price = price.ToString("F2")
                });
            }
            else
            {
                // ✏️ UPDATE
                selectedCustomer.CustomerName = txtCustomer.Text;
                selectedCustomer.Address = txtAddress.Text;
                selectedCustomer.Brand = brand;
                selectedCustomer.Price = price.ToString("F2");

                dataGrid.Items.Refresh();
            }

            ClearFields();
        }

        // ✅ SELECT FROM DATAGRID
        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Product customer)
            {
                selectedCustomer = customer;

                txtCustomer.Text = customer.CustomerName;
                txtAddress.Text = customer.Address;
                txtPrice.Text = customer.Price;

                // Set ComboBox
                foreach (ComboBoxItem item in comboBoxBrand.Items)
                {
                    if (item.Content.ToString() == customer.Brand)
                    {
                        comboBoxBrand.SelectedItem = item;
                        break;
                    }
                }

                btnDeleteData.IsEnabled = true;
            }
        }

        // ✅ DELETE
        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCustomer != null)
            {
                var result = MessageBox.Show("Delete this customer?", "Confirm",
                    MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    customerList.Remove(selectedCustomer);
                    ClearFields();
                }
            }
        }

        // ✅ CLEAR FORM
        private void ClearFields()
        {
            txtCustomer.Clear();
            txtAddress.Clear();
            txtPrice.Clear();
            comboBoxBrand.SelectedIndex = -1;

            selectedCustomer = null;
            dataGrid.SelectedItem = null;
            btnDeleteData.IsEnabled = false;
        }
    }
}