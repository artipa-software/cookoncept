using System;
using System.Collections.Generic;
using System.Text;

namespace Nop.Plugin.ImportExport.ISPremier.Premier
{
    public class Flag
    {
        public Flag(string key, string value)
        {
            Key = key;
            Value = value;
        }

        public string Key { get; }
        public string Value { get; }

        public static Dictionary<string, string> All
        {
            get
            {
                Dictionary<string, string> list = new Dictionary<string, string>();

                list.Add("1", "elektřina");
                list.Add("2", "plyn");
                list.Add("3", "sklokeramika");
                list.Add("4", "indukce");
                list.Add("5", "myčka");
                list.Add("6", "nerezavějící ocel");
                list.Add("7", "mikrovlnka");
                list.Add("8", "možnost potisku");
                list.Add("9", "myčka NE");
                list.Add("10", "mikrovlnka NE");
                list.Add("11", "tepelná odolnost -40/+99°C");
                list.Add("12", "tepelná odolnost -40/+70°C");
                list.Add("13", "tepelná odolnost -40/+95°C");
                list.Add("14", "tepelná odolnost do 600°C");
                list.Add("15", "tepelná odolnost -50/+100°C");
                list.Add("16", "tepelná odolnost do 100°C");
                list.Add("17", "tepelná odolnost do 200°C");
                list.Add("18", "tepelná odolnost do 260°C");
                list.Add("19", "tepelná odolnost do 210°C");
                list.Add("20", "GN 1/1");
                list.Add("21", "GN 2/3");
                list.Add("22", "GN 2/4");
                list.Add("23", "GN 1/2");
                list.Add("24", "GN 1/3");
                list.Add("25", "GN 1/4");
                list.Add("26", "GN 1/6");
                list.Add("27", "GN 1/9");
                list.Add("28", "tepelná odolnost -40/+300°C");
                list.Add("29", "tepelná odolnost do 800°C");
                list.Add("30", "cooper 3");
                list.Add("31", "nevhodný pro styk s potravinami");
                list.Add("32", "tepelná odolnost -10/+100°C");
                list.Add("33", "tepelná odolnost -50/+140°C");
                list.Add("34", "tepelná odolnost do 240°C");
                list.Add("35", "B-cristal");
                list.Add("36", "B-ceramik");
                list.Add("37", "Alblack");
                list.Add("38", "Save energy");
                list.Add("39", "tepelná odolnost -20/+80°C");
                list.Add("101", "příznivá cena");
                list.Add("102", "akční cena");
                list.Add("103", "výprodej");
                list.Add("104", "šéfkuchař doporučuje");
                list.Add("105", "novinka");
                list.Add("106", "akce (např.2+1)");
                list.Add("107", "na objednávku");
                list.Add("108", "topseller");
                list.Add("109", "HACCP");
                list.Add("110", "nebělit");
                list.Add("111", "nižší T v bubnové pračce");
                list.Add("112", "praní max na 40°C + mírné odstředění");
                list.Add("113", "žehlení");
                list.Add("114", "");
                list.Add("115", "TÜV");



                return list;
            }
        }
    }
}
