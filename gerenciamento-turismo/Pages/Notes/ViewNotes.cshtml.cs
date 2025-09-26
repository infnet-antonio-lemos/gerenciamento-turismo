using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace gerenciamento_turismo.Pages.Notes
{
    public class ViewNotesModel : PageModel
    {
        private readonly string _filesDirectory;

        public ViewNotesModel(IWebHostEnvironment environment)
        {
            _filesDirectory = Path.Combine(environment.WebRootPath, "files");
            
            if (!Directory.Exists(_filesDirectory))
            {
                Directory.CreateDirectory(_filesDirectory);
            }
        }

        [BindProperty]
        public string FileName { get; set; } = string.Empty;

        [BindProperty]
        public string NoteContent { get; set; } = string.Empty;

        public List<string> AvailableFiles { get; set; } = new List<string>();
        
        public string SelectedFileContent { get; set; } = string.Empty;
        
        public string SelectedFileName { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public void OnGet(string? selectedFile = null)
        {
            LoadAvailableFiles();
            
            if (!string.IsNullOrEmpty(selectedFile))
            {
                ViewSelectedFile(selectedFile);
            }
        }

        public IActionResult OnPostSaveNote()
        {
            if (string.IsNullOrWhiteSpace(FileName) || string.IsNullOrWhiteSpace(NoteContent))
            {
                Message = "Por favor, preencha o nome do arquivo e o conteúdo da nota.";
                LoadAvailableFiles();
                return Page();
            }

            try
            {
                if (!FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    FileName += ".txt";
                }

                var invalidChars = Path.GetInvalidFileNameChars();
                var sanitizedFileName = string.Join("_", FileName.Split(invalidChars));

                var filePath = Path.Combine(_filesDirectory, sanitizedFileName);
                
                System.IO.File.WriteAllText(filePath, NoteContent, Encoding.UTF8);
                
                Message = $"Nota '{sanitizedFileName}' salva com sucesso!";
                
                FileName = string.Empty;
                NoteContent = string.Empty;
            }
            catch (Exception ex)
            {
                Message = $"Erro ao salvar a nota: {ex.Message}";
            }

            LoadAvailableFiles();
            return Page();
        }

        public IActionResult OnPostDeleteFile(string fileToDelete)
        {
            if (string.IsNullOrEmpty(fileToDelete))
            {
                Message = "Nome do arquivo inválido.";
                LoadAvailableFiles();
                return Page();
            }

            try
            {
                var filePath = Path.Combine(_filesDirectory, fileToDelete);
                
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    Message = $"Arquivo '{fileToDelete}' excluído com sucesso!";
                }
                else
                {
                    Message = "Arquivo não encontrado.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Erro ao excluir o arquivo: {ex.Message}";
            }

            LoadAvailableFiles();
            return Page();
        }

        private void LoadAvailableFiles()
        {
            try
            {
                var files = Directory.GetFiles(_filesDirectory, "*.txt");
                AvailableFiles = files.Select(f => Path.GetFileName(f)).OrderBy(f => f).ToList();
            }
            catch (Exception ex)
            {
                Message = $"Erro ao carregar arquivos: {ex.Message}";
                AvailableFiles = new List<string>();
            }
        }

        private void ViewSelectedFile(string fileName)
        {
            try
            {
                var filePath = Path.Combine(_filesDirectory, fileName);
                
                if (System.IO.File.Exists(filePath))
                {
                    SelectedFileContent = System.IO.File.ReadAllText(filePath, Encoding.UTF8);
                    SelectedFileName = fileName;
                }
                else
                {
                    Message = "Arquivo não encontrado.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Erro ao ler o arquivo: {ex.Message}";
            }
        }
    }
}