using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MiPrimeraApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private string _display = "0";
    private string _expression = "";
    private double _firstNumber;
    private string _currentOperator = "";
    private bool _isNewEntry = true;

    public string Display
    {
        get => _display;
        set { _display = value; OnPropertyChanged(); }
    }

    public string Expression
    {
        get => _expression;
        set { _expression = value; OnPropertyChanged(); }
    }

    public ICommand DigitCommand { get; }
    public ICommand OperatorCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand BackspaceCommand { get; }
    public ICommand PercentCommand { get; }
    public ICommand ToggleSignCommand { get; }
    public ICommand DecimalCommand { get; }
    public ICommand EqualsCommand { get; }

    public MainViewModel()
    {
        DigitCommand = new Command<string>(OnDigit);
        OperatorCommand = new Command<string>(OnOperator);
        ClearCommand = new Command(OnClear);
        BackspaceCommand = new Command(OnBackspace);
        PercentCommand = new Command(OnPercent);
        ToggleSignCommand = new Command(OnToggleSign);
        DecimalCommand = new Command(OnDecimal);
        EqualsCommand = new Command(OnEquals);
    }

    private void OnDigit(string digit)
    {
        if (_isNewEntry || Display == "0")
        {
            Display = digit;
            _isNewEntry = false;
        }
        else
        {
            Display += digit;
        }
    }

    private void OnOperator(string op)
    {
        if (double.TryParse(Display, out _firstNumber))
        {
            _currentOperator = op;
            Expression = $"{_firstNumber} {op}";
            _isNewEntry = true;
        }
    }

    private void OnClear()
    {
        Display = "0";
        Expression = "";
        _firstNumber = 0;
        _currentOperator = "";
        _isNewEntry = true;
    }

    private void OnBackspace()
    {
        if (!_isNewEntry && Display.Length > 1)
            Display = Display[..^1];
        else
        {
            Display = "0";
            _isNewEntry = true;
        }
    }

    private void OnPercent()
    {
        if (double.TryParse(Display, out double val))
            Display = (val / 100.0).ToString();
    }

    private void OnToggleSign()
    {
        if (double.TryParse(Display, out double val) && val != 0)
            Display = (-val).ToString();
    }

    private void OnDecimal()
    {
        if (_isNewEntry)
        {
            Display = "0.";
            _isNewEntry = false;
        }
        else if (!Display.Contains('.'))
        {
            Display += ".";
        }
    }

    private void OnEquals()
    {
        if (string.IsNullOrEmpty(_currentOperator) || !double.TryParse(Display, out double secondNumber))
            return;

        double result = _currentOperator switch
        {
            "+" => _firstNumber + secondNumber,
            "-" => _firstNumber - secondNumber,
            "×" => _firstNumber * secondNumber,
            "÷" => secondNumber != 0 ? _firstNumber / secondNumber : 0,
            _ => secondNumber
        };

        Expression = $"{_firstNumber} {_currentOperator} {secondNumber} =";
        Display = result.ToString();
        _currentOperator = "";
        _isNewEntry = true;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}