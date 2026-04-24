using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace DailyExchangeGit.Models;

// Структура файл JSON, полученного от ЦРБ
public class ExchangeRate
{
    public DateTimeOffset Date { get; set; }

    public DateTimeOffset PreviousDate { get; set; }

    public string         PreviousUrl { get; set; } = "";

    // В получаемом JSON поле называется Timestamp, но мены больше
    // устраивает имя Time, для согласования имен применяем атрибут
    // [JsonProperty("ИмяСвойстваJSON")]
    [JsonProperty("Timestamp")]
    public DateTimeOffset Time { get; set; }


    // В получаемом JSON поле называется Valute, но мены больше
    // устраивает имя Valutes, для согласования имен применяем атрибут
    // [JsonProperty("ИмяСвойстваJSON")]
    [JsonProperty("Valute")]
    public Dictionary<string, Valute> Valutes { get; set; } = [];


    //public ExchangeRate() {
    //    Date = DateTimeOffset.Now;
    //    PreviousDate = DateTimeOffset.Now;
    //    PreviousUrl = string.Empty;
    //    Timestamp = DateTimeOffset.Now;
    //    Valutes = new Dictionary<string, Valute>();
    //} // ExchangeRate
} // class ExchangeRate
