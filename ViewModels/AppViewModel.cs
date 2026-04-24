using DailyExchangeGit.Infrastructures;
using DailyExchangeGit.Models;
using DailyExchangeGit.Views;
using System.Net;
using System.Windows;

namespace DailyExchangeGit.ViewModels;

public partial class AppViewModel
{
    public MainWindow HostWindow { get; set; }
    public readonly string Uri = "https://www.cbr-xml-daily.ru/daily_json.js";
    public readonly string FileName = "daily_rates.json";

    // объект для хранения текущего курса валют
    private ExchangeRate _exchangeRate;


    #region команды

    // О приложении
    public RelayCommand AboutCommand { get; set; }

    // Выход
    public RelayCommand ExitCommand { get; set; }

    // Получить даннsе о курсах валют
    public RelayCommand GetExchangeRatesCommand { get; set; }

    // Упорядочить курсы по наименованию валюты, в порядке A - Z
    public RelayCommand OrderByNameCommand { get; set; }

    // Упорядочить курсы по символьному коду валюты, в порядке Z - A
    public RelayCommand OrderByCharCodeDescendingCommand { get; set; }

    // Упорядочить курсы по убыванию значений курсов валют
    public RelayCommand OrderByValueDescendingCommand { get; set; }
    #endregion


    public AppViewModel(MainWindow hostWindow) {
        HostWindow = hostWindow;

        // Показать окно сведений о программе
        AboutCommand = new(o => new AboutWindow().ShowDialog());

        // Завершение работы приложения
        ExitCommand = new(o => Application.Current.Shutdown(0));

        // Получить курсы валют
        GetExchangeRatesCommand = new(async o => await DoGetExchangesRateAsync(Uri, FileName));

        // Упорядочить курсы по символьному коду валюты, в порядке Z - A
        OrderByCharCodeDescendingCommand = new(DoOrderByCharCodeDescending);

        // Упорядочить курсы по наименованию валюты, в порядке A - Z
        OrderByNameCommand = new(DoOrderByName);

        // Упорядочить курсы по убыванию значений курса валют
        OrderByValueDescendingCommand = new(DoOrderByValueDescending);

        // пустой значение курсов изменится после GetExchangeRatesCommand()
        // Если команда выполнится некдачно, значение отсанется пустым
        _exchangeRate = null!;

        // Начальное заполнение грида с курсами валют
        GetExchangeRatesCommand.Execute(null!);
    } // AppViewModel

} // class AppViewModel
