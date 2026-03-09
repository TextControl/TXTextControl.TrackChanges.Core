using TXTextControl;
using System.Globalization;

using var textControl = new ServerTextControl();
textControl.Create();

textControl.Load("nda.docx", StreamType.WordprocessingML);

// ---- Filters ----
string? filterAuthor = "Alice Johnson";
ChangeKind? filterKind = null;        // e.g. ChangeKind.Insertion
DateTime? fromDate = null;            // e.g. new DateTime(2025, 1, 1)
DateTime? toDate = null;              // e.g. new DateTime(2026, 1, 1)

// Accept or reject filtered changes
bool acceptChanges = true;

// ---- Collect filtered changes ----
var changes = textControl.TrackedChanges
    .Cast<TrackedChange>()
    .Where(c =>
        (filterAuthor == null || c.UserName == filterAuthor) &&
        (filterKind == null || c.ChangeKind == filterKind) &&
        (fromDate == null || c.ChangeTime >= fromDate) &&
        (toDate == null || c.ChangeTime <= toDate))
    .ToList();

// ---- Table formatting ----
const int colKind = 12;
const int colAuthor = 20;
const int colDate = 20;

string separator =
    "+" + new string('-', colKind + 2) +
    "+" + new string('-', colAuthor + 2) +
    "+" + new string('-', colDate + 2) + "+";

Console.WriteLine(separator);
Console.WriteLine($"| {"Change".PadRight(colKind)} | {"Author".PadRight(colAuthor)} | {"Date".PadRight(colDate)} |");
Console.WriteLine(separator);

// ---- Output rows ----
foreach (var change in changes)
{
    Console.WriteLine(
        $"| {change.ChangeKind.ToString().PadRight(colKind)} " +
        $"| {change.UserName.PadRight(colAuthor)} " +
        $"| {change.ChangeTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture).PadRight(colDate)} |");
}

Console.WriteLine(separator);
Console.WriteLine($"Total filtered changes: {changes.Count}");
Console.WriteLine();

// ---- Apply decision (accept or reject) ----
foreach (var change in changes)
{
    textControl.TrackedChanges.Remove(change, acceptChanges);
}

Console.WriteLine($"{changes.Count} changes {(acceptChanges ? "accepted" : "rejected")}.");