using System.Text.RegularExpressions;

public static class Kata
{
  public static string Nerdify(string str)
  {
    return Regex.Replace(str, "[aelAE]", m => $"{"43143"["aelAE".IndexOf(m.Value[0])]}");
  }
}