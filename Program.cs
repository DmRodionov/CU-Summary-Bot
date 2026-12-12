using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Xml;
class Program
{
    static DateTime now = DateTime.Now; static int CUstart = 2006, OSstart = 2008; static HttpClient site;
    static string username, password, ua, url, CUresult = "<!--halfyear:", OSresult = "<!--halfyear:", CUpage, OSpage;
    static string culist = "CodeMonk|Wulfson|Dmitry Gerasimov|Drbug|Wind|EvgenyGenkin|Kv75|DR|Putnik|Ilya Voyager|OneLittleMouse|Q-bit array|Ле Лой|Carn";
    static string oslist = "Александр Сигачёв|Kv75|Blacklake|Levg|Vladimir Solovjev|Altes|DR|Alexei Kopylov|Tatewaki|Q-bit array|Ле Лой";
    static HttpClient login()
    {
        var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = true, UseCookies = true, CookieContainer = new CookieContainer() });
        client.BaseAddress = new Uri(url.Contains("://") ? url : "https://" + url); client.DefaultRequestHeaders.Add("User-Agent", ua);
        var doc = new XmlDocument(); doc.LoadXml(client.GetStringAsync("/w/api.php?action=query&meta=tokens&type=login&format=xml").Result);
        var logintoken = doc.SelectSingleNode("//tokens/@logintoken").Value;
        var result = client.PostAsync("/w/api.php", new FormUrlEncodedContent(new Dictionary<string, string> { { "action", "login" }, { "lgname", username }, { "lgpassword", password },
            { "lgtoken", logintoken }, { "format", "xml" } })).Result;
        result.EnsureSuccessStatusCode(); doc.LoadXml(result.Content.ReadAsStringAsync().Result);
        var login = doc.SelectSingleNode("//login");
        if (login?.Attributes["result"]?.Value != "Success")
            throw new InvalidOperationException("Login failed: " + (login?.Attributes["reason"]?.Value ?? login?.Attributes["result"]?.Value ?? doc.OuterXml));
        Console.WriteLine("Logged in as " + login.Attributes["lgusername"]?.Value);
        return client;
    }
    static string AppVersion() //Version aus der Assembly; das SDK hängt "+<Commit>" an, das gehört nicht in den User-Agent
    {
        var info = (System.Reflection.AssemblyInformationalVersionAttribute)Attribute.GetCustomAttribute(System.Reflection.Assembly.GetExecutingAssembly(),
            typeof(System.Reflection.AssemblyInformationalVersionAttribute));
        var version = info?.InformationalVersion ?? System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
        return version.Split('+')[0];
    }
    static void save(string title, string text)
    {
        var doc = new XmlDocument(); doc.LoadXml(site.GetStringAsync("/w/api.php?action=query&format=xml&meta=tokens&type=csrf").Result);
        var token = doc.SelectSingleNode("//tokens/@csrftoken")?.Value;
        if (token == null || token == "+\\") //"+\" ist der Token für nicht angemeldete Benutzer – niemals als IP speichern
            throw new InvalidOperationException("Not logged in, refusing to save " + title);
        var result = site.PostAsync("/w/api.php", new MultipartFormDataContent { { new StringContent("edit"), "action" }, { new StringContent(title), "title" }, { new StringContent(text), "text" },
            { new StringContent("Обновление статистики"), "summary" }, { new StringContent("1"), "bot" }, { new StringContent("1"), "minor" },
            { new StringContent("user"), "assert" }, { new StringContent("xml"), "format" }, { new StringContent(token), "token" } }).Result;
        result.EnsureSuccessStatusCode(); doc.LoadXml(result.Content.ReadAsStringAsync().Result);
        var error = doc.SelectSingleNode("//error");
        if (error != null)
            throw new InvalidOperationException("Saving " + title + " failed: " + error.Attributes["code"]?.Value + " – " + error.Attributes["info"]?.Value);
        var edit = doc.SelectSingleNode("//edit");
        if (edit?.Attributes["result"]?.Value != "Success")
            throw new InvalidOperationException("Saving " + title + " failed: " + doc.OuterXml);
        Console.WriteLine("Saved " + title + (edit.Attributes["nochange"] != null ? " (no change)" : ""));
    }
    static void Main()
    {
        Console.WriteLine("=== CU Statistics Bot " + AppVersion() + " ===");
        var properties = LoadProperties("application.properties");
        url = GetRequiredProperty(properties, "wiki.url");
        username = GetRequiredProperty(properties, "wiki.username");
        password = GetRequiredProperty(properties, "wiki.password");
        ua = "CU-Summary-Bot/" + AppVersion() + " (" + GetRequiredProperty(properties, "wiki.contact") + ")";
        Console.WriteLine("User-Agent: " + ua);
        site = login();
        CUpage = GetRequiredProperty(properties, "wiki.targetPageCU");
        OSpage = GetRequiredProperty(properties, "wiki.targetPageOS");
        CUhalfyear(); CUtotal(); CUyearly(); OShalfyear(); OStotal(); OSyearly();
    }
    static void CUhalfyear()
    {
        var stats = new Dictionary<string, int>();
        using (var r = new XmlTextReader(new StringReader(site.GetStringAsync("/w/api.php?action=query&format=xml&list=allusers&augroup=checkuser&aulimit=max").Result)))
            while (r.Read())
                if (r.Name == "u")
                    stats.Add(r.GetAttribute("name"), 0);
        Console.WriteLine("Found " + stats.Count + " checkusers");
        string query = "/w/api.php?action=query&format=xml&list=checkuserlog&cullimit=max&culto=" + now.AddMonths(-6).ToString("yyyy-MM") + "-01T00:00:00&culfrom=" + now.ToString("yyyy-MM") + "-01T00:00:00";
        CountCheckuserLog(query, stats);
        foreach (var s in stats)
            CUresult += s.Key + "=" + s.Value + "|";
        CUresult = CUresult.TrimEnd('|') + "-->\n";
    }
    static void CUtotal()
    {
        var stats = new Dictionary<string, int>();
        foreach (var cu in culist.Split('|'))
            stats.Add(cu, 0);
        Console.WriteLine("Counting complete checkuser log...");
        CountCheckuserLog("/w/api.php?action=query&format=xml&list=checkuserlog&cullimit=max", stats);
        CUresult += "<!--total:";
        foreach (var s in stats)
            CUresult += s.Key + "=" + s.Value + "|";
        CUresult = CUresult.TrimEnd('|') + "-->\n";
    }
    static void OShalfyear()
    {
        var stats = new Dictionary<string, int>();
        using (var r = new XmlTextReader(new StringReader(site.GetStringAsync("/w/api.php?action=query&format=xml&list=allusers&augroup=suppress&aulimit=max").Result)))
            while (r.Read())
                if (r.Name == "u")
                    stats.Add(r.GetAttribute("name"), 0);
        string cont = ""; var query = "/w/api.php?action=query&format=xml&list=logevents&leprop=user&letype=suppress&lestart=" + now.ToString("yyyy-MM") + "-01T00:00:00&leend=" + now.AddMonths(-6).ToString("yyyy-MM") + "-01T00:00:00&lelimit=max";
        while (cont != null) {
            string apiout = cont == "" ? site.GetStringAsync(query).Result : site.GetStringAsync(query + "&lecontinue=" + Uri.EscapeDataString(cont)).Result;
            string nextCont = null;
            using (var r = new XmlTextReader(new StringReader(apiout)))
                while (r.Read()) {
                    if (r.NodeType == XmlNodeType.Element) {
                        if (r.Name == "continue")
                            nextCont = r.GetAttribute("lecontinue");
                        else if (r.Name == "item") {
                            string os = r.GetAttribute("user");
                            if (os != null && stats.ContainsKey(os))
                                stats[os]++;
                        }
                    }
                }
            cont = nextCont;
        }
        foreach (var s in stats)
            OSresult += s.Key + "=" + s.Value + "|";
        OSresult = OSresult.TrimEnd('|') + "-->\n";
    }
    static void OStotal()
    {
        var stats = new Dictionary<string, int>();
        foreach (var os in oslist.Split('|'))
            stats.Add(os, 0);
        string cont = ""; var query = "/w/api.php?action=query&format=xml&list=logevents&leprop=user&letype=suppress&lelimit=max";
        while (cont != null) {
            string apiout = cont == "" ? site.GetStringAsync(query).Result : site.GetStringAsync(query + "&lecontinue=" + Uri.EscapeDataString(cont)).Result; string nextCont = null;
            using (var r = new XmlTextReader(new StringReader(apiout)))
                while (r.Read()) {
                    if (r.NodeType == XmlNodeType.Element) {
                        if (r.Name == "continue")
                            nextCont = r.GetAttribute("lecontinue");
                        else if (r.Name == "item") {
                            string os = r.GetAttribute("user");
                            if (os != null && stats.ContainsKey(os))
                                stats[os]++;
                        }
                    }
                }
            cont = nextCont;
        }
        OSresult += "<!--total:";
        foreach (var s in stats)
            OSresult += s.Key + "=" + s.Value + "|";
        OSresult = OSresult.TrimEnd('|') + "-->\n";
    }
    static void CUyearly()
    {
        CUresult += "<center>\n{|class=standard\n!Чекъюзер";
        for (int i = CUstart; i <= now.Year; i++)
            CUresult += "!!" + i.ToString().Substring(2);
        var data = new Dictionary<string, Dictionary<int, int>>();
        foreach (var cu in culist.Split('|')) {
            var yeardata = new Dictionary<int, int>();
            for (int year = CUstart; year <= now.Year; year++)
                yeardata.Add(year, 0);
            data.Add(cu, yeardata);
        }

        for (int year = CUstart; year <= now.Year; year++)
        {
            Console.WriteLine("Downloading year: " + year + " from " + now.Year);
            string cont = "", query = "/w/api.php?action=query&format=xml&list=checkuserlog&cullimit=max&culto=" + year + "-01-01T00:00:00&culfrom=" + (year + 1) + "-01-01T00:00:00";
            while (cont != null)
            {
                string url = cont == "" ? query : query + "&culcontinue=" + Uri.EscapeDataString(cont); string apiout = site.GetStringAsync(url).Result; string nextCont = null;
                using (var r = new XmlTextReader(new StringReader(apiout)))
                    while (r.Read()) {
                        if (r.NodeType == XmlNodeType.Element) {
                            if (r.Name == "continue")
                                nextCont = r.GetAttribute("culcontinue");
                            else if (r.Name == "entry") {
                                string cu = r.GetAttribute("checkuser");
                                if (cu != null && data.ContainsKey(cu))
                                    data[cu][year]++;
                            }
                        }
                    }
                cont = nextCont;
            }
        }
        foreach (var cudata in data) {
            CUresult += "\n|-\n|{{u|" + cudata.Key + "}}";
            for (int year = CUstart; year <= now.Year; year++)
                CUresult += "||" + cell(cudata.Value[year]);
        }
        save(CUpage, CUresult + "\n|}</center>");
    }
    static void OSyearly()
    {
        OSresult += "<center>\n{|class=standard\n!Ревизор";
        for (int i = OSstart; i <= now.Year; i++)
            OSresult += "!!" + i.ToString().Substring(2);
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
                string url = cont == "" ? query : query + "&lecontinue=" + Uri.EscapeDataString(cont); string apiout = site.GetStringAsync(url).Result; string nextCont = null;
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
        foreach (var osdata in data)
        {
            OSresult += "\n|-\n|{{u|" + osdata.Key + "}}";
            for (int year = OSstart; year <= now.Year; year++)
                OSresult += "||" + cell(osdata.Value[year]);
        }
        save(OSpage, OSresult + "\n|}</center>");
    }
    static void CountCheckuserLog(string query, Dictionary<string, int> stats)
    {
        string cont = ""; int requests = 0, entries = 0;
        while (cont != null) {
            string url = cont == "" ? query : query + "&culcontinue=" + Uri.EscapeDataString(cont); string apiout = site.GetStringAsync(url).Result; string nextCont = null;
            using (var r = new XmlTextReader(new StringReader(apiout)))
                while (r.Read()) {
                    if (r.NodeType == XmlNodeType.Element) {
                        if (r.Name == "continue")
                            nextCont = r.GetAttribute("culcontinue");
                        else if (r.Name == "entry") {
                            entries++;
                            string cu = r.GetAttribute("checkuser");
                            if (cu != null && stats.ContainsKey(cu)) //инкрементируем счётчик действий только если ЧЮ локальный
                                stats[cu]++;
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
