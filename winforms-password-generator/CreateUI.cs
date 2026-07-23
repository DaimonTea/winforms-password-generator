internal class CreateUI
{
    internal TextBox DisplayPassword = new();
    internal Button GeneratePassword = new();
    internal TextBox ChooseLength = new();
    internal Button CopyPassword = new();

    internal Label LabelLength = new();
    internal Button Choose8Len = new();
    internal Button Choose12Len = new();
    internal Button Choose16Len = new();
    internal Button Choose24Len = new();

    internal Label LabelNumbers = new();
    internal CheckBox IncludeNumbers = new();
    internal Label LabelLetters = new();
    internal CheckBox IncludeLetters = new();
    internal Label LabelSpecial = new();
    internal CheckBox IncludeSpecial = new();
    
    public CreateUI()
    {
        TaskUI task = new(this);

        DisplayPassword.Size = new Size(200, 0);
        DisplayPassword.Location = new Point(120, 10);
        DisplayPassword.ReadOnly = true;

        GeneratePassword.Size = new Size(100, 25);
        GeneratePassword.Location = new Point(10, 9);
        GeneratePassword.Text = "Generate";
        GeneratePassword.Click += task.ClickGenerate;
        GeneratePassword.Enabled = false;

        ChooseLength.Size = new Size(60, 0);
        ChooseLength.MaxLength = 3;
        ChooseLength.Location = new Point(330, 46);
        ChooseLength.KeyPress += task.LengthChanged;

        LabelLength.Location = new Point(20, 50);
        LabelLength.Text = "Choose length:";

        CopyPassword.Size = new Size(60, 25);
        CopyPassword.Location = new Point(330, 9);
        CopyPassword.Text = "Copy";
        CopyPassword.Click += task.ClickCopy;

        Choose8Len.Size = new Size(43, 25);
        Choose8Len.Location = new Point(119, 45);
        Choose8Len.Text = "8";
        Choose8Len.Click += task.SetLength;

        Choose12Len.Size = new Size(43, 25);
        Choose12Len.Location = new Point(172, 45);
        Choose12Len.Text = "12";
        Choose12Len.Click += task.SetLength;

        Choose16Len.Size = new Size(43, 25);
        Choose16Len.Location = new Point(225, 45);
        Choose16Len.Text = "16";
        Choose16Len.Click += task.SetLength;

        Choose24Len.Size = new Size(42, 25);
        Choose24Len.Location = new Point(278, 45);
        Choose24Len.Text = "24";
        Choose24Len.Click += task.SetLength;

        LabelNumbers.Location = new Point(10, 85);
        LabelNumbers.Text = "Numbers";
        LabelNumbers.AutoSize = true;

        IncludeNumbers.Location = new Point(66, 80);
        IncludeNumbers.Click += task.CheckClicked;

        LabelLetters.Location = new Point(114, 85);
        LabelLetters.Text = "Letters";
        LabelLetters.AutoSize = true;

        IncludeLetters.Location = new Point(156, 80);
        IncludeLetters.Click += task.CheckClicked;

        LabelSpecial.Location = new Point(205, 85);
        LabelSpecial.Text = "Special";
        LabelSpecial.AutoSize = true;

        IncludeSpecial.Location = new Point(250, 80);
        IncludeSpecial.Click += task.CheckClicked;
    }
}