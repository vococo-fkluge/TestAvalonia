using System;

namespace TestAvalonia.Services;

public class HelloWorldService {
    public HelloWorldService(IServiceProvider services) {
        
    }
    
    public void DoSomething() {
        Console.WriteLine("Hello World!");
    }
}