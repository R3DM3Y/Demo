using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Demo2.Context;
using Demo2.Models;
using MsBox.Avalonia;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo2;

public partial class AddEditWindow : Window
{
    User _user;
    Tovar _tovar;
    public AddEditWindow()
    {
        InitializeComponent();
    }
    public AddEditWindow(TovarWindow tovarWindow, User user)
    {
        InitializeComponent();
        PullBox();
        _user = user;
        IdBox.IsVisible = false;
        DeleteButton.IsVisible = false;

        SaveButton.Content = "Добавить товар";
        SaveButton.Click += SaveClick;

        DataContext = new Tovar();
    }
    public AddEditWindow(Tovar tovar, TovarWindow tovarWindow, User user)
    {
        InitializeComponent();
        PullBox();
        _user = user;
        _tovar = tovar;
        IdBox.IsVisible = true;

        SaveButton.Content = "Сохранить изменения";
        SaveButton.Click += SaveClick1;

        DataContext = tovar;

        CategoryBox.SelectedItem = tovar.Category.Categoryname;
        ManufacturerBox.SelectedItem = tovar.Manufacturer.Manufacturername;
        SupplierBox.SelectedItem = tovar.Supplier.Suppliername;
    }

    public void PullBox()
    {
        var context = new PostgresContext();

        CategoryBox.ItemsSource = context.Categories.Select(x => x.Categoryname).ToList();
        ManufacturerBox.ItemsSource = context.Manufacturers.Select(x => x.Manufacturername).ToList();
        SupplierBox.ItemsSource = context.Suppliers.Select(x => x.Suppliername).ToList();
    }

    private void BackClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        TovarWindow tovarWindow = new TovarWindow(_user);
        tovarWindow.Show();
        this.Close();
    }

    private async void SaveClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var tovar = DataContext as Tovar;
        StringBuilder errors = new StringBuilder();

        if (string.IsNullOrWhiteSpace(tovar.Tovarname))
            errors.AppendLine("Не заполненно название товара");
        if (CategoryBox.SelectedIndex == -1)
            errors.AppendLine("Не выбрана категория");
        if (string.IsNullOrWhiteSpace(tovar.Discription))
            errors.AppendLine("Не заполненно описание товара");
        if (ManufacturerBox.SelectedIndex == -1)
            errors.AppendLine("Не выбран производитель");
        if (SupplierBox.SelectedIndex == -1)
            errors.AppendLine("Не выбран поставщик");
        if (tovar.Price <= 0 || tovar.Price == null)
            errors.AppendLine("Не заполнена цена");
        if (string.IsNullOrWhiteSpace(tovar.Edinica))
            errors.AppendLine("Не заполнена единица измерения");
        if (tovar.Countinstock < 0 || tovar.Countinstock == null)
            errors.AppendLine("Не заполнено количество на складе");
        if (tovar.Discount < 0 || tovar.Discount == null)
            errors.AppendLine("Не заполнена скидка");

        if (errors.Length > 0)
        {
            var message = MessageBoxManager.GetMessageBoxStandard("Ошибка", errors.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await message.ShowAsync();
            return;
        }

        var context = new PostgresContext();

        var maxId = context.Tovars.Any() ? context.Tovars.Max(x => x.Tovarid) : 0;
        tovar.Tovarid = maxId + 1;
        tovar.Articul = DateTime.Now.ToString();
        tovar.Category = context.Categories.FirstOrDefault(x => x.Categoryname == CategoryBox.SelectedItem.ToString());
        tovar.Manufacturer = context.Manufacturers.FirstOrDefault(x => x.Manufacturername == ManufacturerBox.SelectedItem.ToString());
        tovar.Supplier = context.Suppliers.FirstOrDefault(x => x.Suppliername == SupplierBox.SelectedItem.ToString());
        context.Tovars.Add(tovar);

        context.SaveChanges();

        TovarWindow tovarWindow = new TovarWindow(_user);
        tovarWindow.Show();
        this.Close();
    }
    private async void SaveClick1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var tovar = DataContext as Tovar;
        StringBuilder errors = new StringBuilder();

        if (string.IsNullOrWhiteSpace(tovar.Tovarname))
            errors.AppendLine("Не заполненно название товара");
        if (CategoryBox.SelectedIndex == -1)
            errors.AppendLine("Не выбрана категория");
        if (string.IsNullOrWhiteSpace(tovar.Discription))
            errors.AppendLine("Не заполненно описание товара");
        if (ManufacturerBox.SelectedIndex == -1)
            errors.AppendLine("Не выбран производитель");
        if (SupplierBox.SelectedIndex == -1)
            errors.AppendLine("Не выбран поставщик");
        if (tovar.Price <= 0 || tovar.Price == null)
            errors.AppendLine("Не заполнена цена");
        if (string.IsNullOrWhiteSpace(tovar.Edinica))
            errors.AppendLine("Не заполнена единица измерения");
        if (tovar.Countinstock < 0 || tovar.Countinstock == null)
            errors.AppendLine("Не заполнено количество на складе");
        if (tovar.Discount < 0 || tovar.Discount == null)
            errors.AppendLine("Не заполнена скидка");

        if (errors.Length > 0)
        {
            var message = MessageBoxManager.GetMessageBoxStandard("Ошибка", errors.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await message.ShowAsync();
            return;
        }

        var context = new PostgresContext();

        
        tovar.Category = context.Categories.FirstOrDefault(x => x.Categoryname == CategoryBox.SelectedItem.ToString());
        tovar.Manufacturer = context.Manufacturers.FirstOrDefault(x => x.Manufacturername == ManufacturerBox.SelectedItem.ToString());
        tovar.Supplier = context.Suppliers.FirstOrDefault(x => x.Suppliername == SupplierBox.SelectedItem.ToString());
        context.Tovars.Update(tovar);

        context.SaveChanges();

        TovarWindow tovarWindow = new TovarWindow(_user);
        tovarWindow.Show();
        this.Close();
    }

    private async void DeleteClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var context = new PostgresContext();
        var tovar = context.Tovars.FirstOrDefault(x => x.Tovarid == _tovar.Tovarid);

        if (tovar != null)
        {
            var message = MessageBoxManager.GetMessageBoxStandard("Внимание", "Вы точно хотите удалить данный товар?", MsBox.Avalonia.Enums.ButtonEnum.YesNo, MsBox.Avalonia.Enums.Icon.Question);
            var result = await message.ShowAsync();

            if (result == MsBox.Avalonia.Enums.ButtonResult.Yes)
            {
                context.Tovars.Remove(tovar);
                context.SaveChanges();

                var tovarWindow = new TovarWindow(_user);
                tovarWindow.Show();
                this.Close();
            }
        }
    }
}