using Microsoft.VisualBasic.CompilerServices;

namespace AvaloniaFMS.ViewModels;
using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Utils;
using ReactiveUI;
public partial class MainWindowViewModel : ViewModelBase
{
    public string Greeting { get; } = "Welcome to Avalonia!";
    public ICommand StartMonitorCommand { get; }
    public MainWindowViewModel()
    {
        Console.WriteLine("hello world");
        StartMonitorCommand = ReactiveCommand.Create(StartMonitor);
    }
    private void StartMonitor()
    {
        Console.WriteLine("启动监控（VM）");
        // TODO: 启动定时请求矿机状态
    }
    
    public async Task LoadAsync()
    {

        var result = await MinerUtils.CgminerSummaryAsync("10.1.1.1");
        Console.WriteLine(result);
    }
}