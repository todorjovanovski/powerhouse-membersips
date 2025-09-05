using System.Windows;

namespace PowerhouseMemberships.Windows;

public partial class RenewWindow : Window
{
    private readonly int _memberId;
    public RenewWindow(int memberId)
    {
        InitializeComponent();
        _memberId = memberId;
    }

    private void Renew_Click(object sender, RoutedEventArgs e)
    {
        var months = int.Parse((RenewBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "1");
        var startDate = DateTime.Today.ToString("yyyy-MM-dd");

        Database.Database.UpdateMembership(_memberId, startDate, months);

        MessageBox.Show("Membership renewed!");
        Close();
    }
}