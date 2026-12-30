using Microsoft.AspNetCore.Components;

namespace WebGUI.Shared
{
    /// <summary>
    /// En kolumn i DataGrid. Width som i XAML: "auto" (eller null = SizeToHeader, som
    /// DataGrid.ColumnWidth har som standard), "*", "2*" eller ett antal pixlar ("120").
    /// </summary>
    public record DataGridColumn<TItem>(string Header, Func<TItem, object?> Cell, string? Width = null, string? CellStyle = null)
    {
        public RenderFragment<TItem>? Template { get; init; }
    }
}
