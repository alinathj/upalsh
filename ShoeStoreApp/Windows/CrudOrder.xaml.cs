using System;
using System.Linq;
using System.Windows;
using ShoeStoreApp.Classes;

namespace ShoeStoreApp.Windows
{
    public partial class CrudOrder : Window
    {
        private int? editOrderId = null;

        public CrudOrder(int? orderId = null)
        {
            InitializeComponent();
            editOrderId = orderId;
            LoadComboBoxes();

            if (editOrderId != null)
            {
                Title = "Редактирование заказа";
                TxtOrderId.Text = editOrderId.ToString();
                LoadData();
            }
            else
            {
                Title = "Добавление заказа";
                TxtOrderId.Text = (Core.Context.Orders.Count() + 1).ToString();
                DpOrderDate.SelectedDate = DateTime.Today;
                DpDeliveryDate.SelectedDate = DateTime.Today.AddDays(3);

                if (CmbStatus.Items.Count > 0) CmbStatus.SelectedIndex = 0;
                if (CmbPickupPoint.Items.Count > 0) CmbPickupPoint.SelectedIndex = 0;
            }
        }

        private void LoadComboBoxes()
        {
            CmbStatus.ItemsSource = Core.Context.OrderStatuses.ToList();
            CmbPickupPoint.ItemsSource = Core.Context.PickupPoints.ToList();
        }

        private void LoadData()
        {
            var o = Core.Context.Orders.FirstOrDefault(x => x.OrderID == editOrderId);
            if (o == null) return;

            DpOrderDate.SelectedDate = o.OrderDate;
            DpDeliveryDate.SelectedDate = o.DeliveryDate;
            CmbStatus.SelectedValue = o.StatusID;
            CmbPickupPoint.SelectedValue = o.PickupPointID;

        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DpDeliveryDate.SelectedDate == null ||
                    CmbStatus.SelectedValue == null ||
                    CmbPickupPoint.SelectedValue == null)
                {
                    MessageBox.Show("Заполните все поля заказа!");
                    return;
                }

                if (DpOrderDate.SelectedDate != null && DpDeliveryDate.SelectedDate < DpOrderDate.SelectedDate)
                {
                    MessageBox.Show("Дата выдачи не может быть раньше даты заказа!");
                    return;
                }

                Orders o;
                if (editOrderId == null)
                {
                    o = new Orders();
                    Core.Context.Orders.Add(o);
                }
                else
                {
                    o = Core.Context.Orders.FirstOrDefault(x => x.OrderID == editOrderId);
                }

                o.OrderDate = DpOrderDate.SelectedDate;
                o.DeliveryDate = DpDeliveryDate.SelectedDate.Value;
                o.StatusID = (int)CmbStatus.SelectedValue;
                o.PickupPointID = (int)CmbPickupPoint.SelectedValue;

                Core.Context.SaveChanges();

                var existingItems = Core.Context.OrderItems.Where(i => i.OrderID == o.OrderID).ToList();
                if (existingItems.Any())
                    Core.Context.OrderItems.RemoveRange(existingItems);

                Core.Context.OrderItems.Add(new OrderItems
                {
                    OrderID = o.OrderID,
                });

                Core.Context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения заказа: " + ex.Message, "Ошибка");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}