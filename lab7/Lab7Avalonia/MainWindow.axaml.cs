using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Lab7Avalonia;

public partial class MainWindow : Window
{
    private int _testClickCount = 0;
    
    // Елементи інтерфейсу
    private readonly TextBlock _statusText;
    private readonly TextBlock _testResultText;

    public MainWindow()
    {
        // Налаштування головного вікна
        Title = "Лабораторна робота №7 (Pure C#)";
        Width = 450;
        Height = 300;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        // Створення елементів
        _statusText = new TextBlock
        {
            Text = "Статус: Очікування запуска...",
            FontSize = 14,
            FontWeight = FontWeight.Bold,
            TextWrapping = TextWrapping.Wrap
        };

        var syncButton = new Button
        {
            Content = "Синхронно",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Padding = new Thickness(10)
        };
        syncButton.Click += OnSyncButtonClick;

        var asyncButton = new Button
        {
            Content = "Асинхронно",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Padding = new Thickness(10)
        };
        asyncButton.Click += OnAsyncButtonClick;

        var separator = new Separator { Background = Brushes.Gray };

        var testButton = new Button
        {
            Content = "Тест реактивності UI",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            Padding = new Thickness(10)
        };
        testButton.Click += OnTestButtonClick;

        _testResultText = new TextBlock
        {
            Text = "Тест кліків: 0",
            FontSize = 14,
            Foreground = Brushes.Green,
            HorizontalAlignment = HorizontalAlignment.Center
        };

        // Збираємо все в один вертикальний контейнер (StackPanel)
        var stackPanel = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 15
        };
        
        stackPanel.Children.Add(_statusText);
        stackPanel.Children.Add(syncButton);
        stackPanel.Children.Add(asyncButton);
        stackPanel.Children.Add(separator);
        stackPanel.Children.Add(testButton);
        stackPanel.Children.Add(_testResultText);

        // Встановлюємо контейнер як єдиний вміст вікна
        Content = stackPanel;
    }

    private void OnSyncButtonClick(object? sender, RoutedEventArgs e)
    {
        _statusText.Text = "Статус: Обробка файлів синхронно...";
        
        Stopwatch sw = Stopwatch.StartNew();
        ProcessInputFilesSync();
        sw.Stop();
        
        _statusText.Text = $"Статус: Синхронно завершено за: {sw.ElapsedMilliseconds} мс";
    }

    private void ProcessInputFilesSync()
    {
        ProcessFileSync("input1.txt");
        ProcessFileSync("input2.txt");
        ProcessFileSync("input3.txt");
    }

    private void ProcessFileSync(string path)
    {
        if (!File.Exists(path)) return;
        string text = File.ReadAllText(path);
        double[] numbers = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();
        double sum = numbers.Sum();
    }

    private async void OnAsyncButtonClick(object? sender, RoutedEventArgs e)
    {
        _statusText.Text = "Статус: Обробка файлів асинхронно...";
        
        Stopwatch sw = Stopwatch.StartNew();
        await Task.WhenAll(
            ProcessFileAsync("input1.txt"),
            ProcessFileAsync("input2.txt"),
            ProcessFileAsync("input3.txt")
        );
        sw.Stop();
        
        _statusText.Text = $"Статус: Асинхронно завершено за: {sw.ElapsedMilliseconds} мс";
    }

    private async Task ProcessFileAsync(string path)
    {
        if (!File.Exists(path)) return;
        string text = await File.ReadAllTextAsync(path);
        await Task.Run(() =>
        {
            double[] numbers = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();
            double sum = numbers.Sum();
        });
    }

    private void OnTestButtonClick(object? sender, RoutedEventArgs e)
    {
        _testClickCount++;
        _testResultText.Text = $"Тест кліків: {_testClickCount}";
    }
}