using System.Windows.Forms;

internal class TaskUI
{
    const string numbers = "0123456789";

    CreateUI ui;

    public TaskUI(CreateUI ui)
    {
        this.ui = ui;
    }

    internal async void ClickGenerate(object? sender, EventArgs e)
    {
        if (ui.IncludeNumbers.Checked || ui.IncludeLetters.Checked || ui.IncludeSpecial.Checked)
        {
            Generating gen = new();
            ui.DisplayPassword.Text = await gen.GeneratePassword(ui);
        }
    }

    internal async void SetLength(object? sender, EventArgs e)
    {
        Button? clickedButton = sender as Button;
        if (clickedButton != null) ui.ChooseLength.Text = clickedButton.Text;
        if (ui.IncludeNumbers.Checked || ui.IncludeLetters.Checked || ui.IncludeSpecial.Checked) ui.GeneratePassword.Enabled = true;
    }

    internal async void CheckClicked(object? sender, EventArgs e)
    {
        CheckBox? check = sender as CheckBox;
        await Task.Delay(1);
        if (check.Checked && ui.ChooseLength.Text is not ("0" or "00" or "000" or null or "")) ui.GeneratePassword.Enabled = true;
        if (!(ui.IncludeNumbers.Checked || ui.IncludeLetters.Checked || ui.IncludeSpecial.Checked)) ui.GeneratePassword.Enabled = false;
    }

    internal async void ClickCopy(object? sender, EventArgs e)
    {
        Button? copy = sender as Button;
        if (ui.DisplayPassword.Text == string.Empty || copy.Text == "Copied!") return;
        Clipboard.SetText(ui.DisplayPassword.Text);
        copy.Text = "Copied!";
        await Task.Delay(1500);
        copy.Text = "Copy";
    }

    internal async void LengthChanged(object? sender, EventArgs e)
    {
        await Task.Delay(1);
        foreach (char character in ui.ChooseLength.Text)
        {
            if (numbers.IndexOf(character) == -1)
            {
                int cursorPos = ui.ChooseLength.SelectionStart;
                ui.ChooseLength.Text = ui.ChooseLength.Text.Remove(ui.ChooseLength.Text.IndexOf(character), 1);
                ui.ChooseLength.SelectionStart = cursorPos - 1;
            }
        }
        if (ui.ChooseLength.Text is "0" or "00" or "000" or "" or null) ui.GeneratePassword.Enabled = false;
        if (ui.ChooseLength.Text is not ("0" or "00" or "000" or null or "") && (ui.IncludeNumbers.Checked || ui.IncludeLetters.Checked || ui.IncludeSpecial.Checked)) ui.GeneratePassword.Enabled = true;
    }
}