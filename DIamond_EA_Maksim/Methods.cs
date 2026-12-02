using Integration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace DIamond_EA_Maksim
{
    class Methods
    {
        private string _currentFileName;
        private int _id = 1;

        internal List<Diamond.Core.Models.LegalStatusEvent> Start(string path, string subCode)
        {
            var statusEvents = new List<Diamond.Core.Models.LegalStatusEvent>();

            var directory = new DirectoryInfo(path);

            var files = new List<string>();

            foreach (var file in directory.GetFiles("*.tetml", SearchOption.AllDirectories))
            {
                files.Add(file.FullName);
            }

            XElement tet;

            var xElements = new List<XElement>();

            foreach (var tetml in files)
            {
                _currentFileName = tetml;

                tet = XElement.Load(tetml);

                if (subCode == "5")
                {
                    xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                             .SkipWhile(val => !val.Value.StartsWith("FA9A ОТЗЫВ ЗАЯВКИ "))
                             .TakeWhile(val => !val.Value.StartsWith("Период публикации сведений в бюллетене"))
                             .TakeWhile(val => !val.Value.StartsWith("ЕВРАЗИЙСКАЯ ПАТЕНТНАЯ ОРГАНИЗАЦИЯ (ЕАПО)"))
                             .ToList();

                    var notes = Regex.Split(BuildText(xElements).Replace("\r", "").Replace("\n", " "), @"(?=\d{9}\s)")
                        .Where(val => !string.IsNullOrEmpty(val)).Where(val => val.StartsWith("2")).ToList();

                    foreach (var note in notes)
                    {
                        statusEvents.Add(SplitNote(note, subCode, "FA9A"));
                    }
                }
                else
                    if (subCode == "9")
                    {
                        xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                                 .SkipWhile(val => !val.Value.StartsWith("PC1A РЕГИСТРАЦИЯ ПЕРЕДАЧИ ПРАВА НА ЕВРАЗИЙСКУЮ ЗАЯВКУ ПУТЕМ УСТУПКИ ПРАВА"))
                                 .TakeWhile(val => !val.Value.StartsWith("Период публикации сведений в бюллетене"))
                                 .TakeWhile(val => !val.Value.StartsWith("ЕВРАЗИЙСКАЯ ПАТЕНТНАЯ ОРГАНИЗАЦИЯ (ЕАПО)"))
                                 .ToList();

                        var notes = Regex.Split(BuildText(xElements).Replace("\r", "").Replace("\n", " "), @"(?=\d{9}\s[A-Z])")
                            .Where(val => !string.IsNullOrEmpty(val)).Where(val => val.StartsWith("2")).ToList();

                        foreach (var note in notes)
                        {
                            statusEvents.Add(SplitNote(note, subCode, "PC1A"));
                        }
                    }
                    else
                        if (subCode == "11")
                        {
                            xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                                    .SkipWhile(val => !val.Value.StartsWith("MK4A ПРЕКРАЩЕНИЕ ДЕЙСТВИЯ ЕВРАЗИЙСКОГО ПАТЕНТА ВВИДУ ИСТЕЧЕНИЯ СРОКА ДЕЙСТВИЯ "))
                                    .TakeWhile(val => !val.Value.StartsWith("ЕВРАЗИЙСКАЯ ПАТЕНТНАЯ ОРГАНИЗАЦИЯ (ЕАПО)"))
                                    .ToList();

                            if (xElements.Count == 0 || xElements == null)
                            {
                                xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                                    .ToList();
                            }

                            var notes = Regex.Split(BuildText(xElements).Replace("\r", "").Replace("\n", " "), @"(?=0\d{5}\s)")
                                .Where(val => !string.IsNullOrEmpty(val)).Where(val => val.StartsWith("0")).ToList();

                            foreach (var note in notes)
                            {
                                statusEvents.Add(SplitNote(note, subCode, "MK4A"));
                            }
                        }
                        else
                            if (subCode == "12")
                            {
                                xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                                       .SkipWhile(val => !val.Value.StartsWith("MM4A ДОСРОЧНОЕ ПРЕКРАЩЕНИЕ ДЕЙСТВИЯ ЕВРАЗИЙСКОГО ПАТЕНТА ИЗ-ЗА НЕУПЛАТЫ В УСТАНОВЛЕННЫЙ СРОК"))
                                       .TakeWhile(val => !val.Value.StartsWith("Период публикации сведений в бюллетене"))
                                       .TakeWhile(val => !val.Value.StartsWith("ЕВРАЗИЙСКАЯ ПАТЕНТНАЯ ОРГАНИЗАЦИЯ (ЕАПО)"))
                                       .ToList();

                                if (xElements.Count == 0 || xElements == null)
                                {
                                    xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                                        .ToList();
                                }

                                var notes = Regex.Split(BuildText(xElements).Replace("\r", "").Replace("\n", " "), @"(?=0\d{5}\s)")
                                    .Where(val => !string.IsNullOrEmpty(val)).Where(val => val.StartsWith("0")).ToList();


                                foreach (var note in notes)
                                {
                                    statusEvents.Add(SplitNote(note, subCode, "MK"));
                                }
                            }
                            else
                                if (subCode == "14")
                                {
                                    xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                                           .SkipWhile(val => !val.Value.StartsWith("NF4A ВОССТАНОВЛЕНИЕ ПРАВА НА ЕВРАЗИЙСКИЙ ПАТЕНТ (18)"))
                                           .TakeWhile(val => !val.Value.StartsWith("ЕВРАЗИЙСКАЯ ПАТЕНТНАЯ ОРГАНИЗАЦИЯ (ЕАПО)"))
                                           .ToList();

                                    if (xElements.Count == 0 || xElements == null)
                                    {
                                        xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                                            .ToList();
                                    }

                                    var notes = Regex.Split(BuildText(xElements).Replace("\r", "").Replace("\n", " "), @"(?=\d{6}\s[A-Z])")
                                        .Where(val => !string.IsNullOrEmpty(val)).Where(val => val.StartsWith("0")).ToList();

                                    foreach (var note in notes)
                                    {
                                        statusEvents.Add(SplitNote(note, subCode, "NF4A"));
                                    }
                                }
                                else
                                    if (subCode == "31")
                                    {
                                        xElements = tet.Descendants().Where(val => val.Name.LocalName == "Text")
                                                 .SkipWhile(val => !val.Value.StartsWith("PC4A РЕГИСТРАЦИЯ ПЕРЕДАЧИ ПРАВА НА ЕВРАЗИЙСКИЙ ПАТЕНТ ПУТЕМ УСТУПКИ ПРАВА (53)") && !val.Value.StartsWith("PC4A РЕГИСТРАЦИЯ ПЕРЕДАЧИ ПРАВА НА ЕВРАЗИЙСКИЙ ПАТЕНТ ПУТЕМ УСТУПКИ ПРАВА (86)"))
                                                 .TakeWhile(val => !val.Value.StartsWith("ЕВРАЗИЙСКАЯ ПАТЕНТНАЯ ОРГАНИЗАЦИЯ (ЕАПО)"))
                                                 .ToList();

                                        var notes = Regex.Split(BuildText(xElements).Replace("\r", "").Replace("\n", " "), @"(?=[0-9]{6}\s[A-Z])")
                                            .Where(val => !string.IsNullOrEmpty(val)).Where(val => val.StartsWith("0")).ToList();

                                        foreach (var note in notes)
                                        {
                                            statusEvents.Add(SplitNote(note, subCode, "PC4A"));
                                        }
                                    }
            }
            return statusEvents;
        }
        internal string BuildText(List<XElement> xElements)
        {
            string fullText = null;

            foreach (var text in xElements)
            {
                fullText += text.Value.Trim() + " ";
            }
            return fullText;
        }

        internal Diamond.Core.Models.LegalStatusEvent SplitNote(string note, string subCode, string sectionCode)
        {
            var legal = new Diamond.Core.Models.LegalStatusEvent()
            {
                CountryCode = "EA",
                SectionCode = sectionCode,
                SubCode = subCode,
                Id = _id++,
                GazetteName = Path.GetFileName(_currentFileName.Replace(".tetml", ".pdf"))
            };

            var biblio = new Biblio()
            {
                Assignees = new List<PartyMember>(),
                Applicants = new List<PartyMember>()
            };

            var legalEvent = new LegalEvent()
            {
                Translations = new List<NoteTranslation>()
            };
            var noteTranslation = new NoteTranslation();

            legal.NewBiblio = new Biblio()
            {
                Applicants = new List<PartyMember>(),
                Assignees = new List<PartyMember>()
            };

            if (subCode == "5")
            {
                var match = Regex.Match(note.Trim(), @"(?<appNum>\d+)\s(?<pubKind>\D\d+)\s(?<date43>\d{4}.\d{2}.\d{2})\s(?<note>.+)\s(?<leDate>\d{4}.\d{2}.\d{2})\s(?<noteDate>\d{4}.\d{2}.\d{2})");

                if (match.Success)
                {
                    biblio.Application.Number = match.Groups["appNum"].Value.Trim();
                    biblio.Publication.Kind = match.Groups["pubKind"].Value.Trim();

                    biblio.Publication.Date = match.Groups["date43"].Value.Replace(".", "/").Trim();

                    legalEvent.Note = "|| № Бюллетеня, в котором была опубликована заявка | " + match.Groups["note"].Value.Replace("N o", "№").Trim()
                        + "\n" + "|| Дата публикации извещения | " + match.Groups["noteDate"].Value.Replace(".", "/").Trim();
                    legalEvent.Language = "RU";

                    noteTranslation.Language = "EN";
                    noteTranslation.Type = "INID";
                    noteTranslation.Tr = "|| Application publication Bulletin No. | " + match.Groups["note"].Value.Replace("N o", "No.").Trim()
                        + "\n" + "|| Publication date of notice | " + match.Groups["noteDate"].Value.Replace(".", "/").Trim();

                    legalEvent.Translations.Add(noteTranslation);

                    legalEvent.Date = match.Groups["leDate"].Value.Replace(".", "/").Trim();
                }
                else
                {
                    var match1 = Regex.Match(note.Trim(), @"(?<appNum>\d+)\s(?<date43>\d{4}.\d{2}.\d{2})\s(?<leDate>\d{4}.\d{2}.\d{2})\s(?<noteDate>\d{4}.\d{2}.\d{2})\s(?<pubKind>\D\d+)\s(?<note>.+)");

                    if (match1.Success)
                    {
                        biblio.Application.Number = match1.Groups["appNum"].Value.Trim();
                        biblio.Publication.Kind = match1.Groups["pubKind"].Value.Trim();

                        biblio.Publication.Date = match1.Groups["date43"].Value.Replace(".", "/").Trim();

                        legalEvent.Note = "|| № Бюллетеня, в котором была опубликована заявка | " + match1.Groups["note"].Value.Replace("N o", "№").Trim()
                            + "\n" + "|| Дата публикации извещения | " + match1.Groups["noteDate"].Value.Replace(".", "/").Trim();
                        legalEvent.Language = "RU";

                        noteTranslation.Language = "EN";
                        noteTranslation.Type = "INID";
                        noteTranslation.Tr = "|| Application publication Bulletin No. | " + match1.Groups["note"].Value.Replace("N o", "No.").Trim()
                            + "\n" + "|| Publication date of notice | " + match1.Groups["noteDate"].Value.Replace(".", "/").Trim();

                        legalEvent.Translations.Add(noteTranslation);

                        legalEvent.Date = match1.Groups["leDate"].Value.Replace(".", "/").Trim();
                    }
                    else Console.WriteLine($"{note} - 5");

                }
                legal.LegalEvent = legalEvent;
                legal.Biblio = biblio;
            }
            if (subCode == "9")
            {
                var match = Regex.Match(note.Trim(), @"(?<appNum>\d+)\s(?<appKind>\D\d+)\s(?<date43>\d{4}.\d{2}.\d{2})\s(?<note>N\s?o\s?\d+)\s(?<applicants>.+)\s(?<leDate>\d{4}.\d{2}.\d{2})\s(?<noteDate>\d{4}.\d{2}.\d{2})");

                if (match.Success)
                {
                    biblio.Application.Number = match.Groups["appNum"].Value.Trim();
                    biblio.Publication.Kind = match.Groups["appKind"].Value.Trim();

                    biblio.Publication.Date = match.Groups["date43"].Value.Replace(".", "/").Trim();

                    legalEvent.Note = "|| № Бюллетеня, в котором была опубликована заявка | " + match.Groups["note"].Value.Replace("N o", "№").Trim()
                        + "\n" + "|| Дата публикации извещения | " + match.Groups["noteDate"].Value.Replace(".", "/").Trim();
                    legalEvent.Language = "RU";

                    noteTranslation.Language = "EN";
                    noteTranslation.Type = "INID";
                    noteTranslation.Tr = "|| Application publication Bulletin No. | " + match.Groups["note"].Value.Replace("N o", "No.").Trim()
                        + "\n" + "|| Publication date of notice | " + match.Groups["noteDate"].Value.Replace(".", "/").Trim();

                    legalEvent.Translations.Add(noteTranslation);

                    legalEvent.Date = match.Groups["leDate"].Value.Replace(".", "/").Trim();

                    var applicantsTemp = Regex.Split(match.Groups["applicants"].Value.Trim(), @"(?<=\))").Where(val => !string.IsNullOrEmpty(val)).ToList();
                    List<string> applicants = new();

                    foreach (var applicantTemp in applicantsTemp)
                    {
                        if (applicantTemp.Contains(";"))
                        {
                            applicants = Regex.Split(applicantTemp, @";").Where(val => !string.IsNullOrEmpty(val)).ToList();
                        }
                        else applicants.Add(applicantTemp);
                    }

                    if (applicants.Count % 2 != 0)
                    {
                        for (var i = 0; i < applicants.Count; i++)
                        {
                            if (i == applicants.Count - 1)
                            {
                                var match1 = Regex.Match(applicants[i].Trim(), @"(?<name>.+)\((?<country>[A-Z]{2})");
                                if (match1.Success)
                                {
                                    legal.NewBiblio.Applicants.Add(new PartyMember
                                    {
                                        Name = match1.Groups["name"].Value.Trim(),
                                        Country = match1.Groups["country"].Value.Trim()
                                    });
                                }
                                else Console.WriteLine($"{applicants[i]} - не обработался в Новом Библио ");
                            }
                            else
                            {
                                var match1 = Regex.Match(applicants[i].Trim(), @"(?<name>.+)\((?<country>[A-Z]{2})");
                                if (match1.Success)
                                {
                                    biblio.Applicants.Add(new PartyMember
                                    {
                                        Name = match1.Groups["name"].Value.Trim(),
                                        Country = match1.Groups["country"].Value.Trim()
                                    });
                                }
                                else
                                {
                                    biblio.Applicants.Add(new PartyMember
                                    {
                                        Name = applicants[i].Trim()
                                    });
                                }
                            }
                        }
                    }
                    else
                    {
                        for (var i = 0; i < applicants.Count / 2; i++)
                        {
                            var match1 = Regex.Match(applicants[i].Trim(), @"(?<name>.+)\((?<country>[A-Z]{2})");
                            if (match1.Success)
                            {
                                biblio.Applicants.Add(new PartyMember
                                {
                                    Name = match1.Groups["name"].Value.Trim(),
                                    Country = match1.Groups["country"].Value.Trim()
                                });
                            }
                            else
                            {
                                biblio.Applicants.Add(new PartyMember
                                {
                                    Name = applicants[i].Trim()
                                });
                            }
                        }


                        for (var i = applicants.Count / 2; i < applicants.Count; i++)
                        {
                            var match1 = Regex.Match(applicants[i].Trim(), @"(?<name>.+)\((?<country>[A-Z]{2})");
                            if (match1.Success)
                            {
                                legal.NewBiblio.Applicants.Add(new PartyMember
                                {
                                    Name = match1.Groups["name"].Value.Trim(),
                                    Country = match1.Groups["country"].Value.Trim()
                                });
                            }
                            else
                            {
                                biblio.Applicants.Add(new PartyMember
                                {
                                    Name = applicants[i].Trim()
                                });
                            }
                        }
                    }

                }
                else Console.WriteLine($"{note}");

                legal.LegalEvent = legalEvent;
                legal.Biblio = biblio;
            }
            if (subCode == "11")
            {
                var match = Regex.Match(note.Trim(), @"(?<pubNum>\d+)\s(?<pubKind>[A-Z]\d+)\s(?<date45>\d{4}.\d{2}.\d{2})\s(?<noteNum>N\s?o\s?\d+)\s(?<appNum>\d+)\s(?<appDate>\d{4}.\d{2}.\d{2})\s(?<leDate>\d{4}.\d{2}.\d{2})\s(?<leNote>.+)\s(?<leNoteDate>\d{4}.\d{2}.\d{2})");

                if (match.Success)
                {
                    biblio.Publication.Number = match.Groups["pubNum"].Value.Trim();
                    biblio.Publication.Kind = match.Groups["pubKind"].Value.Trim();

                    biblio.DOfPublication = new()
                    {
                        date_45 = match.Groups["date45"].Value.Replace(".", "/").Trim()
                    };

                    legalEvent.Note = "|| № Бюллетеня, в котором был опубликован патент | " + match.Groups["noteNum"].Value.Replace("N o", "№").Trim()
                        + "\n" + "|| Код государства, в котором истек срок действия патента | " + match.Groups["leNote"].Value.Trim()
                    + "\n" + "|| Дата публикации извещения | " + match.Groups["leNoteDate"].Value.Replace(".", "/").Trim();
                    legalEvent.Language = "RU";

                    noteTranslation.Language = "EN";
                    noteTranslation.Type = "INID";
                    noteTranslation.Tr = "|| Eurasian patent publication Bulletin No. | " + match.Groups["noteNum"].Value.Replace("N o", "No.").Trim()
                        + "\n" + "|| Country code where the patent is expired | " + match.Groups["leNote"].Value.Trim()
                    + "\n" + "|| Publication date of notice | " + match.Groups["leNoteDate"].Value.Replace(".", "/").Trim();

                    legalEvent.Translations.Add(noteTranslation);
                    biblio.Application.Number = match.Groups["appNum"].Value.Trim();
                    biblio.Application.Date = match.Groups["appDate"].Value.Replace(".", "/").Trim();

                    legalEvent.Date = match.Groups["leDate"].Value.Replace(".", "/").Trim();

                }
                else
                {
                    var match1 = Regex.Match(note.Trim(), @"(?<pubNum>\d+)\s(?<date45>\d{4}.\d{2}.\d{2})\s(?<appNum>\d+)\s(?<appDate>\d{4}.\d{2}.\d{2})\s(?<leDate>\d{4}.\d{2}.\d{2})\s(?<leNoteDate>\d{4}.\d{2}.\d{2})\s(?<pubKind>[A-Z]\d+)\s(?<noteNum>N\s?o\s?\d+)\s(?<leNote>.+)");

                    if (match1.Success)
                    {
                        biblio.Publication.Number = match1.Groups["pubNum"].Value.Trim();
                        biblio.Publication.Kind = match1.Groups["pubKind"].Value.Trim();

                        biblio.DOfPublication = new()
                        {
                            date_45 = match1.Groups["date45"].Value.Replace(".", "/").Trim()
                        };

                        legalEvent.Note = "|| № Бюллетеня, в котором был опубликован патент | " + match1.Groups["noteNum"].Value.Replace("N o", "№").Trim()
                            + "\n" + "|| Код государства, в котором истек срок действия патента | " + match1.Groups["leNote"].Value.Trim()
                        + "\n" + "|| Дата публикации извещения | " + match1.Groups["leNoteDate"].Value.Replace(".", "/").Trim();
                        legalEvent.Language = "RU";

                        noteTranslation.Language = "EN";
                        noteTranslation.Type = "INID";
                        noteTranslation.Tr = "|| Eurasian patent publication Bulletin No. | " + match1.Groups["noteNum"].Value.Replace("N o", "No.").Trim()
                            + "\n" + "|| Country code where the patent is expired | " + match1.Groups["leNote"].Value.Trim()
                        + "\n" + "|| Publication date of notice | " + match1.Groups["leNoteDate"].Value.Replace(".", "/").Trim();

                        legalEvent.Translations.Add(noteTranslation);
                        biblio.Application.Number = match1.Groups["appNum"].Value.Trim();
                        biblio.Application.Date = match1.Groups["appDate"].Value.Replace(".", "/").Trim();

                        legalEvent.Date = match1.Groups["leDate"].Value.Replace(".", "/").Trim();
                    }
                    else
                    {
                        var match2 = Regex.Match(note.Trim(), @"(?<num>\d+)\s(?<kind>\D\d?)\s(?<leDate>\d{4}.\d{2}.\d{2}),?\s(?<code>.+)\s(?<noteDate>\d{4}.\d{2}.\d{2})", RegexOptions.Singleline);

                        if (match2.Success)
                        {
                            biblio.Publication.Number = match2.Groups["num"].Value.Trim();
                            biblio.Publication.Kind = match2.Groups["kind"].Value.Trim();

                            legalEvent.Date = match2.Groups["leDate"].Value.Replace(".", "/").Replace("-", "/").Trim();

                            legalEvent.Note = "|| Код государства, в котором истёк срок действие патента | " + match2.Groups["code"].Value.Trim() +
                                              "\n" + "|| Дата публикации извещения | " + match2.Groups["noteDate"].Value.Replace(".", "/").Trim();
                            legalEvent.Language = "RU";
                            noteTranslation.Language = "EN";
                            noteTranslation.Type = "INID";
                            noteTranslation.Tr = "|| Code of country where the patent expired | " + match2.Groups["code"].Value.Trim()
                                + "\n" + "|| Publication date of notice | " + match2.Groups["noteDate"].Value.Replace(".", "/").Trim();
                            legalEvent.Translations.Add(noteTranslation);

                        }
                        else Console.WriteLine($"{note} 11 sub");
                    }
                }

                legal.LegalEvent = legalEvent;
                legal.Biblio = biblio;
            }
            if (subCode == "12")
            {
                var match = Regex.Match(note.Trim(),
                    @"(?<pubNum>\d+)\s(?<date45>\d{4}.\d{2}.\d{2})\s(?<leNote1>.+)\s(?<leDate>\d{4}.\d{2}.\d{2})\s(?<leNote2>.+)\s(?<leNoteDate>\d{4}.\d{2}.\d{2})\s(?<pubKind>\D{1}\d{1,2})\s(?<leNum>.+)");

                if (match.Success)
                {
                    biblio.Publication.Number = match.Groups["pubNum"].Value.Trim();
                    biblio.Publication.Kind = match.Groups["pubKind"].Value.Trim();

                    biblio.DOfPublication = new DOfPublication()
                    {
                        date_45 = match.Groups["date45"].Value.Replace(".", "/").Trim()
                    };

                    legalEvent.Note = "|| № Бюллетеня, в котором был опубликован патент | " + match.Groups["leNum"].Value.Replace("N o", "№").Trim()
                        + "\n" + "|| Код государства, на территории которого прекращено действие патента | " + match.Groups["leNote1"].Value.Trim()
                        + "\n" + "|| Код государства, на территории которого продолжается действие патента | " + match.Groups["leNote2"].Value.Trim()
                    + "\n" + "|| Дата публикации извещения | " + match.Groups["leNoteDate"].Value.Replace(".", "/").Trim();
                    legalEvent.Language = "RU";

                    noteTranslation.Language = "EN";
                    noteTranslation.Type = "INID";
                    noteTranslation.Tr = "|| Eurasian patent publication Bulletin No. | " + match.Groups["leNum"].Value.Replace("N o", "No.").Trim()
                        + "\n" + "|| Code of country on which territory the patent is terminated | " + match.Groups["leNote1"].Value.Trim()
                        + "\n" + "|| Code of country on which territory the patent is valid | " + match.Groups["leNote2"].Value.Trim()
                    + "\n" + "|| Publication date of notice | " + match.Groups["leNoteDate"].Value.Replace(".", "/").Trim();

                    legalEvent.Translations.Add(noteTranslation);

                    legalEvent.Date = match.Groups["leDate"].Value.Replace(".", "/").Trim();

                }
                else
                {
                    var match1 = Regex.Match(note.Trim(),
                        @"(?<pubNum>\d+)\s(?<leNum>.+)\s(?<date45>\d{4}.\d{2}.\d{2})\s(?<leNote1>.+)\s(?<leDate>\d{4}.\d{2}.\d{2})\s(?<leNote2>.+)\s(?<leNoteDate>\d{4}.\d{2}.\d{2})\s(?<pubKind>\D{1}\d{1,2})");

                    if (match1.Success)
                    {
                        biblio.Publication.Number = match1.Groups["pubNum"].Value.Trim();
                        biblio.Publication.Kind = match1.Groups["pubKind"].Value.Trim();

                        biblio.DOfPublication = new()
                        {
                            date_45 = match1.Groups["date45"].Value.Replace(".", "/").Trim()
                        };

                        legalEvent.Note = "|| № Бюллетеня, в котором был опубликован патент | " + match1.Groups["leNum"].Value.Replace("N o", "№").Trim()
                            + "\n" + "|| Код государства, на территории которого прекращено действие патента | " + match1.Groups["leNote1"].Value.Trim()
                            + "\n" + "|| Код государства, на территории которого продолжается действие патента | " + match1.Groups["leNote2"].Value.Trim()
                        + "\n" + "|| Дата публикации извещения | " + match1.Groups["leNoteDate"].Value.Replace(".", "/").Trim();
                        legalEvent.Language = "RU";

                        noteTranslation.Language = "EN";
                        noteTranslation.Type = "INID";
                        noteTranslation.Tr = "|| Eurasian patent publication Bulletin No. | " + match1.Groups["leNum"].Value.Replace("N o", "No.").Trim()
                            + "\n" + "|| Code of country on which territory the patent is terminated | " + match1.Groups["leNote1"].Value.Trim()
                            + "\n" + "|| Code of country on which territory the patent is valid | " + match1.Groups["leNote2"].Value.Trim()
                        + "\n" + "|| Publication date of notice | " + match1.Groups["leNoteDate"].Value.Replace(".", "/").Trim();

                        legalEvent.Translations.Add(noteTranslation);

                        legalEvent.Date = match1.Groups["leDate"].Value.Replace(".", "/").Trim();
                    }
                    else
                    {
                        var match2 = Regex.Match(note.Trim(),
                            @"(?<pubNum>\d+)\s(?<pubKind>\D{1}\d{1,2})\s(?<date45>\d{4}.\d{2}.\d{2})\s(?<leNum>.+?)\s(?<leNote1>[A-Z].+)\s(?<leDate>\d{4}.\d{2}.\d{2})\s(?<leNote2>.+)\s(?<leNoteDate>\d{4}.\d{2}.\d{2})");

                        if (match2.Success)
                        {
                            biblio.Publication.Number = match2.Groups["pubNum"].Value.Trim();
                            biblio.Publication.Kind = match2.Groups["pubKind"].Value.Trim();

                            biblio.DOfPublication = new()
                            {
                                date_45 = match2.Groups["date45"].Value.Replace(".", "/").Trim()
                            };

                            legalEvent.Note = "|| № Бюллетеня, в котором был опубликован патент | " + match2.Groups["leNum"].Value.Replace("N o", "№").Trim()
                                + "\n" + "|| Код государства, на территории которого прекращено действие патента | " + match2.Groups["leNote1"].Value.Trim()
                                + "\n" + "|| Код государства, на территории которого продолжается действие патента | " + match2.Groups["leNote2"].Value.Trim()
                            + "\n" + "|| Дата публикации извещения | " + match2.Groups["leNoteDate"].Value.Replace(".", "/").Trim();
                            legalEvent.Language = "RU";

                            noteTranslation.Language = "EN";
                            noteTranslation.Type = "INID";
                            noteTranslation.Tr = "|| Eurasian patent publication Bulletin No. | " + match2.Groups["leNum"].Value.Replace("N o", "No.").Trim()
                                + "\n" + "|| Code of country on which territory the patent is terminated | " + match2.Groups["leNote1"].Value.Trim()
                                + "\n" + "|| Code of country on which territory the patent is valid | " + match2.Groups["leNote2"].Value.Trim()
                            + "\n" + "|| Publication date of notice | " + match2.Groups["leNoteDate"].Value.Replace(".", "/").Trim();

                            legalEvent.Translations.Add(noteTranslation);

                            legalEvent.Date = match2.Groups["leDate"].Value.Replace(".", "/").Trim();
                        }
                        else
                        {
                            var match3 = Regex.Match(note.Trim(), @"(?<pubNum>\d+)\s(?<date45>\d{4}.\d{2}.\d{2})\s(?<leNum>.+?)\s(?<leDate>\d{4}.\d{2}.\d{2})\s(?<leNote2>.+)\s(?<leNoteDate>\d{4}.\d{2}.\d{2})\s(?<pubKind>\D{1}\d{1,2})");

                            if (match3.Success)
                            {
                                biblio.Publication.Number = match3.Groups["pubNum"].Value.Trim();
                                biblio.Publication.Kind = match3.Groups["pubKind"].Value.Trim();

                                biblio.DOfPublication = new()
                                {
                                    date_45 = match3.Groups["date45"].Value.Replace(".", "/").Trim()
                                };

                                legalEvent.Note = "|| № Бюллетеня, в котором был опубликован патент | "
                                    + "\n" + "|| Код государства, на территории которого прекращено действие патента | " + match3.Groups["leNote1"].Value.Trim()
                                    + "\n" + "|| Код государства, на территории которого продолжается действие патента | " + match3.Groups["leNote2"].Value.Trim()
                                + "\n" + "|| Дата публикации извещения | " + match3.Groups["leNoteDate"].Value.Replace(".", "/").Trim();
                                legalEvent.Language = "RU";

                                noteTranslation.Language = "EN";
                                noteTranslation.Type = "INID";
                                noteTranslation.Tr = "|| Eurasian patent publication Bulletin No. | "
                                    + "\n" + "|| Code of country on which territory the patent is terminated | " + match3.Groups["leNote1"].Value.Trim()
                                    + "\n" + "|| Code of country on which territory the patent is valid | " + match3.Groups["leNote2"].Value.Trim()
                                + "\n" + "|| Publication date of notice | " + match3.Groups["leNoteDate"].Value.Replace(".", "/").Trim();

                                legalEvent.Translations.Add(noteTranslation);

                                legalEvent.Date = match3.Groups["leDate"].Value.Replace(".", "/").Trim();
                            }
                            else
                            {
                                var match4 = Regex.Match(note.Trim(), @"(?<pubNum>\d+)\s(?<pubKind>\D{1}\d{1,2})\s(?<fPartNote>.+)\s(?<legalDate>\d{4}.\d{2}.\d{2})\s(?<sPartNote>.+)\s(?<pubDate>\d{4}.\d{2}.\d{2})");

                                if (match4.Success)
                                {
                                    biblio.Publication.Number = match4.Groups["pubNum"].Value.Trim();
                                    biblio.Publication.Kind = match4.Groups["pubKind"].Value.Trim();

                                    legalEvent.Date = match4.Groups["legalDate"].Value.Replace(".", "/").Trim();

                                    if (match4.Groups["sPartNote"].Value.Trim() == "-")
                                    {
                                        legalEvent.Note = "|| Код государства, на территории которого прекращено действие патента | " + match4.Groups["fPartNote"].Value.Trim() +
                                                          "\n" + "|| Дата публикации извещения | " + match4.Groups["pubDate"].Value.Replace(".", "/").Trim();
                                        legalEvent.Language = "RU";
                                        noteTranslation.Language = "EN";
                                        noteTranslation.Type = "INID";
                                        noteTranslation.Tr = "|| Code of country on which territory the patent is terminated | " + match4.Groups["fPartNote"].Value.Trim()
                                                             + "\n" + "|| Publication date of notice | " + match4.Groups["pubDate"].Value.Replace(".", "/").Trim();
                                        legalEvent.Translations.Add(noteTranslation);
                                    }
                                    else
                                    {
                                        legalEvent.Note = "|| Код государства, на территории которого прекращено действие патента | " + match4.Groups["fPartNote"].Value.Trim() +
                                                          "\n" + "|| Код государства, на территории которого продолжается действие патента | " + match4.Groups["sPartNote"].Value.Trim()
                                                          + "\n" + "|| Дата публикации извещения | " + match4.Groups["pubDate"].Value.Replace(".", "/").Trim();
                                        legalEvent.Language = "RU";
                                        noteTranslation.Language = "EN";
                                        noteTranslation.Type = "INID";
                                        noteTranslation.Tr = "|| Code of country on which territory the patent is terminated | " + match4.Groups["fPartNote"].Value.Trim()
                                                             + "\n" + "|| Code of country on which territory the patent is valid | " + match4.Groups["sPartNote"].Value.Trim()
                                                             + "\n" + "|| Publication date of notice | " + match4.Groups["pubDate"].Value.Replace(".", "/").Trim();
                                        legalEvent.Translations.Add(noteTranslation);
                                    }
                                }
                                else
                                {
                                    Console.WriteLine($"{note}");
                                }
                            }
                        }
                    }

                }
                legal.LegalEvent = legalEvent;
                legal.Biblio = biblio;
            }
            if (subCode == "14")
            {
                var match = Regex.Match(note.Trim(), @"(?<pubNum>\d+)\s(?<pubKind>[A-Z]\d+)\s(?<date45>\d{4}.\d{2}.\d{2})\s(?<noteNum>N\s?o\s?\d+)\s(?<appDate>\d{4}.\d{2}.\d{2})\s(?<leNoteNumber>.+?)\s(?<leNoteCountry>[A-Z].+)\s(?<leDate>\d{4}.\d{2}.\d{2})");

                if (match.Success)
                {
                    biblio.Publication.Number = match.Groups["pubNum"].Value.Trim();
                    biblio.Publication.Kind = match.Groups["pubKind"].Value.Trim();

                    biblio.DOfPublication = new()
                    {
                        date_45 = match.Groups["date45"].Value.Replace(".", "/").Trim()
                    };

                    biblio.Application.Date = match.Groups["appDate"].Value.Replace(".", "/").Trim();

                    legalEvent.Date = match.Groups["leDate"].Value.Replace(".", "/").Trim();

                    legalEvent.Note = "|| № Бюллетеня, в котором был опубликован патент | " + match.Groups["noteNum"].Value.Replace("N o", "№").Trim()
                        + "\n" + "|| Право на патент восстановлено за следующие годы действия патента | " + match.Groups["leNoteNumber"].Value.Trim()
                    + "\n" + "|| Код государтсва, в отношении которого восстановлено право  на патент | " + match.Groups["leNoteCountry"].Value.Trim();
                    legalEvent.Language = "RU";

                    noteTranslation.Language = "EN";
                    noteTranslation.Type = "INID";
                    noteTranslation.Tr = "|| Eurasian patent publication Bulletin No. | " + match.Groups["noteNum"].Value.Replace("N o", "No.").Trim()
                        + "\n" + "|| Right to patent is restored for the following years of patent validity | " + match.Groups["leNoteNumber"].Value.Trim()
                    + "\n" + "|| Code of country in respect of which right to patent is restored | " + match.Groups["leNoteCountry"].Value.Trim();
                    legalEvent.Translations.Add(noteTranslation);
                }
                else
                {
                    var match1 = Regex.Match(note.Trim(), @"(?<num>\d+)\s(?<kind>\D\d?)\s(?<note1>.+\d)\s(?<note2>.+)\s(?<leDate>\d{4}.\d{2}.\d{2})", RegexOptions.Singleline);

                    if (match1.Success)
                    {
                        biblio.Publication.Number = match1.Groups["num"].Value.Trim();
                        biblio.Publication.Kind = match1.Groups["kind"].Value.Trim();

                        legalEvent.Date = match1.Groups["leDate"].Value.Replace(".", "/").Trim();

                        legalEvent.Note = "|| Право на патент восстановлено за следующие годы действия патента | " + match1.Groups["note1"].Value.Trim()
                            + "\n" + "|| Код государтсва, в отношении которого восстановлено право  на патент | " + match1.Groups["note2"].Value.Trim();
                        legalEvent.Language = "RU";

                        noteTranslation.Language = "EN";
                        noteTranslation.Type = "INID";
                        noteTranslation.Tr = "|| Right to patent is restored for the following years of patent validity | " + match1.Groups["note1"].Value.Trim()
                            + "\n" + "|| Code of country in respect of which right to patent is restored | " + match1.Groups["note2"].Value.Trim();
                        legalEvent.Translations.Add(noteTranslation);
                    }
                    else Console.WriteLine($"{note} - 14");
                }
                legal.LegalEvent = legalEvent;
                legal.Biblio = biblio;
            }
            if (subCode == "31")
            {
                var match = Regex.Match(note.Trim(), @"(?<pubNum>[0-9]+)\s?(?<pubKind>[A-Z][0-9]+)\s?(?<date45>[0-9]{4}.[0-9]{2}.[0-9]{2}).+(?<note1>[N|№]\s?o?\s?\d+)\s?(?<name1>.+?)\((?<code1>[A-Z]{2})\)\s?(?<name2>.+)\((?<code2>[A-Z]{2})\)\s?(?<evDate>[0-9]{4}.[0-9]{2}.[0-9]{2})\s?(?<noteNum>.+)\s(?<noteDate>[0-9]{4}.[0-9]{2}.[0-9]{2})");

                if (match.Success)
                {
                    biblio.Publication.Number = match.Groups["pubNum"].Value.Trim();
                    biblio.Publication.Kind = match.Groups["pubKind"].Value.Trim();

                    biblio.DOfPublication = new DOfPublication
                    {
                        date_45 = match.Groups["date45"].Value.Trim()
                    };

                    biblio.Assignees.Add(new PartyMember
                    {
                        Name = match.Groups["name1"].Value.Trim(),
                        Country = match.Groups["code1"].Value.Trim()
                    });

                    legal.NewBiblio.Assignees.Add(new PartyMember
                    {
                        Name = match.Groups["name2"].Value.Trim(),
                        Country = match.Groups["code2"].Value.Trim()
                    });

                    legalEvent.Note = "|| № Бюллетеня, в котором был опубликован патент | " + match.Groups["note1"].Value.Replace("N", "№").Replace(" ", "").Replace("o", "").Trim() +
                        " || Номер регистрации документа об уступке права | " + match.Groups["noteNum"].Value.Trim() +
                        " || Дата публикации извещения | " + match.Groups["noteDate"].Value.Trim();
                    legalEvent.Language = "RU";

                    noteTranslation.Language = "EN";
                    noteTranslation.Type = "INID";
                    noteTranslation.Tr = "|| Eurasian patent publication Bulletin No. | " + match.Groups["note1"].Value.Replace("N", "№").Replace(" ", "").Replace("o", "").Trim() +
                        " || Registration Number of the document of assignment of rights | " + match.Groups["noteNum"].Value.Trim() +
                        " || Publication date of notice | " + match.Groups["noteDate"].Value.Trim();

                    legalEvent.Translations.Add(noteTranslation);

                    legalEvent.Date = match.Groups["evDate"].Value.Trim();
                }
                else
                {
                    Console.WriteLine($"{note}");
                }
                legal.LegalEvent = legalEvent;
                legal.Biblio = biblio;
            }
            return legal;
        }
    }
}
