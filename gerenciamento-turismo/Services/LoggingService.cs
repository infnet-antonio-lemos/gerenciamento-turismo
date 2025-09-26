using System.Text;

namespace gerenciamento_turismo.Services
{
    public class LoggingService
    {
        public static Action<string> LogOperation = delegate { };

        private static readonly List<string> _memoryLogs = new List<string>();

        private readonly string _logFilePath;

        public LoggingService(IWebHostEnvironment environment)
        {
            var logsDirectory = Path.Combine(environment.WebRootPath, "logs");
            if (!Directory.Exists(logsDirectory))
            {
                Directory.CreateDirectory(logsDirectory);
            }

            _logFilePath = Path.Combine(logsDirectory, $"system-log-{DateTime.Now:yyyy-MM-dd}.txt");

            InitializeLogDelegate();
        }

        private void InitializeLogDelegate()
        {
            LogOperation += LogToConsole;
            LogOperation += LogToFile;
            LogOperation += LogToMemory;
        }

        public static void LogToConsole(string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logEntry = $"[CONSOLE] {timestamp}: {message}";
            Console.WriteLine(logEntry);
        }

        public void LogToFile(string message)
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var logEntry = $"[FILE] {timestamp}: {message}{Environment.NewLine}";
                
                File.AppendAllText(_logFilePath, logEntry, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Erro ao escrever no arquivo de log: {ex.Message}");
            }
        }

        public static void LogToMemory(string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logEntry = $"[MEMORY] {timestamp}: {message}";
            _memoryLogs.Add(logEntry);

            if (_memoryLogs.Count > 100)
            {
                _memoryLogs.RemoveAt(0);
            }
        }

        public static void Log(string message)
        {
            LogOperation?.Invoke(message);
        }

        public static List<string> GetMemoryLogs()
        {
            return _memoryLogs.ToList();
        }

        public static void ClearMemoryLogs()
        {
            _memoryLogs.Clear();
        }

        public List<string> GetFileLogs()
        {
            try
            {
                if (File.Exists(_logFilePath))
                {
                    return File.ReadAllLines(_logFilePath, Encoding.UTF8).ToList();
                }
                return new List<string>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Erro ao ler arquivo de log: {ex.Message}");
                return new List<string> { $"Erro ao ler logs: {ex.Message}" };
            }
        }

        public static void LogSystemOperation(string operationType, string details)
        {
            var message = $"{operationType}: {details}";
            Log(message);
        }

        public static void LogReservaCreated(int reservaId, string clienteNome)
        {
            LogSystemOperation("RESERVA_CRIADA", $"ID: {reservaId}, Cliente: {clienteNome}");
        }

        public static void LogClienteCreated(int clienteId, string clienteNome)
        {
            LogSystemOperation("CLIENTE_CRIADO", $"ID: {clienteId}, Nome: {clienteNome}");
        }

        public static void LogDestinoCreated(int destinoId, string cidade, string pais)
        {
            LogSystemOperation("DESTINO_CRIADO", $"ID: {destinoId}, Cidade: {cidade}, País: {pais}");
        }

        public static void LogPacoteCreated(int pacoteId, string titulo)
        {
            LogSystemOperation("PACOTE_CRIADO", $"ID: {pacoteId}, Título: {titulo}");
        }

        public static void LogUserLogin(string username)
        {
            LogSystemOperation("LOGIN", $"Usuário: {username}");
        }

        public static void LogUserLogout(string username)
        {
            LogSystemOperation("LOGOUT", $"Usuário: {username}");
        }
    }
}