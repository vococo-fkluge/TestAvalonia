using System.Windows.Input;
using ReactiveUI;
using TestAvalonia.Services;

namespace TestAvalonia.ViewModels;

public class MainPageViewModel : ViewModelBase {
    
    private readonly HelloWorldService? _service;
    public ICommand? DoSomethingCommand { get; }

    public MainPageViewModel() {
        
    }

    public MainPageViewModel(HelloWorldService service) {
        _service = service;
        
        DoSomethingCommand = ReactiveCommand.Create(DoSomething);
    }

    public void DoSomething() {
        _service!.DoSomething();
    }
}