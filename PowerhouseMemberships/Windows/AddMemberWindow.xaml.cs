using System.Windows;

namespace PowerhouseMemberships.Windows;

public partial class AddMemberWindow : Window
{
    public AddMemberWindow()
    {
        InitializeComponent();
    }

    private void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        var name = NameBox.Text;
        var surname = SurnameBox.Text;
        var months = int.Parse((MembershipBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "1");
        var startDate = DateTime.Today.ToString("yyyy-MM-dd");

        Database.Database.AddMember(name, surname, startDate, months);

        MessageBox.Show(this, "Member added!");
        Close();
    }
}