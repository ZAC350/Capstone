using System.Linq;

namespace ChemistryVRLab.Quizzes
{
    // Explicitly called by the future quiz room. No Awake, editor hooks or scene changes.
    public static class ExistingElementCatalog
    {
        public static ElementSpec[] Read()
        {
            return ChemistryElementLibrary.All.Select(record =>
            {
                // Use visual coordinates, not Group: detached f-block elements share Group 3.
                var cell = ChemistryElementLibrary.GetTablePosition(record.AtomicNumber);
                return new ElementSpec { Symbol = record.Symbol, Name = record.Name,
                    AtomicNumber = record.AtomicNumber, Category = record.Category.ToString(),
                    TableRow = cell.period, TableColumn = cell.group };
            }).ToArray();
        }
    }
}
