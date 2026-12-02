using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Reflection.Metadata;
using System.Text;
using AnimatedGif;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;

namespace L_System
{
    internal static class GIFDrawler
    {
        public static async Task Draw(string path, Turtle turtle, float inputStep, float startAngle, float endAngle, float stepAngle, float stepDivider, Point begin)
        {
            float currentAngle = startAngle;
            Bitmap[] bitmaps = new Bitmap[(int) (Math.Abs(endAngle - startAngle) / stepAngle)];
            Bitmap[] bitmaps2 = new Bitmap[bitmaps.Length * 2];
            for (int i = 0; i < bitmaps.Length; i++) 
            {
                Bitmap bitmap = FrameDrawler.Draw(path, turtle, inputStep, currentAngle, stepDivider, begin);
                Bitmap bitmapCopy = new Bitmap(bitmap);
                bitmaps[i] = bitmapCopy;
                currentAngle += stepAngle;
            }
            for (int i = 0; i < bitmaps2.Length; i++)
            {
                if(i < bitmaps.Length)
                {
                    bitmaps2[i] = bitmaps[i];
                }
                else
                {
                    bitmaps2[i] = bitmaps[(bitmaps2.Length - i - 1)];
                }
            }
            await CreateGifAsync(bitmaps2, "gif.gif");

            //for (int i = 0; i < bitmaps.Count; i++)
            //{
            //    bitmaps[i].Save($"{i}.png");
            //}
        }
        public static async Task DrawMemorySave(string path, Turtle turtle, float inputStep, float startAngle, float endAngle, float stepAngle, float stepDivider, Point begin)
        {
            float currentAngle = startAngle;
            using var gif = AnimatedGif.AnimatedGif.Create("gif.gif", 40);
            int cadrCount = (int) (Math.Abs(startAngle - endAngle) / stepAngle);
            for (int i = 0; i < cadrCount; i++)
            {
                Bitmap bitmap = new Bitmap(FrameDrawler.Draw(path, turtle, inputStep, currentAngle, stepDivider, begin));
                using var ms = new MemoryStream();
                bitmap.Save(ms, ImageFormat.Png);
                ms.Position = 0;
                await gif.AddFrameAsync(Image.FromStream(ms), delay: -1);
                currentAngle += stepAngle;
            }
        }
        public static async Task CreateGifAsync(Bitmap[] bitmaps, string outputPath, int delayMs = 40)
        {
            using var gif = AnimatedGif.AnimatedGif.Create(outputPath, delayMs);
            foreach (var bmp in bitmaps)
            {
                using var ms = new MemoryStream();
                bmp.Save(ms, ImageFormat.Png);
                ms.Position = 0;
                await gif.AddFrameAsync(Image.FromStream(ms), delay: -1);
                ms.Dispose();
            }
        }
    }
}
