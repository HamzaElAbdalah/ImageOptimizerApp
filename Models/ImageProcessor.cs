using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;

namespace ImageOptimizerApp.Models
{
    public class ImageProcessor
    {
        // دالة معالجة المجلد بالكامل مع إرسال النسبة المئوية للواجهة
        public async Task ProcessFolderAsync(string sourceFolder, string destinationFolder, int quality, Action<int> onProgress)
        {
            if (!Directory.Exists(destinationFolder))
                Directory.CreateDirectory(destinationFolder);

            // الحصول على قائمة الصور فقط
            var files = Directory.GetFiles(sourceFolder, "*.*")
                .Where(f => f.EndsWith(".jpg") || f.EndsWith(".png") || f.EndsWith(".webp") || f.EndsWith(".jpeg"))
                .ToList();

            if (files.Count == 0) return;

            for (int i = 0; i < files.Count; i++)
            {
                await OptimizeSingleImage(files[i], destinationFolder, quality);
                
                // حساب النسبة المئوية وإرسالها
                int percentage = (int)(((double)(i + 1) / files.Count) * 100);
                onProgress(percentage);
            }
        }

        private async Task OptimizeSingleImage(string inputPath, string outputFolder, int quality)
        {
            using (var image = await Image.LoadAsync(inputPath))
            {
                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputFolder, $"{fileName}.webp");

                await image.SaveAsWebpAsync(outputPath, new WebpEncoder
                {
                    Quality = quality
                });
            }
        }
    }
}


