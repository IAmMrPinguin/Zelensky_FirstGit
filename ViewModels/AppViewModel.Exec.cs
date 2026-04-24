using DailyExchangeGit.Models;
using DailyExchangeGit.Views;
using Newtonsoft.Json;
using System.IO;
using System.Net.Http;
using System.Text;

namespace DailyExchangeGit.ViewModels;

public partial class AppViewModel
{
    public async Task DoGetExchangesRateAsync(string uri, string path) {
        // Получить курсы валют из ЦРБ, сохранить в файл
        await GetExchanesRateAsync(uri, path);
        _exchangeRate = await GetExchangeRateFromPathAsync(path);

        // Отобразить полученные данные в DataGrid;
        List<Valute> valutes = [.. _exchangeRate.Valutes.Values];

        // Обновить дату и время курса валют
        HostWindow.RunMoment.Text = $"{_exchangeRate.Date:dd-MM-yyyy} {_exchangeRate.Time:t}";
        HostWindow.TblTitle.Text = $"Текущий курс валют, наименований: {valutes.Count}";
        HostWindow.DgrExchange.ItemsSource = valutes;
    } // DoGetExchangesRateAsync


    private async Task<ExchangeRate> GetExchangeRateFromPathAsync(string path) {
        var json = await File.ReadAllTextAsync(path, Encoding.UTF8);
        return JsonConvert.DeserializeObject<ExchangeRate>(json)!;
    } //  GetExchangeRateFromPathAsync


    // Асинхронное обращение к HttpWebRequest, HttpWebResponse 
    async Task GetExchanesRateAsync(string uri, string fileName) {
        using var httpClient = new HttpClient();
        var stream = await httpClient.GetStreamAsync(uri);

        // не имеет значения тип сетевого потока - и текстовый и бинарный потоки
        // сохраняются без проблем
        using var brd = new BinaryReader(stream);
        using var bwr = new BinaryWriter(File.Create(fileName));
        byte[] buffer = new byte[4096];
        while (true) {
            int fakt = brd.Read(buffer, 0, buffer.Length);
            if (fakt == 0) {
                break;
            } // if

            bwr.Write(buffer, 0, fakt);
            bwr.Flush();
        } // while
    } // ExchanesRateAsync


    // Упорядочить курсы по символьному коду валюты, в порядке Z - A
    private void DoOrderByCharCodeDescending(object o) {
        // Упорядочить курсы валют по символьному коду, порядок Z - A
        List<Valute> valutes = [.. _exchangeRate
            .Valutes
            .Values
            .OrderByDescending(v => v.CharCode)
        ];

        // Собственно вывод упорядоченных курсов валют
        HostWindow.TblTitle.Text = $"Курсы валют ЦРБ, упорядоченные по символьным кодам, порядок Z-A, наименований: {valutes.Count}";
        HostWindow.DgrExchange.ItemsSource = null!;
        HostWindow.DgrExchange.ItemsSource = valutes;
    } // DoOrderByCharCodeDescending


    // Упорядочить курсы по наименованию валюты, в порядке A - Z
    private void DoOrderByName(object o) {
        // Упорядочить курсы валют по наименованию, порядок A - Z
        List<Valute> valutes = [.. _exchangeRate
            .Valutes
            .Values
            .OrderBy(v => v.Name)
        ];

        // Собственно вывод упорядоченных курсов валют
        HostWindow.TblTitle.Text = $"Курсы валют ЦРБ, упорядоченные по наименованию, порядок A-Z, наименований: {valutes.Count}";
        HostWindow.DgrExchange.ItemsSource = null!;
        HostWindow.DgrExchange.ItemsSource = valutes;
    } // DoOrderByName



    // Упорядочить курсы по убыванию значений курса валют
    private void DoOrderByValueDescending(object o) {
        // Упорядочить курсы валют по убыванию значений курса
        List<Valute> valutes = [.. _exchangeRate
            .Valutes
            .Values
            .OrderByDescending(v => v.Value)
        ];

        // Собственно вывод упорядоченных курсов валют
        HostWindow.TblTitle.Text = $"Курсы валют ЦРБ, упорядоченные по убыванию значения курса, наименований: {valutes.Count}";
        HostWindow.DgrExchange.ItemsSource = null!;
        HostWindow.DgrExchange.ItemsSource = valutes;
    } // DoOrderByValueDescending

} // class AppViewModel 
