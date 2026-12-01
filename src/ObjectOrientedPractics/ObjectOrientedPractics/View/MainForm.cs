using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Service;
using System.ComponentModel;

namespace ObjectOrientedPractics
{
    public partial class MainForm : Form
    {
        /// <summary>
        /// Магазин, содержащиё списки товаров и покупателей.
        /// </summary>
        private Store _store = new Store();

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            try
            {
                string jsonPath = "Saved Data\\Store Object.json";

                Store tempStore = ProjectSerializer.Deserialize<Store>(jsonPath);

                if (tempStore == null)
                {
                    throw new Exception();
                }

                _store = tempStore;
            }
            catch { }

            itemsTab1.Items = _store.Items;
            itemsTab1.ItemsChanged += ItemsTab_ItemChanged;
            
            customersTab1.Customers = _store.Customers;
            
            cartsTab1.Items = _store.Items;
            cartsTab1.Customers = _store.Customers;

            ordersTab1.Customers = _store.Customers;
            
            if (_store.Items.Count > 0)
            {
                Item.SetIdCounter(_store.Items.Max(items => items.Id));
            }

            if (_store.Customers.Count > 0)
            {
                Customer.SetIdCounter(_store.Customers.Max(customer => customer.Id));

                int maxOrderId = _store.Customers
                    .Where(c => c.Orders != null)
                    .SelectMany(c => c.Orders)
                    .Select(o => (int?)o.Id)
                    .Max() ?? 0;
                Order.SetIdCounter(maxOrderId);
            }
        }

        /// <summary>
        /// Отбработчик события закрытия окна
        /// Сериализует экземпляр класса <see cref="Store">
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргумент события.</param>
        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            ProjectSerializer.Serialize<Store>(_store, "Saved Data\\Store Object.json");
        }

        /// <summary>
        /// Обработчик события изменения состояния списка товаров и самих товаров.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргумент события.</param>
        private void ItemsTab_ItemChanged(object sender, EventArgs e)
        {
            cartsTab1.RefreshData();
            ordersTab1.RefreshDate();
        }
    }
}
