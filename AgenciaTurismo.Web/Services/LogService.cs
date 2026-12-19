namespace AgenciaTurismo.Web.Services;

public class LogService
{
    private readonly string _caminhoArquivo;
    private readonly List<string> _memoria = new();

    public Action<string> Log { get; }

    public IReadOnlyList<string> Memoria => _memoria;

    public LogService(IWebHostEnvironment env)
    {
        var pasta = Path.Combine(env.ContentRootPath, "logs");
        Directory.CreateDirectory(pasta);
        _caminhoArquivo = Path.Combine(pasta, "operacoes.log");

        Log = LogToConsole;
        Log += LogToFile;
        Log += LogToMemory;
    }

    private void LogToConsole(string mensagem)
    {
        Console.WriteLine($"[LOG] {mensagem}");
    }

    private void LogToFile(string mensagem)
    {
        File.AppendAllText(_caminhoArquivo, $"{DateTime.Now:dd/MM/yyyy HH:mm:ss} {mensagem}{Environment.NewLine}");
    }

    private void LogToMemory(string mensagem)
    {
        lock (_memoria)
        {
            _memoria.Add($"{DateTime.Now:HH:mm:ss} {mensagem}");
        }
    }
}