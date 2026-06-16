using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Demo2.Context;
using Demo2.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Demo2;

public partial class TovarWindow : Window
{
    User _user;
    public TovarWindow()
    {
        InitializeComponent();
        GetInfo();
        _user = null;
        FioBlock.Text = "Гость";

        SearchBox.IsVisible = false;
        SortBox.IsVisible = false;
        FilterBox.IsVisible = false;
        AddButton.IsVisible = false;
    }

    public TovarWindow(User user)
    {
        InitializeComponent();
        GetInfo();
        PullComboBox();
        _user = user;
        FioBlock.Text = user.Fullname;

        switch (user.Roleid)
        {
            case 1:
                SearchBox.IsVisible = true;
                SortBox.IsVisible = true;
                FilterBox.IsVisible = true;
                AddButton.IsVisible = true;
                break;
            case 2:
                SearchBox.IsVisible = true;
                SortBox.IsVisible = true;
                FilterBox.IsVisible = true;
                AddButton.IsVisible = false;
                break;
            case 3:
                SearchBox.IsVisible = false;
                SortBox.IsVisible = false;
                FilterBox.IsVisible = false;
                AddButton.IsVisible = false;
                break;
        }
    }

    public void PullComboBox()
    {
        var context = new PostgresContext();

        var listManufacturer = context.Manufacturers.Select(x => x.Manufacturername).ToList();

        listManufacturer.Add("Все производители");

        FilterBox.ItemsSource = listManufacturer.OrderByDescending(x => x == "Все производители");
    }


    public void GetInfo()
    {
        var context = new PostgresContext();

        var TovarList = context.Tovars.Include(x => x.Manufacturer).Include(x => x.Supplier).Include(x => x.Category).ToList();

        if(!string.IsNullOrWhiteSpace(SearchBox.Text))
        {
            TovarList = TovarList.Where(x =>
            x.Category.Categoryname.ToLower().Contains(SearchBox.Text.ToLower()) ||
            x.Tovarname.ToLower().Contains(SearchBox.Text.ToLower()) ||
            x.Discription.ToLower().Contains(SearchBox.Text.ToLower()) ||
            x.Manufacturer.Manufacturername.ToLower().Contains(SearchBox.Text.ToLower()) ||
            x.Supplier.Suppliername.ToLower().Contains(SearchBox.Text.ToLower())).ToList();
        }

        switch(SortBox.SelectedIndex)
        {
            case 1:
                TovarList = TovarList.OrderBy(x => x.Countinstock).ToList();
                break;
            case 2:
                TovarList = TovarList.OrderByDescending(x => x.Countinstock).ToList();
                break;
            case 3:
                TovarList = TovarList.OrderBy(x => x.Price).ToList();
                break;
            case 4:
                TovarList = TovarList.OrderByDescending(x => x.Price).ToList();
                break;
            case 5:
                TovarList = TovarList.OrderBy(x => x.Discount).ToList();
                break;
            case 6:
                TovarList = TovarList.OrderByDescending(x => x.Discount).ToList();
                break;
        }

        if(FilterBox.SelectedIndex != -1 && FilterBox.SelectedIndex != 0)
        {
            TovarList = TovarList.Where(x => x.Manufacturer.Manufacturername == FilterBox.SelectedItem.ToString()).ToList();
        }

        TovarListBox.ItemsSource = TovarList;
    }

    private void BackClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainWindow mainWindow = new MainWindow();
        mainWindow.Show();
        this.Close();
    }

    private void SearchBoxKeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        GetInfo();
    }

    private void SortBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        GetInfo();
    }

    private void AddClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AddEditWindow addEditWindow = new AddEditWindow(this, _user);
        addEditWindow.Show();
        this.Close();
    }

    private void TovarListBoxSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var tovar = TovarListBox.SelectedItem as Tovar;

        if (tovar != null)
        {
            AddEditWindow addEditWindow = new AddEditWindow(tovar, this, _user);
            addEditWindow.Show();
            this.Close();
        }
    }
}