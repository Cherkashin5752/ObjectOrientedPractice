using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Service;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Хранит Id, именование, информацию и стоимость товара.
    /// </summary>
    public class Item : ICloneable, IEquatable<Item>, IComparable<Item>
    {
        /// <summary>
        /// Счётчик для генерации уникальных Id.
        /// </summary>
        static private int _idCounter;

        /// <summary>
        /// Именование товара.
        /// </summary>>
        private string _name;

        /// <summary>
        /// Информация о товаре.
        /// </summary>
        private string _info;

        /// <summary>
        /// Стоимость товара.
        /// </summary>
        private double _cost;

        /// <summary>
        /// Событие, оповещающее о изменении именования товара.
        /// </summary>
        public event EventHandler NameChanged;

        /// <summary>
        /// Событие, оповещающее о изменении стоимости товара.
        /// </summary>
        public event EventHandler CostChanged;

        /// <summary>
        /// Событие, оповещающее о изменении информации о товаре.
        /// </summary>
        public event EventHandler InfoChanged;

        /// <summary>
        /// Возвращает Id товара.
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Возвращает и задаёт именование товара.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                if (_name == value) return;

                ValueValidator.AssertStringOnLength(value, 200, "Name");

                _name = value;
                NameChanged?.Invoke(this, null);
            }
        }

        /// <summary>
        /// Возвращает и задаёт информацию о товаре.
        /// </summary>
        public string Info
        {
            get { return _info; }
            set
            {
                if (_info == value) return;

                ValueValidator.AssertStringOnLength(value, 1000, "Info");

                _info = value;
                InfoChanged?.Invoke(this, null);
            }
        }

        /// <summary>
        /// Возвращает и задаёт стоимость товара.
        /// </summary>
        public double Cost
        {
            get { return _cost; }
            set
            {
                if (_cost == value) return;

                ValueValidator.ValueInRange(value, 0.0, 100000.0, "Cost");

                _cost = value;
                CostChanged?.Invoke(this, null);
            }
        }

        /// <summary>
        /// Возвращает и задаёт категорию товара.
        /// </summary>
        public ProductCategory Category { get; set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Item"/> с дефолтными значениям.
        /// </summary>
        public Item()
        {
            Id = _idCounter++;
            Name = "Default";
            Info = "Default";
            Cost = 0;
            Category = ProductCategory.Default;
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Item"/>.
        /// </summary>
        /// <param name="name">Название товара</param>
        /// <param name="info">Информация о товаре</param>
        /// <param name="cost">Стоимость товара</param>
        /// <param name="category">Категория товара</param>
        public Item(string name, string info, double cost, ProductCategory category)
        {
            Id = _idCounter++;
            Name = name;
            Info = info;
            Cost = cost;
            Category = category;
        }

        /// <summary>
        /// Устанавливает _idCounter.
        /// </summary>
        /// <param name="maxId">Наибольший Id в сериализованных файлах</param>
        static public void SetIdCounter(int maxId)
        {
            _idCounter = ++maxId;
        }
    
        /// <summary>
        /// Создаёт копию текущего товара.
        /// </summary>
        /// <returns>экземпляр класса <see cref="Item"></returns>
        public object Clone()
        {
            return new Item(this.Name, this.Info, this.Cost, this.Category);
        }

        /// <summary>
        /// Проверяет, равны ли состояния двух различных товаров.
        /// </summary>
        /// <param name="item">Второй товар, с которым происходит сравнение.</param>
        /// <returns>true, если состояния равно, иначе false.</returns>
        public bool Equals(Item item)
        {
            if (item == null) return false;

            if (Address.ReferenceEquals(this, item)) return true;

            if (this.Name == item.Name && this.Cost == item.Cost &&
                this.Info == item.Info && this.Category == item.Category)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Проверяет, какой из товаров больше.
        /// </summary>
        /// <param name="item">Товар, с которым происходит сравнение.</param>
        /// <returns>0, если товары равно, 1 если первый больше, -1 если второй больше.</returns>
        public int CompareTo(Item item)
        {
            if (item == null) return 1;

            if (Item.ReferenceEquals(this, item)) return 0;

            if (this.Cost > item.Cost) return 1;

            if (this.Cost == item.Cost) return 0;

            return -1;
        }
    }
}
