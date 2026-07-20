using System.Text.RegularExpressions;

public static class Kata
{
  public static string Nerdify(string str)
  {
    return Regex.Replace(str, "[aelAE]", m =>
    {
      return m.Value[0] switch
      {
        'a' or 'A' => "4",
        'e' or 'E' => "3",
        'l' => "1",
        _ => m.Value[0].ToString()
      };
    });
  }
}