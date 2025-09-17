using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls; // Necessário para o Command

namespace ConvertorTemperatura
{
    // MainViewModel: controla a lógica da tela
    // Guarda os dados e define o que cada botão faz
    public class MainViewModel : INotifyPropertyChanged
    {
        // -------------------------
        // Evento para notificar a interface
        // -------------------------
        // Sempre que uma propriedade muda, a interface precisa ser atualizada
        public event PropertyChangedEventHandler PropertyChanged;

        // Função que dispara o evento PropertyChanged
        // CallerMemberName permite não passar explicitamente o nome da propriedade
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // -------------------------
        // Propriedades ligadas à interface
        // -------------------------

        // Valor digitado pelo usuário (Entry)
        private string amountText;
        public string AmountText
        {
            get => amountText;
            set
            {
                amountText = value;
                OnPropertyChanged(); // Atualiza a interface automaticamente
            }
        }

        // Resultado da conversão que será exibido (Label)
        private string resultText;
        public string ResultText
        {
            get => resultText;
            set
            {
                resultText = value;
                OnPropertyChanged(); // Atualiza a interface automaticamente
            }
        }

        // -------------------------
        // Comandos dos botões
        // -------------------------

        // Comando do botão Converter
        public ICommand ConvertCommand { get; }

        // Comando do botão Limpar
        public ICommand ClearCommand { get; }

        // -------------------------
        // Construtor
        // -------------------------
        public MainViewModel()
        {
            // Inicializa os comandos
            // Command recebe um método que será chamado quando o botão for clicado
            ConvertCommand = new Command(Convert);
            ClearCommand = new Command(Clear);

            // Inicializa os campos como vazios
            AmountText = string.Empty;
            ResultText = string.Empty;
        }

        // -------------------------
        // Métodos
        // -------------------------

        // Método que converte Celsius para Fahrenheit
        private void Convert()
        {
            // Tenta converter o texto digitado para double
            if (double.TryParse(AmountText, out double celsius))
            {
                // Fórmula: F = C * 9/5 + 32
                double fahrenheit = celsius * 9 / 5 + 32;

                // Atualiza a propriedade que está ligada ao Label
                ResultText = $"{fahrenheit:F2} °F"; // F2 deixa com 2 casas decimais
            }
            else
            {
                // Caso o usuário digite algo inválido (ex: letras)
                ResultText = "Valor inválido";
            }
        }

        // Método que limpa os campos da interface
        private void Clear()
        {
            AmountText = string.Empty;  // Limpa o Entry
            ResultText = string.Empty;  // Limpa o Label
        }
    }
}
