using System.Collections.ObjectModel;
using System.Windows.Input;
using MvvmExpressionCalculator.Models;

namespace MvvmExpressionCalculator.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ExpressionEvaluatorModel _model;
        private string _expression = string.Empty;
        private string _result = string.Empty;

        public MainViewModel()
        {
            _model = new ExpressionEvaluatorModel();

            CalculateCommand = new ActionCommand(OnCalculate, () => !string.IsNullOrWhiteSpace(Expression));
            History = new ObservableCollection<string>();
        }

        public string Expression
        {
            get => _expression;
            set
            {
                _expression = value;
                NotifyPropertyChanged(nameof(Expression));
                (CalculateCommand as ActionCommand)?.RaiseCanExecuteChanged();
            }
        }

        public string Result
        {
            get => _result;
            set
            {
                _result = value;
                NotifyPropertyChanged(nameof(Result));
            }
        }

        public ObservableCollection<string> History { get; }

        public ICommand CalculateCommand { get; }

        private void OnCalculate()
        {
            Result = _model.Evaluate(Expression);

            if (!Result.StartsWith("Введите") && !Result.StartsWith("Ошибка: недопустимые"))
            {
                History.Insert(0, $"{Expression} = {Result}");
            }
        }
    }
}