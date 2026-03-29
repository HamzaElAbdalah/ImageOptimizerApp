using System;
using System.Threading.Tasks;
using ImageOptimizerApp.Models; // لكي يتعرف على الكود الذي وضعته في المجلد

namespace ImageOptimizerApp.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly ImageProcessor _processor = new ImageProcessor();

    public async Task StartOptimization()
    {
        // هنا سنضع المسارات التي يختارها المستخدم لاحقاً
        string source = "/home/hamza/Desktop/input"; 
        string destination = "/home/hamza/Desktop/output";
        
        await _processor.ProcessFolderAsync(source, destination, 80, (progress) => 
        {
            // تحديث النسبة المئوية للتقدم
            Console.WriteLine($"التقدم: {progress}%");
        });
    }
}