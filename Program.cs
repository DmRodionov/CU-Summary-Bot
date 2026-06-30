using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Xml;
using DotNetWikiBot;
class Program
{    
    static void Main()
    {        
        ServicePointManager.Expect100Continue = true;
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

        Console.WriteLine("=== CU Statistics Bot ===");
        
        var properties = LoadProperties("application.properties");
        var wikiUrl = GetRequiredProperty(properties, "wiki.url");
        var wikiUser = GetRequiredProperty(properties, "wiki.username");
        var wikiPassword = GetRequiredProperty(properties, "wiki.password");
        var targetPage = GetRequiredProperty(properties, "wiki.targetPage");
        var targetPageMonthly = GetRequiredProperty(properties, "wiki.targetPageMonthly");
        
        var site = new Site(wikiUrl, wikiUser, wikiPassword);

        Console.WriteLine("\n--- Generating Yearly Statistics ---");
        GenerateYearlyStats(site, targetPage);
        Console.WriteLine("Yearly statistics completed and saved to " + targetPage);

        Console.WriteLine("\n--- Generating 6-Month Statistics ---");
        GenerateSixMonthStats(site, targetPageMonthly);

        Console.WriteLine("\n=== All statistics generated successfully ===");
    }

    static void GenerateYearlyStats(Site site, string targetPage)
    {
        var now = DateTime.Now;
        string result = "<center>\n{|class=standard\n!Чекъюзер!!06!!07!!08!!09!!10!!11!!12!!13!!14!!15!!16!!17!!18!!19!!20!!21!!22!!23!!24!!25!!26";
        var data = new Dictionary<string, Dictionary<int, int>>();
        foreach (var cu in "Dmitry Gerasimov|DR|Drbug|CodeMonk|EvgenyGenkin|Putnik|Kv75|Ilya Voyager|Wind|Wulfson|OneLittleMouse|Q-bit array|Ле Лой".Split('|'))
            data.Add(cu, new Dictionary<int, int>() { { 2006, 0 }, { 2007, 0 }, { 2008, 0 }, { 2009, 0 }, { 2010, 0 }, { 2011, 0 }, { 2012, 0 }, { 2013, 0 }, { 2014, 0 }, { 2015, 0 }, { 2016, 0 },
            { 2017, 0 }, { 2018, 0 }, { 2019, 0 }, { 2020, 0 }, { 2021, 0 }, { 2022, 0 }, { 2023, 0 }, { 2024, 0 }, { 2025, 0 }, { 2026, 0 }, { 2027, 0 }, { 2028, 0 }, { 2029, 0 }, { 2030, 0 }});

        for (int year = 2006; year <= now.Year; year++)
        {
            Console.WriteLine("Downloading year: " + year + " from " + now.Year);
            string cont = "", query = "/w/api.php?action=query&format=xml&list=checkuserlog&cullimit=max&culto=" + year + "-01-01T00:00:00.000Z&culfrom=" + (year + 1) + "-01-01T00:00:00.000Z";
            while (cont != null)
            {

                string url = cont == "" ? query : query + "&culcontinue=" + Uri.EscapeDataString(cont);
                string apiout = site.GetWebPage(url);
                string nextCont = null;
                using (var r = new XmlTextReader(new StringReader(apiout)))
                {
                    while (r.Read())
                    {
                        if (r.NodeType == XmlNodeType.Element)
                        {                            
                            if (r.Name == "continue")
                            {
                                nextCont = r.GetAttribute("culcontinue");
                            }
                            else if (r.Name == "entry") //если ЧЮ - локальный, инкрементируем счётчик его действий
                            {
                                string cu = r.GetAttribute("checkuser");
                                if (cu != null && data.ContainsKey(cu))
                                    data[cu][year]++;
                            }
                        }
                    }
                }
                cont = nextCont;
            }
        }

        foreach (var cudata in data)
        {
            result += "\n|-\n|{{u|" + cudata.Key + "}}";
            for (int year = 2006; year <= now.Year; year++)
                result += "||" + cell(cudata.Value[year]);
        }
        result += "\n|}</center>";
        var w = new StreamWriter("result.txt");
        w.Write(result + "\n|}");
        w.Close();
        var page = new Page(site, targetPage);
        page.Save(result, "", true);
    }

    static void GenerateSixMonthStats(Site site, string targetPageMonthly)
    {
        Console.WriteLine("Generating 6-month statistics...");
        var stats = new Dictionary<string, int>();//таблица "ЧЮ -> число его действий за полгода"
        
        using (var r = new XmlTextReader(new StringReader(site.GetWebPage("/w/api.php?action=query&format=xml&list=allusers&augroup=checkuser&aulimit=max"))))
            while (r.Read())
                if (r.Name == "u")
                    stats.Add(r.GetAttribute("name"), 0);

        Console.WriteLine("Found " + stats.Count + " checkusers");

        string nowmonth = (DateTime.Now.Month.ToString().Length == 1 ? "0" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString());
        string oldmonth = (DateTime.Now.AddMonths(-6).Month.ToString().Length == 1 ? "0" + DateTime.Now.AddMonths(-6).Month.ToString() : DateTime.Now.AddMonths(-6).Month.ToString());
        string cont = "", query = "/w/api.php?action=query&format=xml&list=checkuserlog&cullimit=max&culto=" + DateTime.Now.AddMonths(-6).Year + "-" + oldmonth + "-01T00%3A00%3A00.000Z&culfrom=" +
            DateTime.Now.Year + "-" + nowmonth + "-01T00%3A00%3A00.000Z";
        
        while (cont != null)
        {
            string apiout = (cont == "" ? site.GetWebPage(query) : site.GetWebPage(query + "&culcontinue=" + Uri.EscapeDataString(cont)));
            using (var r = new XmlTextReader(new StringReader(apiout)))
            {
                r.WhitespaceHandling = WhitespaceHandling.None;
                r.Read(); r.Read(); r.Read(); cont = r.GetAttribute("culcontinue");
                while (r.Read())
                    if (r.Name == "entry" && stats.ContainsKey(r.GetAttribute("checkuser")))//если ЧЮ - локальный, инкрементируем счётчик его действий
                        stats[r.GetAttribute("checkuser")]++;
            }
        }
        
        string result = "{{/doc}}\n";
        foreach (var s in stats)
            result += s.Key + "=" + s.Value + "\n";
        
        var page = new Page(site, targetPageMonthly);
        page.Save(result, "", true);
        Console.WriteLine("6-month statistics saved to " + targetPageMonthly);
    }

    static string cell(int number) { if (number == 0) return ""; else return number.ToString(); }

    static Dictionary<string, string> LoadProperties(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Configuration file not found: " + filePath);

        var props = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var rawLine in File.ReadAllLines(filePath))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith("#"))
                continue;

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
                continue;

            var key = line.Substring(0, separatorIndex).Trim();
            var value = line.Substring(separatorIndex + 1).Trim();
            props[key] = value;
        }

        return props;
    }

    static string GetRequiredProperty(Dictionary<string, string> properties, string key)
    {
        if (!properties.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("Missing Configuration: " + key);

        return value;
    }


}
