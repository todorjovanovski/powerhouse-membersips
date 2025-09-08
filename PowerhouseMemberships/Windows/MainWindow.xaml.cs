using System.Windows;
using System.Windows.Controls;
using PowerhouseMemberships.Database;

namespace PowerhouseMemberships.Windows;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private List<Member> _allMembers = [];

    public MainWindow()
    {
        InitializeComponent();
        Database.Database.Initialize();
        LoadMembers();
    }

    private void LoadMembers()
    {
        _allMembers = Database.Database.GetMembers();
        MembersGrid.ItemsSource = _allMembers;
        Database.Database.BackupDatabase();
    }
    
    private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        var query = SearchBox.Text.Trim().ToLower();

        if (string.IsNullOrWhiteSpace(query))
        {
            MembersGrid.ItemsSource = _allMembers;
        }
        else
        {
            MembersGrid.ItemsSource = _allMembers
                .Where(m =>
                    m.Id.ToString().Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                    m.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                    m.Surname.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                    $"{m.Name} {m.Surname}".Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                    $"{m.Surname} {m.Name}".Contains(query, StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }
    }


    private void AddMemberButton_Click(object sender, RoutedEventArgs e)
    {
        var addWindow = new AddMemberWindow
        {
            Owner = this
        };
        addWindow.ShowDialog();
        LoadMembers();
    }
    
    private void Renew_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as System.Windows.Controls.Button;
        var memberId = (int)button!.Tag;

        var renewWindow = new RenewWindow(memberId)
        {
            Owner = this
        };
        renewWindow.ShowDialog();
        LoadMembers();
    }
    
    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as System.Windows.Controls.Button;
        var memberId = (string)button!.Tag;

        var result = MessageBox.Show(
            "Are you sure you want to delete this member?",
            "Confirm Delete",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            Database.Database.DeleteMember(memberId);
            LoadMembers();
        }
    }
    
    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        string memberId = (string)button!.Tag;

        var member = _allMembers.FirstOrDefault(m => m.Id == memberId);
        if (member == null) return;

        var editWindow = new EditMemberWindow(member)
        {
            Owner = this
        };
        if (editWindow.ShowDialog() == true)
        {
            LoadMembers();
        }
    }

}