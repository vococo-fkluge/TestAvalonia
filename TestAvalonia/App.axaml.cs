using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using TestAvalonia.Services;
using TestAvalonia.ViewModels;
using TestAvalonia.Views;

namespace TestAvalonia;

public partial class App : Application {
    public IServiceProvider Services { get; private set; }
    
    public override void Initialize() {
        AvaloniaXamlLoader.Load(this);
        
        Services = new ServiceCollection()
            .AddSingleton<MainWindowViewModel>()
            .AddTransient<HelloWorldService>()
            .BuildServiceProvider();
    }

    public override void OnFrameworkInitializationCompleted() {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) {
            var viewModel = Services.GetRequiredService<MainWindowViewModel>();
            desktop.MainWindow = new MainWindow {
                DataContext = viewModel,
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}