using System;
using System.Collections.Generic;
using System.Text.Json;
using Laba1;

namespace BaselineAudit
{
    internal static class EntryPoint
    {
        private static void Main()
        {
            var results = new List<object>();
            Check(results, "ISO-дата из методички", "F \"a.txt\" 2026.12.08 1", true);
            Check(results, "Отрицательный размер", "F \"a.txt\" 08.12.2026 -1", false);
            Check(results, "Отрицательное количество", "D \"folder\" 08.12.2026 -1", false);
            Check(results, "Пустое имя", "F \"\" 08.12.2026 1", false);
            Check(results, "Незакрытые кавычки пути", "L \"link\" 08.12.2026 \"path", false);
            Check(results, "Лишние поля после кавычек", "F \"a.txt\" 08.12.2026 1 \"ignored\"", false);
            Check(results, "Файл больше 2 ГиБ", "F \"big.bin\" 08.12.2026 4294967296", true);
            Check(results, "Старая корректная запись", "F \"a.txt\" 08.12.2026 1", true);
            Console.WriteLine(JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true }));
        }

        private static void Check(List<object> results, string scenario, string line, bool shouldAccept)
        {
            bool accepted = false;
            string error = null;
            try { ItemFactory.CreateFromString(line); accepted = true; }
            catch (Exception ex) { error = ex.GetType().Name; }
            results.Add(new { Scenario = scenario, ExpectedAccepted = shouldAccept, ActualAccepted = accepted,
                DefectReproduced = accepted != shouldAccept, Exception = error });
        }
    }
}
