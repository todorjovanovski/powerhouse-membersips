using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using PowerhouseMemberships.Database;

namespace PowerhouseMemberships.Windows;

public partial class EditMemberWindow : Window
{
    private readonly Member _member;

    public EditMemberWindow(Member member)
    {
        InitializeComponent();
        _member = member;
        LoadMemberData();
    }

    private void LoadMemberData()
    {
        IdBox.Text = _member.Id;
        NameBox.Text = _member.Name;
        SurnameBox.Text = _member.Surname;
        StartDatePicker.SelectedDate = DateTime.Parse(_member.StartDate);
        MembershipBox.SelectedItem = MembershipBox.Items.Cast<ComboBoxItem>()
            .FirstOrDefault(i => i.Content.ToString() == _member.MembershipMonths.ToString());
        PriceBox.Text = _member.PricePaid.ToString(CultureInfo.InvariantCulture);
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        string name = NameBox.Text.Trim();
        string surname = SurnameBox.Text.Trim();
        DateTime startDate = StartDatePicker.SelectedDate ?? DateTime.Today;
        int months = int.Parse((MembershipBox.SelectedItem as ComboBoxItem)!.Content.ToString()!);

        if (!double.TryParse(PriceBox.Text, out double pricePaid))
        {
            MessageBox.Show("Please enter a valid price.");
            return;
        }

        try
        {
            Database.Database.UpdateMember(_member.Id, name, surname, startDate.ToLongDateString(), months, pricePaid);
            this.DialogResult = true;
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating member: " + ex.Message);
        }
    }
}
