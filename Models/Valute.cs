using System;
using System.Collections.Generic;
using System.Text;

namespace DailyExchangeGit.Models;

// сведения о валюте из файла JSON от ЦРБ
public class Valute(string id, string numCode, string charCode, long nominal, string name, double value, double previous)
{
    public string Id { get; set; } = id;

    public string NumCode { get; set; } = numCode;

    public string CharCode { get; set; } = charCode;

    public long   Nominal  { get; set; } = nominal;
    
    public string Name     { get; set; } = name;
    
    public double Value    { get; set; } = value;
    
    public double Previous { get; set; } = previous;

    public Valute():this("", "", "", 0L, "", 0d, 0d) {} // Valute
} // class Valute
