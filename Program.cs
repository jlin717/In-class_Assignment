// See https://aka.ms/new-console-template for more information
using System.Diagnostics;

Console.WriteLine("Hello World!");

Console.WriteLine("What is your name?");
string userName = Console.ReadLine() ?? string.Empty;

Console.WriteLine($"Nice to meet you, {userName}!");
Console.WriteLine("How are you doing today?");
string response = Console.ReadLine() ?? string.Empty;
Console.WriteLine($"I'm glad to hear that you're {response}.");

Console.WriteLine("What is your favorite color?");
string color = Console.ReadLine() ?? string.Empty;
Console.WriteLine($"Wow! {color} is a beautiful color!");

Console.WriteLine("What is your favorite animal?");
string animal = Console.ReadLine() ?? string.Empty;
Console.WriteLine($"{animal} are very cool animals!");

Console.WriteLine("What is your favorite hobby?");
string hobby = Console.ReadLine() ?? string.Empty;
Console.WriteLine($"{hobby} sounds like a lot of fun!");

Console.WriteLine($"Thank you for sharing a bit about yourself, {userName}. It was nice talking to you!");
Console.WriteLine("Press any key to exit.");
Console.ReadKey();
