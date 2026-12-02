using System.Globalization;
using System.Text.RegularExpressions;
using Integration;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace Diamond_RO_Maksim_Excel;

public class Methods
{
    private string _currentFileName;
    private int _id = 1;
    internal List<Diamond.Core.Models.LegalStatusEvent> Start(string path, string subCode)
    {
        var legalStatusEvents = new List<Diamond.Core.Models.LegalStatusEvent>();

        var directory = new DirectoryInfo(path);

        var files = directory.GetFiles("*.xlsx", SearchOption.AllDirectories).Select(file => file.FullName);
        if (!files.Any())
        {
            files = directory.GetFiles("*.xls", SearchOption.AllDirectories).Select(file => file.FullName);
        }

        foreach (var xlsxFile in files)
        {
            _currentFileName = xlsxFile;

            ISheet sheet;

            XSSFWorkbook openedDocument;

            using (FileStream file = new(xlsxFile, FileMode.Open, FileAccess.Read))
            {
                openedDocument = new XSSFWorkbook(file);
            }

            sheet = openedDocument.GetSheet("Sheet1") ?? openedDocument.GetSheet("Лист1");

            if (subCode == "5" || subCode == "11" || subCode == "12")
            { 
                for (var row = 0; row <= sheet.LastRowNum; row++)
                {
                    var sectionCode = subCode switch
                    {
                        "5" => "PC",
                        "11" => "TC/TE",
                        "12" => "TC/TE",
                        _ => null
                    };
                    
                    var statusEvent = new Diamond.Core.Models.LegalStatusEvent()
                    {
                        CountryCode = "RO",
                        SectionCode = sectionCode,
                        SubCode = subCode,
                        Id = _id++,
                        GazetteName = Path.GetFileName(_currentFileName.Replace(".xlsx", ".pdf")),
                        Biblio = new Biblio()
                        {
                            EuropeanPatents = new List<EuropeanPatent>()
                        },
                        LegalEvent = new LegalEvent(),
                        NewBiblio = new Biblio()
                    };

                    var priority = new Priority();

                    var cellValuePublicationNumber = sheet.GetRow(row).GetCell(0)?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(cellValuePublicationNumber))
                    {
                        statusEvent.Biblio.Publication.Number = cellValuePublicationNumber;
                    }

                    var cellEUappNum = sheet.GetRow(row).GetCell(1)?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(cellEUappNum))
                    {
                        statusEvent.Biblio.EuropeanPatents.Add(new EuropeanPatent()
                        {
                            AppNumber = cellEUappNum
                        });
                    }

                    var matchEventDate = Regex.Match(_currentFileName, @"_(?<date>\d{8})_");
                    if (matchEventDate.Success)
                    {
                        statusEvent.LegalEvent.Date = matchEventDate.Groups["date"].Value.Insert(4, "/").Insert(7, "/").Trim();
                    }

                    if (subCode == "5" || subCode == "11")
                    {
                        var cellValueOldAssignees = sheet.GetRow(row).GetCell(2)?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(cellValueOldAssignees))
                        {
                            var assignees = Regex.Split(cellValueOldAssignees, @";").Where(val => !string.IsNullOrEmpty(val)).ToList();

                            foreach (var assignee in assignees)
                            {
                                var match = Regex.Match(assignee, @"^\s*(?:(?<name>[^,]+?),|(?<name>[^\s,]+\s+[^\s,]+))\s+(?<adress>.+?)\s*,?\s+(?<code>\D{2})\s*$");

                                if (match.Success)
                                {
                                    statusEvent.Biblio.Assignees.Add(new PartyMember()
                                    {
                                        Name = match.Groups["name"].Value.Trim(),
                                        Address1 = match.Groups["adress"].Value.Trim(),
                                        Country = match.Groups["code"].Value.ToUpper().Trim()
                                    });
                                }
                                else
                                {
                                    Console.WriteLine($"Invalid assignee format: {assignee}");
                                }

                            }
                        }

                        var cellValueNewAssignees = sheet.GetRow(row).GetCell(3)?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(cellValueNewAssignees))
                        {
                            var assignees = Regex.Split(cellValueNewAssignees, @";").Where(val => !string.IsNullOrEmpty(val)).ToList();

                            foreach (var assignee in assignees)
                            {
                                var match = Regex.Match(assignee, @"^\s*(?:(?<name>[^,]+?),|(?<name>[^\s,]+\s+[^\s,]+))\s+(?<adress>.+?)\s*,?\s+(?<code>\D{2})\s*$");

                                if (match.Success)
                                {
                                    statusEvent.NewBiblio.Assignees.Add(new PartyMember()
                                    {
                                        Name = match.Groups["name"].Value.Trim(),
                                        Address1 = match.Groups["adress"].Value.Trim(),
                                        Country = match.Groups["code"].Value.ToUpper().Trim()
                                    });
                                }
                                else
                                {
                                    Console.WriteLine($"Invalid assignee format: {assignee}");
                                }

                            }
                        }
                    }
                    else
                    {
                        var cellValueOldAssignees = sheet.GetRow(row).GetCell(2)?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(cellValueOldAssignees))
                        {
                            var agents = Regex.Split(cellValueOldAssignees, @";").Where(val => !string.IsNullOrEmpty(val)).ToList();

                            foreach (var agent in agents)
                            {
                                var match = Regex.Match(agent, @"^\s*(?:(?<name>[^,]+?),|(?<name>[^\s,]+\s+[^\s,]+))\s+(?<adress>.+)$");

                                if (match.Success)
                                {
                                    statusEvent.Biblio.Agents.Add(new PartyMember()
                                    {
                                        Name = match.Groups["name"].Value.Trim(),
                                        Address1 = match.Groups["adress"].Value.Trim()
                                    });
                                }
                                else
                                {
                                    Console.WriteLine($"Invalid assignee format: {agent}");
                                }

                            }
                        }

                        var cellValueNewAssignees = sheet.GetRow(row).GetCell(3)?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(cellValueNewAssignees))
                        {
                            var agents = Regex.Split(cellValueNewAssignees, @";").Where(val => !string.IsNullOrEmpty(val)).ToList();

                            foreach (var agent in agents)
                            {
                                var match = Regex.Match(agent, @"^\s*(?:(?<name>[^,]+?),|(?<name>[^\s,]+\s+[^\s,]+))\s+(?<adress>.+)$");

                                if (match.Success)
                                {
                                    statusEvent.NewBiblio.Agents.Add(new PartyMember()
                                    {
                                        Name = match.Groups["name"].Value.Trim(),
                                        Address1 = match.Groups["adress"].Value.Trim()
                                    });
                                }
                                else
                                {
                                    Console.WriteLine($"Invalid assignee format: {agent}");
                                }

                            }
                        }
                    }
                    legalStatusEvents.Add(statusEvent);
                }
            }
        }
        return legalStatusEvents;
    }
}