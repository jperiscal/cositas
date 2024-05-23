//https://learn.microsoft.com/es-es/dotnet/framework/ui-automation/ui-automation-overview
//https://github.com/microsoft/WPF-Samples/blob/main/Accessibility/WindowMove/WindowMove.cs
//https://learn.microsoft.com/en-us/answers/questions/553509/how-to-fix-system-badimageformatexception
using System.Windows.Automation;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//System.Windows.Automation.Automation.AddAutomationFocusChangedEventHandler(OnFocusChanged);
Automation.AddStructureChangedEventHandler(
    AutomationElement.RootElement,
    TreeScope.Children,
    new StructureChangedEventHandler((object sender, System.Windows.Automation.StructureChangedEventArgs e) =>
        {
            System.Windows.Automation.AutomationElement? element = sender as AutomationElement;
            Console.WriteLine(element.Current.Name+"  "+ element.Current.ProcessId);
        })
    );

Console.ReadKey();
Automation.RemoveAllEventHandlers();
