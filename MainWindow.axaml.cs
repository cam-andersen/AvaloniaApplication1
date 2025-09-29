using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaApplication1;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
       
    }

    private void ClickHandler(object? sender, RoutedEventArgs e)
    {
        string[] basicEmotions =[
                "😀 happy",
                "😢 sad",
                "😡 angry",
                "😱 surprised",
                "🤢 disgusted",
                "😨 fear"
            ]
            ;
        var randomEmotion = Random.Shared.GetItems(basicEmotions, 1)[0];
        GreetingTextBlock.Text = $"What made you {randomEmotion} today?";
    }
}