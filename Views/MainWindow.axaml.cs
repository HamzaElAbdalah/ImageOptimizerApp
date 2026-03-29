using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using ImageOptimizerApp.Models;
using Avalonia.Platform;
using Avalonia.Interactivity;


namespace ImageOptimizerApp.Views;

public partial class MainWindow : Window
{
    private string? _selectedSourcePath;
    private readonly ImageProcessor _processor = new ImageProcessor();

    public MainWindow()
    {
        InitializeComponent();
        this.Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://ImageOptimizerApp/Assets/logo.png")));

        var selectBtn = this.FindControl<Button>("SelectFolderButton");
        if (selectBtn != null) selectBtn.Click += OnSelectFolderClicked;

        var startBtn = this.FindControl<Button>("StartButton");
        if (startBtn != null) startBtn.Click += OnStartOptimizationClicked;
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private async void OnSelectFolderClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        var statusMsg = this.FindControl<TextBlock>("StatusMessage");

        if (topLevel != null)
        {
            var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "Select Images Folder",
                AllowMultiple = false
            });

            if (folders.Any())
            {
                _selectedSourcePath = folders[0].Path.LocalPath;
                if (statusMsg != null) statusMsg.Text = "Folder selected successfully";
                await ShowSuccessDialog("Success", "Folder selected successfully!");
            }
        }
    }

    private async void OnStartOptimizationClicked(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_selectedSourcePath))
        {
            await ShowErrorDialog("Error", "Please select an images folder first");
            return;
        }

        string destinationPath = System.IO.Path.Combine(_selectedSourcePath, "Optimized_Images");
        
        var qualitySlider = this.FindControl<Slider>("QualitySlider");
        int quality = qualitySlider != null ? (int)qualitySlider.Value : 80;
        
        var progressBar = this.FindControl<ProgressBar>("WorkProgress");
        var statusMsg = this.FindControl<TextBlock>("StatusMessage");

        try 
        {
            if (statusMsg != null) statusMsg.Text = "Processing images...";
            
            await _processor.ProcessFolderAsync(_selectedSourcePath, destinationPath, quality, (percentage) => 
            {
                Avalonia.Threading.Dispatcher.UIThread.Post(() => 
                {
                    if (progressBar != null) progressBar.Value = percentage;
                    if (statusMsg != null) statusMsg.Text = $"Processing: {percentage}%";
                });
            });

            if (statusMsg != null) statusMsg.Text = "All images optimized successfully!";
            Console.WriteLine("All images optimized successfully!");
            await ShowSuccessDialog("Success", "All images optimized successfully!");
        }
        catch (Exception ex)
        {
            if (statusMsg != null) statusMsg.Text = "Error during processing";
            Console.WriteLine($"Error: {ex.Message}");
            await ShowErrorDialog("Error", $"Error occurred: {ex.Message}");
        }
    }

    private async Task ShowSuccessDialog(string title, string message, int width = 400, int height = 150)
    {
        var dialog = new Window
        {
            Title = title,
            Width = width,
            Height = height,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Background = new Avalonia.Media.SolidColorBrush(new Avalonia.Media.Color(255, 18, 18, 18))
        };
        
        var button = new Button 
        { 
            Content = "OK", 
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, 
            Padding = new Avalonia.Thickness(20, 10), 
            Background = new Avalonia.Media.SolidColorBrush(new Avalonia.Media.Color(255, 40, 167, 69)) 
        };
        button.Click += (s, e) => dialog.Close();
        
        var textBlock = new TextBlock 
        { 
            Text = message, 
            TextAlignment = Avalonia.Media.TextAlignment.Center, 
            Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.White), 
            FontSize = 14 
        };
        
        var stack = new StackPanel 
        { 
            Margin = new Avalonia.Thickness(20), 
            Spacing = 15, 
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center 
        };
        stack.Children.Add(textBlock);
        stack.Children.Add(button);
        
        dialog.Content = stack;
        await dialog.ShowDialog<object>(this);
    }

    private async Task ShowErrorDialog(string title, string message)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 400,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            Background = new Avalonia.Media.SolidColorBrush(new Avalonia.Media.Color(255, 18, 18, 18))
        };
        
        var button = new Button 
        { 
            Content = "OK", 
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, 
            Padding = new Avalonia.Thickness(20, 10), 
            Background = new Avalonia.Media.SolidColorBrush(new Avalonia.Media.Color(255, 220, 53, 69)) 
        };
        button.Click += (s, e) => dialog.Close();
        
        var textBlock = new TextBlock 
        { 
            Text = message, 
            TextAlignment = Avalonia.Media.TextAlignment.Center, 
            Foreground = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Colors.White), 
            FontSize = 14 
        };
        
        var stack = new StackPanel 
        { 
            Margin = new Avalonia.Thickness(20), 
            Spacing = 15, 
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center 
        };
        stack.Children.Add(textBlock);
        stack.Children.Add(button);
        
        dialog.Content = stack;
        await dialog.ShowDialog<object>(this);
    }

public async void AboutButton_Click(object sender, RoutedEventArgs e)
{
    await ShowSuccessDialog("About Image Optimizer Pro", 
        "🚀 Image Optimizer Pro\n\n" +
        "Version: 1.0.0\n" +
        "Developed by: Hamza El Hayak\n" +
        "Copyright © 2026\n\n" +
        "This tool is open-source and designed to help you\ncompress images safely and offline.", 400, 250);
}
}
