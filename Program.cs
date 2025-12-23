using Algoritmos.Algoritmos;

Console.WriteLine("Digite o caminho completo do diretório:");
string path = Console.ReadLine();
if (Directory.Exists(path))
{
	try
	{
        ArquivosDuplicadosRemovedor.EncontrarDuplicados(path);
    }
	catch (Exception)
	{

		throw;
	}
}
else
{
	Console.WriteLine("O diretório especificado não existe.");
}
