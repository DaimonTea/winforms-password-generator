using System.Security.Cryptography;
using System.Text;

internal class Generating
{
    private const string numbers = "0123456789";
    private const string letters = "abcdefghijklmnopqrstuvwxyz";
    private const string special = "~`!@#$%^&*()_-+={[}]|;'<,>.?/";
    private const int stopType = 2;

    public enum SymbolType
    {
        None,
        Number,
        Letter,
        Special
    }

    private async Task<char> GenerateCharacter(bool includeNums = false, bool includeAlph = false, bool includeSpec = false, SymbolType force = SymbolType.None)
    {
        int amountGroups = 0;
        if (includeNums) amountGroups++; if (includeAlph) amountGroups++; if (includeSpec) amountGroups++;
        int chooseGroup = RandomNumberGenerator.GetInt32(amountGroups);
        char character = (char)0;

        switch (force)
        {
            default:
            {
                switch (amountGroups)
                {
                    case 1:
                        if (includeNums) character = numbers[RandomNumberGenerator.GetInt32(numbers.Length)];
                        else if (includeAlph) character = letters[RandomNumberGenerator.GetInt32(letters.Length)];
                        else character = special[RandomNumberGenerator.GetInt32(special.Length)]; break;
                    case 2:
                        if (includeNums && includeAlph)
                        {
                            if (chooseGroup == 0) character = numbers[RandomNumberGenerator.GetInt32(numbers.Length)];
                            else character = letters[RandomNumberGenerator.GetInt32(letters.Length)];
                        }
                        else if (includeAlph && includeSpec)
                        {
                            if (chooseGroup == 0) character = special[RandomNumberGenerator.GetInt32(special.Length)];
                            else character = letters[RandomNumberGenerator.GetInt32(letters.Length)];
                        }
                        else
                        {
                            if (chooseGroup == 0) character = special[RandomNumberGenerator.GetInt32(special.Length)];
                            else character = numbers[RandomNumberGenerator.GetInt32(numbers.Length)];
                        }
                        break;
                    case 3:
                        if (chooseGroup == 0) character = numbers[RandomNumberGenerator.GetInt32(numbers.Length)];
                        else if (chooseGroup == 1) character = letters[RandomNumberGenerator.GetInt32(letters.Length)];
                        else character = special[RandomNumberGenerator.GetInt32(special.Length)];
                        break;
                    default: character = (char)0; break;
                } break;
            }
            case SymbolType.Number: character = numbers[RandomNumberGenerator.GetInt32(numbers.Length)]; break;
            case SymbolType.Letter: character = letters[RandomNumberGenerator.GetInt32(letters.Length)]; break;
            case SymbolType.Special: character = special[RandomNumberGenerator.GetInt32(special.Length)]; break;
        }
        if (letters.IndexOf(character) != -1 && RandomNumberGenerator.GetInt32(2) == 1) character = char.Parse(character.ToString().ToUpper());
        return character;
    }

    internal async Task<string> GeneratePassword(CreateUI ui)
    {
        int amountGroups = 0; if (ui.IncludeNumbers.Checked) amountGroups++; if (ui.IncludeLetters.Checked) amountGroups++; if (ui.IncludeSpecial.Checked) amountGroups++;
        int typeStop = 0; int length = Convert.ToInt32(ui.ChooseLength.Text);
        SymbolType forceTo = SymbolType.None; SymbolType generated = SymbolType.None; SymbolType prevGenerated = SymbolType.None;
        StringBuilder password = new(length);

        for (int i = 0; i < length; i++)
        {
            char symbol = await GenerateCharacter(ui.IncludeNumbers.Checked, ui.IncludeLetters.Checked, ui.IncludeSpecial.Checked, forceTo);
            password.Append(symbol);
            forceTo = SymbolType.None;

            if (amountGroups != 1)
            {
                if (numbers.IndexOf(symbol) == -1)
                    if (letters.IndexOf(symbol) == -1)
                        generated = SymbolType.Special;
                    else generated = SymbolType.Letter;
                else generated = SymbolType.Number;

                if (generated == prevGenerated) typeStop++;

                if (typeStop >= stopType)
                {
                    typeStop = 0;

                    if (amountGroups == 3)
                    {
                        switch (generated)
                        {
                            case SymbolType.Number:
                                if (RandomNumberGenerator.GetInt32(2) == 0) forceTo = SymbolType.Letter;
                                else forceTo = SymbolType.Special; break;
                            case SymbolType.Letter:
                                if (RandomNumberGenerator.GetInt32(2) == 0) forceTo = SymbolType.Number;
                                else forceTo = SymbolType.Special; break;
                            case SymbolType.Special:
                                if (RandomNumberGenerator.GetInt32(2) == 0) forceTo = SymbolType.Letter;
                                else forceTo = SymbolType.Number; break;
                        }
                    }
                    else
                    {
                        switch (generated)
                        {
                            case SymbolType.Number:
                                if (ui.IncludeLetters.Checked) forceTo = SymbolType.Letter;
                                else forceTo = SymbolType.Special; break;
                            case SymbolType.Letter:
                                if (ui.IncludeNumbers.Checked) forceTo = SymbolType.Number;
                                else forceTo = SymbolType.Special; break;
                            case SymbolType.Special:
                                if (ui.IncludeLetters.Checked) forceTo = SymbolType.Letter;
                                else forceTo = SymbolType.Number; break;
                        }
                    }
                }
            }

            prevGenerated = generated;
        }

        return password.ToString();
    }
}