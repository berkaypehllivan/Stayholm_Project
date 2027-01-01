namespace MYAcademy_StayholmProject.ViewModels;

public enum ErrorTone
{
    Neutral,
    Warning,
    Danger
}

public sealed record ErrorActionViewModel(
    string Text,
    string Icon,
    string Url);

public sealed class ErrorPageViewModel
{
    public int StatusCode { get; init; }
    public string PageTitle { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Icon { get; init; } = "triangle-alert";
    public ErrorTone Tone { get; init; } = ErrorTone.Warning;
    public bool ShowBackButton { get; init; }
    public ErrorActionViewModel PrimaryAction { get; init; } = default!;

    public string ToneCssClass => Tone switch
    {
        ErrorTone.Danger => "error-icon--danger",
        ErrorTone.Neutral => "error-icon--neutral",
        _ => "error-icon--warning"
    };
}