using DotNetWikiBot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
class Program
{
    static DateTime now = DateTime.Now; static int CUstart = 2006; static int OSstart = 2008;
    static void Main()
    {
        Console.WriteLine("=== CU Statistics Bot ===");
        var properties = LoadProperties("application.properties");
        var wikiUrl = GetRequiredProperty(properties, "wiki.url");
        var wikiUser = GetRequiredProperty(properties, "wiki.username");
        var wikiPassword = GetRequiredProperty(properties, "wiki.password");
        var targetPage = GetRequiredProperty(properties, "wiki.targetPage");
        var targetPageMonthly = GetRequiredProperty(properties, "wiki.targetPageMonthly");
        var targetPageOS = GetRequiredProperty(properties, "wiki.targetPageOS");
        var targetPageOSMonthly = GetRequiredProperty(properties, "wiki.targetPageOSMonthly");
        var site = new Site(wikiUrl, wikiUser, wikiPassword);
        CUyearly(site, targetPage); CUlast(site, targetPageMonthly); CUtotal(site); OSyearly(site, targetPageOS);  OSlast(site, targetPageOSMonthly); OStotal(site);
    }
    static void OSyearly(Site site, string targetPageOS)
    {
        string result = "<center>\n{|class=standard\n!Ревизор";
        for (int i = OSstart; i <= now.Year; i++)
            result += "!!" + i.ToString().Substring(2);
        var data = new Dictionary<string, Dictionary<int, int>>();
        foreach (var os in "Александр Сигачёв|Kv75|Blacklake|Levg|Vladimir Solovjev|Altes|DR|Alexei Kopylov|Tatewaki|Q-bit array|Ле Лой".Split('|'))
        {
            var yeardata = new Dictionary<int, int>();
            for (int year = OSstart; year <= now.Year; year++)
                yeardata.Add(year, 0);
            data.Add(os, yeardata);
        }
        for (int year = OSstart; year <= now.Year; year++)
        {
            Console.WriteLine("Downloading year: " + year + " from " + now.Year);
            string cont = "", query = "/w/api.php?action=query&format=xml&list=logevents&leprop=user&letype=suppress&lestart=" + (year + 1) + "-01-01T00:00:00&leend=" + year + "-01-01T00:00:00&lelimit=max";
            while (cont != null)
            {
                string url = cont == "" ? query : query + "&lecontinue=" + Uri.EscapeDataString(cont); string apiout = site.GetWebPage(url); string nextCont = null;
                using (var r = new XmlTextReader(new StringReader(apiout)))
                    while (r.Read())
                    {
                        if (r.NodeType == XmlNodeType.Element)
                        {
                            if (r.Name == "continue")
                                nextCont = r.GetAttribute("lecontinue");
                            else if (r.Name == "item")
                            {
                                string os = r.GetAttribute("user"); if (os != null && data.ContainsKey(os)) data[os][year]++;
                            }
                        }
                    }
                cont = nextCont;
            }
        }
        foreach (var osdata in data)
        {
            result += "\n|-\n|{{u|" + osdata.Key + "}}";
            for (int year = OSstart; year <= now.Year; year++)
                result += "||" + cell(osdata.Value[year]);
        }
        result += "\n|}</center>"; var page = new Page(site, targetPageOS); page.Save(result, "", true);
    }
    static void OSlast(Site site, string targetPageOSMonthly)
    {
        var stats = new Dictionary<string, int>();
        using (var r = new XmlTextReader(new StringReader(site.GetWebPage("/w/api.php?action=query&format=xml&list=allusers&augroup=suppress&aulimit=max"))))
            while (r.Read())
                if (r.Name == "u")
                    stats.Add(r.GetAttribute("name"), 0);
        string cont = ""; var query = "/w/api.php?action=query&format=xml&list=logevents&leprop=user&letype=suppress&lestart=" + now.ToString("yyyy-MM") + "-01T00:00:00&leend=" + now.AddMonths(-6).ToString("yyyy-MM") + "-01T00:00:00&lelimit=max";
        while (cont != null) {
            string apiout = cont == "" ? site.GetWebPage(query) : site.GetWebPage(query + "&lecontinue=" + Uri.EscapeDataString(cont));
            string nextCont = null;
            using (var r = new XmlTextReader(new StringReader(apiout)))
                while (r.Read()) {
                    if (r.NodeType == XmlNodeType.Element) {
                        if (r.Name == "continue")
                            nextCont = r.GetAttribute("lecontinue");
                        else if (r.Name == "item") { //если локальный, инкрементируем счётчик его действий
                            string os = r.GetAttribute("user"); if (os != null && stats.ContainsKey(os)) stats[os]++;
                        }
                    }
                }
            cont = nextCont;
        }
        string result = "{{/doc}}\n";
        foreach (var s in stats)
            result += s.Key + "=" + s.Value + "\n";
        var page = new Page(site, targetPageOSMonthly); page.Save(result, "", true);
    }
    static void OStotal(Site site)
    {
        var stats = new Dictionary<string, int>();
        foreach (var os in "Александр Сигачёв|Kv75|Blacklake|Levg|Vladimir Solovjev|Altes|DR|Alexei Kopylov|Tatewaki|Q-bit array|Ле Лой".Split('|'))
            stats.Add(os, 0);
        string cont = ""; var query = "/w/api.php?action=query&format=xml&list=logevents&leprop=user&letype=suppress&lelimit=max";
        while (cont != null) {
            string apiout = cont == "" ? site.GetWebPage(query) : site.GetWebPage(query + "&lecontinue=" + Uri.EscapeDataString(cont));
            string nextCont = null;
            using (var r = new XmlTextReader(new StringReader(apiout)))
                while (r.Read()) {
                    if (r.NodeType == XmlNodeType.Element) {
                        if (r.Name == "continue")
                            nextCont = r.GetAttribute("lecontinue");
                        else if (r.Name == "item") { //если локальный, инкрементируем счётчик его действий
                            string os = r.GetAttribute("user"); if (os != null && stats.ContainsKey(os)) stats[os]++;
                        }
                    }
                }
            cont = nextCont;
        }
        string result = "{{/doc}}\n";
        foreach (var s in stats)
            result += s.Key + "=" + s.Value + "\n";
        var page = new Page(site, "u:BotDR/OS total"); page.Save(result, "", true);
    }
    static void CUyearly(Site site, string targetPage)
    {
        string result = "<center>\n{|class=standard\n!Чекъюзер";
        for (int i = CUstart; i <= now.Year; i++)
            result += "!!" + i.ToString().Substring(2);
        var data = new Dictionary<string, Dictionary<int, int>>();
        foreach (var cu in "CodeMonk|Wulfson|Dmitry Gerasimov|Drbug|Wind|EvgenyGenkin|Kv75|DR|Putnik|Ilya Voyager|OneLittleMouse|Q-bit array|Ле Лой".Split('|')) {
            var yeardata = new Dictionary<int, int>();
            for (int year = CUstart; year <= now.Year; year++)
                yeardata.Add(year, 0);
            data.Add(cu, yeardata);
        }

        for (int year = CUstart; year <= now.Year; year++) {
            Console.WriteLine("Downloading year: " + year + " from " + now.Year);
            string cont = "", query = "/w/api.php?action=query&format=xml&list=checkuserlog&cullimit=max&culto=" + year + "-01-01T00:00:00&culfrom=" + (year + 1) + "-01-01T00:00:00";
            while (cont != null) {
                string url = cont == "" ? query : query + "&culcontinue=" + Uri.EscapeDataString(cont); string apiout = site.GetWebPage(url); string nextCont = null;
                using (var r = new XmlTextReader(new StringReader(apiout)))
                    while (r.Read()) {
                        if (r.NodeType == XmlNodeType.Element) {
                            if (r.Name == "continue")
                                nextCont = r.GetAttribute("culcontinue");
                            else if (r.Name == "entry") { //если ЧЮ - локальный, инкрементируем счётчик его действий
                                string cu = r.GetAttribute("checkuser"); if (cu != null && data.ContainsKey(cu)) data[cu][year]++;
                            }
                        }
                    }
                cont = nextCont;
            }
        }
        foreach (var cudata in data) {
            result += "\n|-\n|{{u|" + cudata.Key + "}}";
            for (int year = CUstart; year <= now.Year; year++)
                result += "||" + cell(cudata.Value[year]);
        }
        result += "\n|}</center>"; var page = new Page(site, targetPage); page.Save(result, "", true);
    }
    static void CUlast(Site site, string targetPageMonthly)
    {
        var stats = new Dictionary<string, int>();
        using (var r = new XmlTextReader(new StringReader(site.GetWebPage("/w/api.php?action=query&format=xml&list=allusers&augroup=checkuser&aulimit=max"))))
            while (r.Read())
                if (r.Name == "u")
                    stats.Add(r.GetAttribute("name"), 0);
        Console.WriteLine("Found " + stats.Count + " checkusers");
        string cont = "", query = "/w/api.php?action=query&format=xml&list=checkuserlog&cullimit=max&culto=" + now.AddMonths(-6).ToString("yyyy-MM") + "-01T00:00:00&culfrom=" + now.ToString("yyyy-MM") + "-01T00:00:00";

        while (cont != null) {
            string apiout = cont == "" ? site.GetWebPage(query) : site.GetWebPage(query + "&culcontinue=" + Uri.EscapeDataString(cont));
            using (var r = new XmlTextReader(new StringReader(apiout))) {
                r.Read(); r.Read(); r.Read(); cont = r.GetAttribute("culcontinue");
                while (r.Read())
                    if (r.Name == "entry" && stats.ContainsKey(r.GetAttribute("checkuser")))//если ЧЮ - локальный, инкрементируем счётчик его действий
                        stats[r.GetAttribute("checkuser")]++;
            }
        }
        string result = "{{/doc}}\n";
        foreach (var s in stats)
            result += s.Key + "=" + s.Value + "\n";
        var page = new Page(site, targetPageMonthly); page.Save(result, "", true);
    }
    static void CUtotal(Site site)
    {
        var stats = new Dictionary<string, int>();
        foreach (var cu in "CodeMonk|Wulfson|Dmitry Gerasimov|Drbug|Wind|EvgenyGenkin|Kv75|DR|Putnik|Ilya Voyager|OneLittleMouse|Q-bit array|Ле Лой".Split('|'))
            using (var r = new XmlTextReader(new StringReader(site.GetWebPage("/w/api.php?action=query&format=xml&list=allusers&augroup=checkuser&aulimit=max"))))
                stats.Add(cu, 0);
        string cont = "", query = "/w/api.php?action=query&format=xml&list=checkuserlog&cullimit=max";
        while (cont != null) {
            string apiout = cont == "" ? site.GetWebPage(query) : site.GetWebPage(query + "&culcontinue=" + Uri.EscapeDataString(cont));
            using (var r = new XmlTextReader(new StringReader(apiout))) {
                r.Read(); r.Read(); r.Read(); cont = r.GetAttribute("culcontinue");
                while (r.Read())
                    if (r.Name == "entry" && stats.ContainsKey(r.GetAttribute("checkuser")))//если ЧЮ - локальный, инкрементируем счётчик его действий
                        stats[r.GetAttribute("checkuser")]++;
            }
        }
        string result = "{{/doc}}\n";
        foreach (var s in stats)
            result += s.Key + "=" + s.Value + "\n";
        var page = new Page(site, "u:BotDR/CU total"); page.Save(result, "", true);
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
