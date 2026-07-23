namespace winforms_password_generator;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();

        CreateUI ui = new();

        Controls.Add(ui.DisplayPassword);
        Controls.Add(ui.GeneratePassword);
        Controls.Add(ui.ChooseLength);
        Controls.Add(ui.CopyPassword);
        Controls.Add(ui.LabelLength);
        Controls.Add(ui.Choose8Len);
        Controls.Add(ui.Choose12Len);
        Controls.Add(ui.Choose16Len);
        Controls.Add(ui.Choose24Len);
        Controls.Add(ui.LabelNumbers);
        Controls.Add(ui.LabelLetters);
        Controls.Add(ui.LabelSpecial);
        Controls.Add(ui.IncludeNumbers);
        Controls.Add(ui.IncludeLetters);
        Controls.Add(ui.IncludeSpecial);

        ui.IncludeNumbers.BringToFront();
        ui.LabelLetters.BringToFront();
        ui.IncludeLetters.BringToFront();
        ui.LabelSpecial.BringToFront();
        ui.IncludeSpecial.BringToFront();
    }
}
