
## `AutostartDemo.cs`

```csharp
using System;
using Microsoft.Win32;

class Program
{
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string Name = "DemoNotepad";
    const string Target = @"C:\Windows\System32\notepad.exe";

    static void Main(string[] args)
    {
        string action = args.Length > 0 ? args[0].ToLower() : "list";

        using (var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true))
        {
            if (key == null)
            {
                Console.WriteLine("Run key not found");
                return;
            }

            switch (action)
            {
                case "add":
                    key.SetValue(Name, Target);
                    Console.WriteLine($"Added: HKCU\\{RunKey}\\{Name} = {Target}");
                    break;

                case "remove":
                    key.DeleteValue(Name, throwOnMissingValue: false);
                    Console.WriteLine($"Removed: HKCU\\{RunKey}\\{Name}");
                    break;

                case "list":
                default:
                    foreach (var v in key.GetValueNames())
                        Console.WriteLine($"{v} = {key.GetValue(v)}");
                    break;
            }
        }
    }
}
