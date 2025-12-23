using System.Security.Cryptography;

namespace Algoritmos.Algoritmos
{
    internal class ArquivosDuplicadosRemovedor
    {
        public static void EncontrarDuplicados(string path)
        {
            var fileHashes = new Dictionary<string, string>();
            var filesDuplicates = new Dictionary<string, string>();
            var files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                try
                {
                    using (var md5 = SHA256.Create())
                    {
                        using (var stream = File.OpenRead(file))
                        {
                            var hash = BitConverter.ToString(md5.ComputeHash(stream));
                            if (fileHashes.ContainsKey(hash))
                            {
                                filesDuplicates.Add(file, fileHashes[hash]);
                            }
                            else
                            {
                                fileHashes.Add(hash, file);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao ler {file}: {ex.Message}");
                }
            }

            foreach (var duplicate in filesDuplicates)
            {
                File.Delete(duplicate.Value);
            }
        }
    }
}
