
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab8_OAiP_Gilmanova
{
    public partial class MainWindow : Window
    {
        private Stack<string> historyStack;
        private List<string> commandLog;

        public MainWindow()
        {
            InitializeComponent();

            historyStack = new Stack<string>();
            commandLog = new List<string>();

            historyStack.Push("Главная страница");
            UpdateHistoryDisplay();

            AddToCommandLog("Программа запущена. Текущая страница: Главная страница");
            AddToCommandLog("Доступные команды: visit <url>, back, current, clear");
        }

        private void CommandInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string command = CommandInput.Text.Trim();
                if (!string.IsNullOrEmpty(command))
                {
                    ProcessCommand(command);
                    CommandInput.Clear();
                }
                e.Handled = true;
            }
        }

        private void ProcessCommand(string command)
        {
            string[] parts = command.Split(' ');
            string mainCommand = parts[0].ToLower();

            AddToCommandLog($"> {command}");

            try
            {
                switch (mainCommand)
                {
                    case "visit":
                        if (parts.Length < 2)
                        {
                            AddToCommandLog("Ошибка: укажите URL для посещения");
                            return;
                        }
                        string url = command.Substring(6);
                        if (string.IsNullOrWhiteSpace(url))
                        {
                            AddToCommandLog("Ошибка: URL не может быть пустым");
                            return;
                        }
                        VisitPage(url);
                        break;

                    case "back":
                        Back();
                        break;

                    case "current":
                        ShowCurrentPage();
                        break;

                    case "clear":
                        ClearHistory();
                        break;

                    default:
                        AddToCommandLog($"Ошибка: неизвестная команда '{mainCommand}'");
                        AddToCommandLog("Доступные команды: visit <url>, back, current, clear");
                        break;
                }
            }
            catch (Exception ex)
            {
                AddToCommandLog($"Ошибка: {ex.Message}");
            }
        }
        private void VisitPage(string url)
        {
            historyStack.Push(url);
            UpdateHistoryDisplay();
            AddToCommandLog($"Переход на страницу: {url}");
        }

        private void Back()
        {
            if (historyStack.Count <= 1)
            {
                AddToCommandLog("Ошибка: нет предыдущей страницы для возврата");
                return;
            }

            string removedPage = historyStack.Pop();
            string currentPage = historyStack.Peek();
            UpdateHistoryDisplay();
            AddToCommandLog($"Возврат с '{removedPage}' на '{currentPage}'");
        }

        private void ShowCurrentPage()
        {
            if (historyStack.Count > 0)
            {
                string currentPage = historyStack.Peek();
                AddToCommandLog($"Текущая страница: {currentPage}");
            }
            else
            {
                AddToCommandLog("История пуста");
            }
        }

        private void ClearHistory()
        {
            historyStack.Clear();
            historyStack.Push("Главная страница");
            UpdateHistoryDisplay();
            AddToCommandLog("История очищена. Текущая страница: Главная страница");
        }

        private void UpdateHistoryDisplay()
        {
            HistoryList.Items.Clear();

            var tempList = new List<string>();
            foreach (var page in historyStack)
            {
                tempList.Add(page);
            }

            for (int i = tempList.Count - 1; i >= 0; i--)
            {
                HistoryList.Items.Add(tempList[i]);
            }

            if (HistoryList.Items.Count > 0)
            {
                HistoryList.SelectedIndex = HistoryList.Items.Count - 1;
            }
        }

        private void AddToCommandLog(string message)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            commandLog.Add($"[{timestamp}] {message}");

            CommandHistoryList.Items.Clear();
            foreach (var log in commandLog)
            {
                CommandHistoryList.Items.Add(log);
            }

            if (CommandHistoryList.Items.Count > 0)
            {
                CommandHistoryList.ScrollIntoView(CommandHistoryList.Items[CommandHistoryList.Items.Count - 1]);
            }
        }
    }
}