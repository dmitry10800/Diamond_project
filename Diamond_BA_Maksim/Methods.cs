using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Integration;
using System.Globalization;

namespace Diamond_BA_Maksim
{
    internal class Methods
    {
        private string _currentFileName;
        private int _id = 1;
        internal List<Diamond.Core.Models.LegalStatusEvent> Start(string path, string subCode)
        {
            var legalStatusEvents = new List<Diamond.Core.Models.LegalStatusEvent>();

            var directory = new DirectoryInfo(path);

            var files =  new List<string>();

            foreach (var file in directory.GetFiles("*.tetml", SearchOption.AllDirectories))
            {
                files.Add(file.FullName);
            }

            XElement tet;

            var xElements = new List<XElement>();

            foreach (var item in files)
            {
                _currentFileName = item;

                tet = XElement.Load(item);

                if(subCode == "4")
                {
                    xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                        .SkipWhile(val => !val.Value.StartsWith("OBJAVA PROŠIRENIH EVROPSKIH PATEN TA UPISANIH U REGISTAR PATENATA"))
                       .TakeWhile(val => !val.Value.StartsWith("OBJAVLJIVANJE ZAHTJE A ZA KONSEZUALNI PATENT"))
                       .TakeWhile(val => !val.Value.StartsWith("OBJAVLJIVANJE ZAHTJEVA A KONSEZUALNI PATENT"))
                       .ToList();

                    if (xElements.Count == 0)
                    {
                        xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                            .SkipWhile(val => !val.Value.StartsWith("OBJAVA PROŠIRENIH EVROPSKIH PATE TA UPISANIH U REGISTAR PATENATA"))
                            .TakeWhile(val => !val.Value.StartsWith("OBJAVLJIVANJE ZAHTJE A ZA KONSEZUALNI PATENT"))
                            .TakeWhile(val => !val.Value.StartsWith("OBJAVLJIVANJE ZAHTJEVA A KONSEZUALNI PATENT"))
                            .ToList();
                    }
                    
                    var notes = Regex.Split(MakeText(xElements, subCode), @"(?=\(11\)\s\D{2}\/.+)", RegexOptions.Singleline)
                       .Where(val => !string.IsNullOrEmpty(val) && val.StartsWith("(11)")).ToList();

                    foreach (var note in notes)
                    {
                        legalStatusEvents.Add(MakeNote(note, subCode, "BA"));
                    }
                }

                if (subCode == "31")
                {
                    xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                        .SkipWhile(val => !val.Value.StartsWith("БЈАВА ЗАХТЈЕВА"))
                        .TakeWhile(val => !val.Value.StartsWith("INDEKS BROJEVA OBJA"))
                        .ToList();

                    var notes = Regex.Split(MakeText(xElements, subCode), @"(?=\(51\)\s.+)", RegexOptions.Singleline)
                        .Where(val => !string.IsNullOrEmpty(val) && val.StartsWith("(51)")).ToList();

                    foreach (var note in notes)
                    {
                        legalStatusEvents.Add(MakeNote(note, subCode, "AC"));
                    }
                }
            }
            return legalStatusEvents;
        }
        internal Diamond.Core.Models.LegalStatusEvent MakeNote(string note, string subCode, string sectionCode)
        {
            var legalStatus = new Diamond.Core.Models.LegalStatusEvent()
            {
                Id = _id++,
                SectionCode = sectionCode,
                SubCode = subCode,
                GazetteName = Path.GetFileName(_currentFileName.Replace(".tetml", ".pdf")),
                CountryCode = "BA",
                Biblio = new Biblio(),
                LegalEvent = new LegalEvent()
            };

            if(subCode == "4")
            {
                var europeanPatent = new Integration.EuropeanPatent();

                foreach (var inid in MakeInids(note,subCode))
                {
                    if (inid.StartsWith("(11)"))
                    {
                        legalStatus.Biblio.Publication.Number = inid.Replace("(11)", "").Trim();
                    }
                    else if (inid.StartsWith("(21)"))
                    {
                        legalStatus.Biblio.Application.Number = inid.Replace("(21)", "").Trim();
                    }
                    else if (inid.StartsWith("(22)"))
                    {
                        legalStatus.Biblio.Application.Date = inid.Replace("(22)", "").Replace("-", "/").Trim();
                    }
                    else if (inid.StartsWith("(26)"))
                    {
                        legalStatus.Biblio.Publication.Authority = inid.Replace("(26)", "").Trim();
                    }
                    else if (inid.StartsWith("(96)"))
                    {
                        var match = Regex.Match(inid.Replace("(96)", "").Trim(), @"(?<num>.+)\s(?<date>\d{4}\-\d{2}\-\d{2})");

                        if (match.Success)
                        {
                            europeanPatent.AppNumber = match.Groups["num"].Value.Trim();
                            europeanPatent.AppDate = match.Groups["date"].Value.Replace("-", "/").Trim();
                        }
                    }
                    else if (inid.StartsWith("(97)"))
                    {
                        europeanPatent.PubDate = inid.Replace("(97)", "").Replace("-", "/").Trim();
                    }
                    else if (inid.StartsWith("(51)"))
                    {
                        var ipcs = Regex.Split(inid.Replace("(51)", "").Replace("\r", "").Replace("\n", " ").Trim(), @",").Where(val => !string.IsNullOrEmpty(val)).ToList();

                        foreach (var ipc in ipcs)
                        {
                            legalStatus.Biblio.Ipcs.Add(new Integration.Ipc
                            {
                                Class = ipc
                            });
                        }
                    }
                    else if (inid.StartsWith("(73)"))
                    {
                        var assigneesList = Regex.Split(inid.Replace("(73)", "").Trim(), @"(?<=\n[A-Z]{2}\n)").Where(val => !string.IsNullOrEmpty(val)).ToList();

                        foreach (var assignee in assigneesList)
                        {
                            var assigMatch = Regex.Match(assignee.Trim(), @"(?<name>.+)\n(?<adress>(.+\n){0,5}.+)\n(?<country>[A-Z]{2})");

                            if (assigMatch.Success)
                            {
                                legalStatus.Biblio.Assignees.Add(new Integration.PartyMember
                                {
                                    Name = assigMatch.Groups["name"].Value.Trim(),
                                    Address1 = assigMatch.Groups["adress"].Value.Replace("\r", "").Replace("\n", " ").Trim(),
                                    Country = assigMatch.Groups["country"].Value.Trim()
                                });
                            }
                        }
                    }
                    else if (inid.StartsWith("(72)"))
                    {
                        var inventorsList = Regex.Split(inid.Replace("(72)", "").Trim(), @"(?<=\n[A-Z]{2}\n)").Where(val => !string.IsNullOrEmpty(val)).ToList();

                        foreach (var inventor in inventorsList)
                        {
                            var inventorMatch = Regex.Match(inventor.Trim(), @"(?<name>.+)\n(?<adress>(.+\n){0,5}.+)\n(?<country>[A-Z]{2})");

                            if (inventorMatch.Success)
                            {
                                legalStatus.Biblio.Inventors.Add(new Integration.PartyMember
                                {
                                    Name = inventorMatch.Groups["name"].Value.Trim(),
                                    Address1 = inventorMatch.Groups["adress"].Value.Replace("\r", "").Replace("\n", " ").Trim(),
                                    Country = inventorMatch.Groups["country"].Value.Trim()
                                });
                            }
                        }
                    }
                    else if (inid.StartsWith("(74)"))
                    {
                        var agentsList = Regex.Split(inid.Replace("(74)", "").Trim(), @"(?<=\n[A-Z]{2}\n)").Where(val => !string.IsNullOrEmpty(val)).ToList();

                        foreach (var agent in agentsList)
                        {
                            var agentMatch = Regex.Match(agent.Trim(), @"(?<name>.+)\n(?<adress>(.+\n){0,5}.+)\n(?<country>[A-Z]{2})");

                            if (agentMatch.Success)
                            {
                                legalStatus.Biblio.Agents.Add(new Integration.PartyMember
                                {
                                    Name = agentMatch.Groups["name"].Value.Trim(),
                                    Address1 = agentMatch.Groups["adress"].Value.Replace("\r", "").Replace("\n", " ").Trim(),
                                    Country = agentMatch.Groups["country"].Value.Trim()
                                });
                            }
                        }
                    }
                    else if (inid.StartsWith("(54)"))
                    {
                        legalStatus.Biblio.Titles.Add(new Integration.Title
                        {
                            Language = "HR",
                            Text = inid.Replace("(54)", "").Replace("\r", "").Replace("\n", " ").Trim()
                        });
                    }
                    else if (inid.StartsWith("(30)"))
                    {
                        var prioritiesList = Regex.Split(inid.Replace("(30)", "").Replace("\r", "").Replace("\n", " ").Trim(), @"(?<=\s[A-Z]{2}\s)")
                            .Where(val => !string.IsNullOrEmpty(val)).ToList();

                        foreach (var priority in prioritiesList)
                        {
                            var match = Regex.Match(priority.Trim(), @"(?<num>.+)\s(?<date>\d{4}\-\d{2}\-\d{2}).+(?<country>[A-Z]{2})");

                            if (match.Success)
                            {
                                legalStatus.Biblio.Priorities.Add(new Integration.Priority
                                {
                                    Country = match.Groups["country"].Value.Trim(),
                                    Date = match.Groups["date"].Value.Replace("-", "/"),
                                    Number = match.Groups["num"].Value.Trim()
                                });
                            }
                        }
                    }
                    else if (inid.StartsWith("(57)"))
                    {
                        legalStatus.Biblio.Claims.Add(new DiamondProjectClasses.Claim
                        {
                            Number = "1",
                            Text = inid.Replace("(57)", "").Replace("\r", "").Replace("\n", " ").Trim(),
                            Language = "HR"
                        });
                    }
                    else if (inid.StartsWith("(57n)"))
                    {
                        var match = Regex.Match(inid.Replace("(57n)", "").Replace("\r", "").Replace("\n", " ").Trim(), @"(?<text>.+):\s(?<num>\d{1,3})");

                        if (match.Success)
                        {
                            legalStatus.LegalEvent.Note = "|| " + match.Groups["text"].Value.Trim() + " | " + match.Groups["num"].Value.Trim();
                            legalStatus.LegalEvent.Language = "HR";

                            legalStatus.LegalEvent.Translations.Add(new Integration.NoteTranslation
                            {
                                Language = "EN",
                                Tr = "|| The number of other claims | " + match.Groups["num"].Value.Trim(),
                                Type = "INID"
                            });
                        }
                    }
                    else Console.WriteLine($"{inid} --- not processed");
                }
                legalStatus.Biblio.EuropeanPatents.Add(europeanPatent);
            }

            if (subCode == "31")
            {
                var europeanPatent = new Integration.EuropeanPatent();

                var inids = MakeInids(note, subCode);

                foreach (var inid in inids)
                {
                    if (inid.StartsWith("(96)"))
                    {
                        var tmp = Regex.Split(inid.Replace("(96)", "").Replace("(97)","").Trim(), "\n").Where(val => !string.IsNullOrEmpty(val) && val != ".").ToList();

                        if (tmp.Count == 2)
                        {
                            for (var i = 0; i < tmp.Count; i++)
                            {
                                if (i == 0)
                                {
                                    var match96 = Regex.Match(tmp[0].Trim(), @"^(?<code>[A-Z]{2})\s+(?<num>.+?),?\s+(?<date>\d{1,2}/\d{1,2}/\d{4})$");

                                    if (match96.Success && DateTime.TryParseExact(match96.Groups["date"].Value, "M/d/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var appDate))
                                    {
                                        europeanPatent.AppCountry = match96.Groups["code"].Value;
                                        europeanPatent.AppNumber = match96.Groups["num"].Value.Trim();
                                        europeanPatent.AppDate = appDate.ToString("yyyy'/'MM'/'dd", CultureInfo.InvariantCulture);
                                    }
                                    else
                                    {
                                        Console.WriteLine($"{inid} --- 96 regex or date wrong");
                                    }
                                }

                                if (i == 1)
                                {
                                    var match97 = Regex.Match(tmp[i].Trim(), @"^(?<num>.+?),?\s+(?<date>\d{1,2}/\d{1,2}/\d{4})(?=\s|,|$)");

                                    if (match97.Success && DateTime.TryParseExact(match97.Groups["date"].Value, "M/d/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var pubDate))
                                    {
                                        europeanPatent.PubNumber = match97.Groups["num"].Value.Replace(" ", "").Trim();
                                        europeanPatent.PubDate = pubDate.ToString("yyyy'/'MM'/'dd", CultureInfo.InvariantCulture);
                                    }
                                    else
                                    {
                                        Console.WriteLine($"{tmp[i]} --- 97 regex or date wrong");
                                    }
                                }
                            }
                        }
                        else
                        {
                            var match96 = Regex.Match(inid.Replace("(96)", "").Replace("(97)", "").Trim(), @"^(?<code>[A-Z]{2})\s+(?<num>.+?),?\s+(?<date>\d{1,2}/\d{1,2}/\d{4})$");

                            if (match96.Success && DateTime.TryParseExact(match96.Groups["date"].Value, "M/d/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var appDate))
                            {
                                europeanPatent.AppCountry = match96.Groups["code"].Value;
                                europeanPatent.AppNumber = match96.Groups["num"].Value.Trim();
                                europeanPatent.AppDate = appDate.ToString("yyyy'/'MM'/'dd", CultureInfo.InvariantCulture);
                            }
                            else
                            {
                                Console.WriteLine($"{inid} --- 96 regex or date wrong");
                            }
                        }
                    }
                    else if (inid.StartsWith("(97)"))
                    {
                        var tmp = inid.Replace("(97)", "").Replace("\n", "").Replace("\r", "").Replace(".","").Trim();
                        if (!string.IsNullOrEmpty(tmp))
                        {
                            var match97 = Regex.Match(tmp.Trim(), @"^(?<num>.+?),?\s+(?<date>\d{1,2}/\d{1,2}/\d{4})(?=\s|,|$)");

                            if (match97.Success && DateTime.TryParseExact(match97.Groups["date"].Value, "M/d/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var pubDate))
                            {
                                europeanPatent.PubNumber = match97.Groups["num"].Value.Replace(" ", "").Trim();
                                europeanPatent.PubDate = pubDate.ToString("yyyy'/'MM'/'dd", CultureInfo.InvariantCulture);
                            }
                            else
                            {
                                Console.WriteLine($"{tmp} --- 97 regex or date wrong");
                            }
                        }
                    }
                    else if (inid.StartsWith("(51)"))
                    {
                        var ipcrs = Regex.Split(inid.Replace("(51) MKP", "").Replace("\r", ""), @"\n").Where(val => !string.IsNullOrEmpty(val)).ToList();

                        foreach (var ipcr in ipcrs)
                        {
                            if (ipcr.Contains("(97)"))
                            {
                                var match = Regex.Match(ipcr.Trim(), @"(?<class>.+)\s?(?<ver>\d{4})\s?\(97");

                                if (match.Success)
                                {
                                    legalStatus.Biblio.Ipcs.Add(new Ipc
                                    {
                                        Class = match.Groups["class"].Value.Trim(),
                                        Date = match.Groups["ver"].Value.Trim()
                                    });
                                }
                                else
                                {
                                    Console.WriteLine($"{ipcr.Trim()} --- 51 regex wrong");
                                }
                            }
                            else
                            {
                                var match = Regex.Match(ipcr.Trim(), @"(?<class>.+)\s?(?<ver>\d{4})");

                                if (match.Success)
                                {
                                    legalStatus.Biblio.Ipcs.Add(new Ipc
                                    {
                                        Class = match.Groups["class"].Value.Trim(),
                                        Date = match.Groups["ver"].Value.Trim()
                                    });
                                }
                                else
                                {
                                    Console.WriteLine($"{ipcr.Trim()} --- 51 regex wrong");
                                }
                            }
                        }
                    }
                    else if (inid.StartsWith("(31)"))
                    {
                        var priorities = Regex.Split(inid.Replace("(31)", "").Replace("(32)", "").Replace("(33)", "").Replace("..","").Replace(" . "," ").Replace(". "," ").Replace("  ", " ").Trim(), "\n")
                            .Where(val => !string.IsNullOrEmpty(val)).ToList();

                        foreach (var priority in priorities)
                        {
                            var match = Regex.Match(priority.Trim(), @"(?<num>.+)\s(?<date>\d{4}-\d{2}-\d{2})\s(?<code>[A-Z]{2})");

                            if (match.Success)
                            {
                                legalStatus.Biblio.Priorities.Add(new Priority()
                                {
                                    Country = match.Groups["code"].Value.Trim(),
                                    Number = match.Groups["num"].Value.Trim(),
                                    Date = match.Groups["date"].Value.Replace("-","/").Trim()
                                });
                            }
                            else
                            {
                                Console.WriteLine($"{priority} --- 30 regex wrong");
                            }
                        }
                    }
                    else if (inid.StartsWith("(54)"))
                    {
                        legalStatus.Biblio.Titles.Add(new Title
                        {
                            Language = "EN",
                            Text = inid.Replace("(54)", "").Replace("\r", "").Replace("\n", " ").Trim()
                        });
                    }
                    else if (inid.StartsWith("(72)"))
                    {
                        var inventors = Regex.Split(inid.Replace("(72)", "").Replace("\r", "").Replace("\n", " ").Replace(",,", ",").Replace("  "," ").Trim(), @"(?<=,\s[A-Z]{2})\s+(?=[\p{Lu}][\p{Lu}\p{M}'’ -]*,)")
                            .Where(x => !string.IsNullOrWhiteSpace(x))
                            .ToList();

                        foreach (var inventor in inventors)
                        {
                            var match = Regex.Match(inventor.Trim(), @"^(?<name>[^,]+,[^,]+),\s*(?<adress>.+),\s*(?<code>[A-Z]{2})$");

                            if (match.Success)
                            {
                                legalStatus.Biblio.Inventors.Add(new PartyMember()
                                {
                                    Country = match.Groups["code"].Value.Trim(),
                                    Address1 = match.Groups["adress"].Value.Trim(),
                                    Name = match.Groups["name"].Value.Replace(",","").Trim()
                                });
                            }
                            else
                            {
                                var match1 = Regex.Match(inventor.Trim(), @"^(?<name>.+?),\s*(?<adress>.+),\s*(?<code>[A-Z]{2})$");

                                if (match1.Success)
                                {
                                    legalStatus.Biblio.Inventors.Add(new PartyMember()
                                    {
                                        Country = match1.Groups["code"].Value.Trim(),
                                        Address1 = match1.Groups["adress"].Value.Trim(),
                                        Name = match1.Groups["name"].Value.Trim()
                                    });
                                }
                                else
                                {
                                    Console.WriteLine($"{inventor} --- 72 regex wrong");
                                }
                            }
                        }
                    }
                    else if (inid.StartsWith("(71)"))
                    {
                        var applicants = Regex.Split(inid.Replace("(71)", "").Replace("(72)", "").Replace("\r", "").Replace("\n", " ").Replace(",,", ",").Replace("  ", " ").Trim(), @"(?<=,\s[A-Z]{2})\s+(?=[\p{Lu}][\p{Lu}\p{M}'’ -]*,)")
                            .Where(x => !string.IsNullOrWhiteSpace(x))
                            .ToList();

                        foreach (var applicant in applicants)
                        {
                            var match = Regex.Match(applicant.Trim(), @"^(?<name>.+?),\s*(?<adress>.+),\s*(?<code>[A-Z]{2})$");

                            if (match.Success)
                            {
                                legalStatus.Biblio.Applicants.Add(new PartyMember()
                                {
                                    Country = match.Groups["code"].Value.Trim(),
                                    Address1 = match.Groups["adress"].Value.Trim(),
                                    Name = match.Groups["name"].Value.Trim()
                                });
                            }
                            else
                            {
                                Console.WriteLine($"{applicant} --- 71 regex wrong");
                            }
                        }
                    }

                    else
                    {
                        Console.WriteLine($"{inid}  --- not process");
                    }
                }
                legalStatus.Biblio.EuropeanPatents.Add(europeanPatent);
            }
            return legalStatus;
        }
        internal string MakeText(List<XElement> xElements, string subCode)
        {
            var sb = new StringBuilder();

            if (subCode == "31")
            {
                foreach (var xElement in xElements)
                {
                    sb = sb.AppendLine(xElement.Value);
                }

                return sb.ToString();
            }

            foreach (var xElement in xElements)
            {
                sb = sb.Append(xElement.Value + " ");
            }
            return sb.ToString();
        }
        internal List<string> MakeInids (string note, string subCode)
        {
            var inids = new List<string>();

            if (subCode == "31")
            {
                var match31 = Regex.Match(note, @"(?<inid51>\(51\)\s.+)(?<other>\(96\).+)(?<inid31>\(31\).+)(?<other2>\(54\).+)", RegexOptions.Singleline);

                if (match31.Success)
                {
                    inids = Regex.Split(match31.Groups["other"].Value.Trim(), @"(?=\(\d{2}\).+)").Where(val => !string.IsNullOrEmpty(val)).ToList();
                    inids.Add(match31.Groups["inid51"].Value.Trim());
                    inids.Add(match31.Groups["inid31"].Value.Trim());

                    var inidsTmp = Regex.Split(match31.Groups["other2"].Value.Trim(), @"(?=\(\d{2}\).+)").Where(val => !string.IsNullOrEmpty(val)).ToList();
                    inids.AddRange(inidsTmp);
                }
                else
                {
                    var match31second = Regex.Match(note, @"(?<inid51>\(51\)\s.+)(?<other>\(96\).+)", RegexOptions.Singleline);

                    if (match31second.Success)
                    {
                        inids = Regex.Split(match31second.Groups["other"].Value.Trim(), @"(?=\(\d{2}\).+)").Where(val => !string.IsNullOrEmpty(val)).ToList();
                        inids.Add(match31second.Groups["inid51"].Value.Trim());
                    }
                    else
                    {
                        Console.WriteLine(note + "--- not split inids");
                    }
                }

                return inids;
            }

            var match = Regex.Match(note, @"(?<firstPart>.+)\s(?<priority>\(31\).+)\s(?<secondPart>\(96\).+)\s(?<inid57>\(57\).+)\s(?<note>Broj.+)", RegexOptions.Singleline);

            if (match.Success)
            {
                inids = Regex.Split(match.Groups["firstPart"].Value.Trim() +" "+ match.Groups["secondPart"].Value.Trim(), @"(?=\(\d{2}\).+)").Where(val => !string.IsNullOrEmpty(val)).ToList();

                inids.Add("(30) " + match.Groups["priority"].Value.Replace("(31)", "").Replace("(32)", "").Replace("(33)", "").Trim());

                inids.Add(match.Groups["inid57"].Value.Trim());

                inids.Add("(57n) " + match.Groups["note"].Value.Trim());
            }
            else
            {
                var match1 = Regex.Match( note, @"(?<firstPart>.+)\s(?<inid57>\(57\).+)\s(?<note>Broj.+)", RegexOptions.Singleline);

                if (match1.Success)
                {
                    inids = Regex.Split(match1.Groups["firstPart"].Value.Trim(), @"(?=\(\d{2}\).+)").Where(val => !string.IsNullOrEmpty(val)).ToList();

                    inids.Add(match1.Groups["inid57"].Value.Trim());

                    inids.Add("(57n) " + match1.Groups["note"].Value.Trim());
                }
                else Console.WriteLine($"{note} - not split");
            }
            return inids;
        }
    }
}
