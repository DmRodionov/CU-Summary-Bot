using DotNetWikiBot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
class Program
{
    static DateTime now = DateTime.Now; static int CUstart = 2006, OSstart = 2008;
    static string culist = "CodeMonk|Wulfson|Dmitry Gerasimov|Drbug|Wind|EvgenyGenkin|Kv75|DR|Putnik|Ilya Voyager|OneLittleMouse|Q-bit array|Ле Лой|Carn";
    static string oslist = "Александр Сигачёв|Kv75|Blacklake|Levg|Vladimir Solovjev|Altes|DR|Alexei Kopylov|Tatewaki|Q-bit array|Ле Лой";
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
        var targetPageTotal = GetRequiredProperty(properties, "wiki.targetPageTotal");
        var targetPageOSTotal = GetRequiredProperty(properties, "wiki.targetPageOSTotal");
        var site = new Site(wikiUrl, wikiUser, wikiPassword);
        CUyearly(site, targetPage); CUlast(site, targetPageMonthly); CUtotal(site, targetPageTotal); OSyearly(site, targetPageOS); OSlast(site, targetPageOSMonthly); OStotal(site, targetPageOSTotal);
    }
    static void OSyearly(Site site, string targetPageOS)
    {
        string result = "<center>\n{|class=standard\n!Ревизор";
        for (int i = OSstart; i <= now.Year; i++)
            result += "!!" + i.ToString().Substring(2);
        var data = new Dictionary<string, Dictionary<int, int>>();
        foreach (var os in oslist.Split('|')) {
            var yeardata = new Dictionary<int, int>();
            for (int year = OSstart; year <= now.Year; year++)
                yeardata.Add(year, 0);
            data.Add(os, yeardata);
        }
        for (int year = OSstart; year <= now.Year; year++) {
            Console.WriteLine("Downloading year: " + year + " from " + now.Year);
            string cont = "", query = "/w/api.php?action=query&format=xml&list=logevents&leprop=user&letype=suppress&lestart=" + (year + 1) + "-01-01T00:00:00&leend=" + year + "-01-01T00:00:00&lelimit=max";
            while (cont != null) {
                string url = cont == "" ? query : query + "&lecontinue=" + Uri.EscapeDataString(cont); string apiout = site.GetWebPage(url); string nextCont = null;
                using (var r = new XmlTextReader(new StringReader(apiout)))
                    while (r.Read()) {
                        if (r.NodeType == XmlNodeType.Element) {
                            if (r.Name == "continue")
                                nextCont = r.GetAttribute("lecontinue");
                            else if (r.Name == "item") {
                                string os = r.GetAttribute("user");
                                if (os != null && data.ContainsKey(os))
                                    data[os][year]++;
                            }
                        }
                    }
                cont = nextCont;
            }
        }
        foreach (var osdata in data) {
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
    static void OStotal(Site site, string targetPageOSTotal)
    {
        var stats = new Dictionary<string, int>();
        foreach (var os in oslist.Split('|'))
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
        var page = new Page(site, targetPageOSTotal); page.Save(result, "", true);
    }
    static void CUyearly(Site site, string targetPage)
    {
        string result = "<center>\n{|class=standard\n!Чекъюзер";
        for (int i = CUstart; i <= now.Year; i++)
            result += "!!" + i.ToString().Substring(2);
        var data = new Dictionary<string, Dictionary<int, int>>();
        foreach (var cu in culist.Split('|')) {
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
        string query = "/w/api.php?action=query&format=xml&list=checkuserlog&cullimit=max&culto=" + now.AddMonths(-6).ToString("yyyy-MM") + "-01T00:00:00&culfrom=" + now.ToString("yyyy-MM") + "-01T00:00:00";
        CountCheckuserLog(site, query, stats);
        string result = "{{/doc}}\n";
        foreach (var s in stats)
            result += s.Key + "=" + s.Value + "\n";
        var page = new Page(site, targetPageMonthly); page.Save(result, "", true);
    }
    static void CUtotal(Site site, string targetPageTotal)
    {
        var stats = new Dictionary<string, int>();
        foreach (var cu in culist.Split('|'))
            stats.Add(cu, 0);
        Console.WriteLine("Counting complete checkuser log...");
        CountCheckuserLog(site, "/w/api.php?action=query&format=xml&list=checkuserlog&cullimit=max", stats);
        string result = "{{/doc}}\n";
        foreach (var s in stats)
            result += s.Key + "=" + s.Value + "\n";
        var page = new Page(site, targetPageTotal); page.Save(result, "", true);
    }
    static void CountCheckuserLog(Site site, string query, Dictionary<string, int> stats)
    {
        string cont = ""; int requests = 0, entries = 0;
        while (cont != null) {
            string url = cont == "" ? query : query + "&culcontinue=" + Uri.EscapeDataString(cont); string apiout = site.GetWebPage(url); string nextCont = null;
            using (var r = new XmlTextReader(new StringReader(apiout)))
                while (r.Read()) {
                    if (r.NodeType == XmlNodeType.Element) {
                        if (r.Name == "continue")
                            nextCont = r.GetAttribute("culcontinue");
                        else if (r.Name == "entry") { //если ЧЮ - локальный, инкрементируем счётчик его действий
                            entries++;
                            string cu = r.GetAttribute("checkuser"); if (cu != null && stats.ContainsKey(cu)) stats[cu]++;
                        }
                    }
                }
            requests++;
            Console.WriteLine("Checkuser log: request " + requests + ", " + entries + " entries so far, next: " + (nextCont ?? "done"));
            if (nextCont != null && nextCont == cont)
                throw new InvalidOperationException("API returned the same culcontinue twice: " + cont);
            cont = nextCont;
        }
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
