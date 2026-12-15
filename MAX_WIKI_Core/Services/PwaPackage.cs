using System.IO.Compression;
using System.Text;

namespace MAX_WIKI_Core.Services;

/// <summary>
/// Собирает ZIP с файлами PWA (манифест, service worker, скрипт регистрации и иконки).
/// Это копия файлов приложения: установка выполняется из браузера, а архив удобен
/// для резервного копирования и передачи разработчику.
/// </summary>
public static class PwaPackage
{
    private static readonly string[] Files =
    {
        "manifest.webmanifest",
        "sw.js",
        "js/pwa.js",
        "icons/icon-192.png",
        "icons/icon-512.png"
    };

    public static byte[] Build(string webRootPath, string readmeText)
    {
        using var memory = new MemoryStream();

        using (var archive = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var relativePath in Files)
            {
                var physicalPath = Path.Combine(
                    webRootPath,
                    relativePath.Replace('/', Path.DirectorySeparatorChar));

                if (!File.Exists(physicalPath)) continue;

                var entry = archive.CreateEntry(relativePath, CompressionLevel.Optimal);
                using var target = entry.Open();
                using var source = File.OpenRead(physicalPath);
                source.CopyTo(target);
            }

            var readmeEntry = archive.CreateEntry("README.txt", CompressionLevel.Optimal);
            using var writer = new StreamWriter(readmeEntry.Open(), new UTF8Encoding(false));
            writer.Write(readmeText);
        }

        return memory.ToArray();
    }
}
