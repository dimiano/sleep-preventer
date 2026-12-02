using System;
using System.Windows.Input;
using SleepPreventer.Commands;
using SleepPreventer.Tools;
using SleepPreventer.Views;

namespace SleepPreventer.ViewModels;

public class MainViewModel(IMainWindow mainWindow) : ViewModelBase
{
    private DateTime _updateDateTime = DateTime.Now;
    private string _status;
    private bool _isEnabled = true;
    private bool _isKeepTeamsOnline = true;
    private int _updateInterval;
    private int _dataLength;

    private ICommand _showHideMainWindowCommand;
    private ICommand _updateInfoCommand;
    private ICommand _closeAppCommand;
    private ICommand _openSettingsCommand;

    public DateTime UpdateDateTime
    {
        get => _updateDateTime;
        set => SetProperty(ref _updateDateTime, value);
    }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public bool Enabled
    {
        get => _isEnabled;
        set => SetProperty(ref _isEnabled, value);
    }
    
    public bool KeepTeamsOnline
    {
        get => _isKeepTeamsOnline;
        set => SetProperty(ref _isKeepTeamsOnline, value);
    }

    public int UpdateInterval
    {
        get => _updateInterval;
        set => SetProperty(ref _updateInterval, value);
    }

    public int DataLength
    {
        get => _dataLength;
        set => SetProperty(ref _dataLength, value);
    }

    public string Url { get; set; } = string.Empty;

    public static string[] KeyCodes => [.. Enum.GetNames<KeyboardPInvoke.KeyCode>()];
    public KeyboardPInvoke.KeyCode SelectedKey { get; set; }

    public string SelectedKeyItem
    {
        get => Enum.GetName(SelectedKey);
        set
        {
            SelectedKey = Enum.Parse<KeyboardPInvoke.KeyCode>(value);
        }
    }

    public ICommand CloseAppCommand => _closeAppCommand ??= new RelayCommand(_ => mainWindow.CloseApp());

    public ICommand UpdateInfoCommand => _updateInfoCommand ??= new RelayCommand(_ => mainWindow.UpdateSettings());

    public ICommand ShowHideMainWindowCommand => _showHideMainWindowCommand ??= new RelayCommand(o =>
    {
        var isForceShow = Convert.ToBoolean(o);
        mainWindow.ToggleWindowVisibility(isForceShow);
    });

    public ICommand OpenSettingsCommand => _openSettingsCommand ??= new RelayCommand(_ => mainWindow.OpenSettings());

}
