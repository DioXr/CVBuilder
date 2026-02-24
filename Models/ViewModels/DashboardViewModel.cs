namespace CVBuilder.Models.ViewModels;

public class DashboardViewModel
{
    public string SelectedTemplate { get; set; } = "modern";

    public List<TemplateOptionViewModel> Templates { get; set; } = new();
}

public class TemplateOptionViewModel
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
