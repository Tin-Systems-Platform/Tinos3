using System.Drawing;
using Aura.UI;
using Aura.UI.Components;
using Aura.UI.Desktop;

namespace Tinos3.Graphical.Apps.System.Calc;

public sealed class CalculatorApplication : GraphicalApplication
{
    private Label _display = null!;
    private string _currentInput = "0";
    private float _leftOperand;
    private string? _pendingOperator;
    private bool _startNewInput = true;

    public override string Name => "Calculator";
    public override string Description => "Perform basic arithmetic.";

    protected override ApplicationWindow CreateWindow()
    {
        ApplicationWindow window = CreateCenteredWindow(Name, 360, 450);
        _display = new Label(_currentInput, Color.Black, 20, 42);
        window.AddChild(_display);

        string[,] keys =
        {
            { "7", "8", "9", "/" },
            { "4", "5", "6", "*" },
            { "1", "2", "3", "-" },
            { "0", ".", "=", "+" }
        };

        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                string key = keys[row, column];
                var button = new Button(key, 20 + column * 70, 100 + row * 60, 58, 50);
                button.Click = () => HandleKey(key);
                window.AddChild(button);
            }
        }

        var clearButton = new Button("Clear", 20, 352, 116, 42);
        var backspaceButton = new Button("Backspace", 148, 352, 150, 42);
        clearButton.Click = Clear;
        backspaceButton.Click = Backspace;
        window.AddChild(clearButton);
        window.AddChild(backspaceButton);
        return window;
    }

    private void HandleKey(string key)
    {
        if (key.Length == 1 && key[0] >= '0' && key[0] <= '9')
        {
            AddDigit(key[0]);
        }
        else if (key == ".")
        {
            if (_startNewInput)
            {
                _currentInput = "0";
                _startNewInput = false;
            }
            if (!_currentInput.Contains('.'))
            {
                _currentInput += ".";
            }
            UpdateDisplay();
        }
        else if (key == "=")
        {
            Calculate();
        }
        else
        {
            SetOperator(key);
        }
    }

    private void AddDigit(char digit)
    {
        if (_startNewInput || _currentInput == "0" || _currentInput == "Error")
        {
            _currentInput = digit.ToString();
            _startNewInput = false;
        }
        else
        {
            _currentInput += digit;
        }

        UpdateDisplay();
    }

    private void SetOperator(string operation)
    {
        if (!float.TryParse(_currentInput, out _leftOperand))
        {
            return;
        }

        _pendingOperator = operation;
        _startNewInput = true;
    }

    private void Calculate()
    {
        if (string.IsNullOrEmpty(_pendingOperator) || !float.TryParse(_currentInput, out float rightOperand))
        {
            return;
        }

        try
        {
            _currentInput = CalcEngine.Calculate(_leftOperand, rightOperand, _pendingOperator).ToString();
        }
        catch (DivideByZeroException)
        {
            _currentInput = "Error";
        }

        _pendingOperator = null;
        _startNewInput = true;
        UpdateDisplay();
    }

    private void Clear()
    {
        _currentInput = "0";
        _leftOperand = 0;
        _pendingOperator = null;
        _startNewInput = true;
        UpdateDisplay();
    }

    private void Backspace()
    {
        if (_startNewInput || _currentInput.Length <= 1 || _currentInput == "Error")
        {
            _currentInput = "0";
            _startNewInput = true;
        }
        else
        {
            _currentInput = _currentInput.Substring(0, _currentInput.Length - 1);
        }

        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        _display.Text = _currentInput;
    }
}

internal static class CalcEngine
{
    public static float Calculate(float left, float right, string operation)
    {
        switch (operation)
        {
            case "+": return left + right;
            case "-": return left - right;
            case "*": return left * right;
            case "/":
                if (right == 0)
                {
                    throw new DivideByZeroException("Cannot divide by zero.");
                }
                return left / right;
            default: throw new InvalidOperationException("Unknown calculator operation.");
        }
    }
}
