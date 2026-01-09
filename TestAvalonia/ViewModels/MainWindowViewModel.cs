
using System.Windows.Input;
using ReactiveUI;
using TestAvalonia.Services;

namespace TestAvalonia.ViewModels;

public class MainWindowViewModel : ViewModelBase {
    private object? _content;
    public object? Content {
        get {
            return _content;
        }
        set {
            this.RaiseAndSetIfChanged(ref _content, value);
        }
    }
    
    public ICommand? FirstScreenCommand { get; }
    public ICommand? SecondScreenCommand { get; }
    
    public MainWindowViewModel() { }

    public MainWindowViewModel(HelloWorldService service) {
        GoToFirstScreen();
        
        FirstScreenCommand = ReactiveCommand.Create(GoToFirstScreen);
        SecondScreenCommand = ReactiveCommand.Create(GoToSecondScreen);
    }

    public void GoToFirstScreen() {
        Content = new MainPageViewModel();
    }
    
    public void GoToSecondScreen() {
        Content = new SecondPageViewModel();
    }
}