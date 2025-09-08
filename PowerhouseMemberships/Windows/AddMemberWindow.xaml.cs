using System.Windows;
using System.Windows.Controls;

namespace PowerhouseMemberships.Windows;

public partial class AddMemberWindow : Window
{
    public AddMemberWindow()
    {
        InitializeComponent();
    }

    private void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        string id = IdBox.Text;
        string name = NameBox.Text.Trim();
        string surname = SurnameBox.Text.Trim();
        DateTime startDate = StartDatePicker.SelectedDate ?? DateTime.Today;
        int months = int.Parse((MembershipBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? string.Empty);

        if (!double.TryParse(PriceBox.Text, out double pricePaid))
        {
            MessageBox.Show("Please enter a valid price.");
            return;
        }

        try
        {
            Database.Database.AddMember(id, name, surname, startDate.ToString("yyyy-MM-dd"), months, pricePaid);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error adding member: " + ex.Message);
        }
    }

}