using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;
using System.Windows.Threading;

namespace JamSpace.Admin.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly BookingViewModel _bookingViewModel;
    private readonly MasterFilesViewModel _masterFilesViewModel;
    private readonly CalendarViewModel _calendarViewModel;
    private readonly DashboardViewModel _dashboardViewModel;
    private readonly DispatcherTimer _clockTimer;

    public ISnackbarMessageQueue MessageQueue { get; }

    [ObservableProperty] private object? _currentView;
    [ObservableProperty] private string _pageTitle = "Dashboard";
    [ObservableProperty] private string _activePage = "Dashboard";
    [ObservableProperty] private string _currentTime = DateTime.Now.ToString("dddd, MMMM dd  •  h:mm tt");

    public MainViewModel(
        BookingViewModel bookingViewModel,
        MasterFilesViewModel masterFilesViewModel,
        CalendarViewModel calendarViewModel,
        DashboardViewModel dashboardViewModel,
        ISnackbarMessageQueue messageQueue)
    {
        _bookingViewModel = bookingViewModel;
        _masterFilesViewModel = masterFilesViewModel;
        _calendarViewModel = calendarViewModel;
        _dashboardViewModel = dashboardViewModel;
        MessageQueue = messageQueue;

        // Live clock - ticks every second
        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += (_, _) =>
            CurrentTime = DateTime.Now.ToString("dddd, MMMM dd  •  h:mm:ss tt");
        _clockTimer.Start();

        NavigateToDashboard();
    }

    [RelayCommand]
    private void NavigateToDashboard()
    {
        PageTitle = "Dashboard";
        ActivePage = "Dashboard";
        CurrentView = _dashboardViewModel;
    }

    [RelayCommand]
    private void NavigateToCalendar()
    {
        PageTitle = "Daily Calendar";
        ActivePage = "Calendar";
        CurrentView = _calendarViewModel;
    }

    [RelayCommand]
    private void NavigateToBookings()
    {
        PageTitle = "Manual Booking";
        ActivePage = "Booking";
        CurrentView = _bookingViewModel;
    }

    [RelayCommand]
    private void NavigateToMasterFiles()
    {
        PageTitle = "Master Files";
        ActivePage = "MasterFiles";
        CurrentView = _masterFilesViewModel;
    }
}
