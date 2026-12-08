namespace LostAndFoundDesktop.Models;

public class HistoryRecord
{
    public int HistoryId 
    { get; set; }
    public int? UserId
    { get; set; }
    public string ActionText
    { get; set; } = "";
    public DateTime ActionDate 
    { get; set; }
}
