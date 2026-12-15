using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scripts
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BatchVideo();
        }

        static void BatchVideo()
        {
            var folderPath = @"D:\ArtistProjects\RayLC\ACC_Dialogue_and_GIF\Appliance101_XR_Kpop_Full_Color_Stable_PNG";
            var files = Directory.GetFiles(folderPath, "*0001.png", SearchOption.AllDirectories);

            var sb = new StringBuilder();

            foreach(var file in files)
            {
                var folder = Path.GetDirectoryName(file);
                var filename = Path.GetFileName(file);
                var videofilename = filename.Replace("_0001.png", ".mp4");
                var fps = filename.Contains("_idle_") ? 20 : 15;
                var script = $"c:\\utils\\ffmpeg\\bin\\ffmpeg -framerate {fps} -i {filename.Replace("0001", "%%04d")} -filter_complex \"[0:v]split=2[orig][alpha_src]; [alpha_src]alphaextract,format=yuv420p[alpha]; [orig]format=yuv420p[rgb]; [rgb][alpha]hstack=inputs=2[out]\"  -map \"[out]\" -c:v libx264 -crf 18 -pix_fmt yuv420p {videofilename} -y";
                sb.AppendLine($"cd {folder}");
                sb.AppendLine(script);
            }
            File.WriteAllText(Path.Combine(folderPath, "run.bat"), sb.ToString());
        }
    }
}
